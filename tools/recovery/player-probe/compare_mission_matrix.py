"""Reconcile cooked campaign observations with original code, binary objects and exported scene YAML."""
import argparse
from collections import Counter
import hashlib
import json
from pathlib import Path
import re
import sys

HERE = Path(__file__).resolve().parent
REPO = HERE.parents[2]
sys.path.insert(0, str(HERE.parent / 'assets'))
from native_records import legacy_bundle
from serialized_v6 import SerializedFile


def original_routes(source):
    small, large, sides = {}, {}, {}
    for line in source.splitlines():
        slot = re.search(r'ref LevelNameAndLayer reference\d+ = ref (array\d+)\[(\d+)\]', line)
        if slot:
            array, idx = slot[1], int(slot[2])
        room = re.search(r'new LevelNameAndLayer\("(room_\w+)", (\d+), (\d+), (\d+)\)', line)
        if room:
            small.setdefault(array, {})[idx] = (room[1], *map(int, room.groups()[1:]))
        group = re.search(r'(array\d+)\[(\d+)\] = (array\d+);', line)
        if group:
            large.setdefault(group[1], {})[int(group[2])] = small[group[3]]
        side = re.search(r'Rooms(Rep|Sep) = (array\d+);', line)
        if side:
            sides[{'Rep': 'Republic', 'Sep': 'Separatist'}[side[1]]] = large[side[2]]
    goals = {(side, int(n)): goal for goal, name, n in re.findall(
        r'new LevelObjective\(ObjectiveTypes\.(\w+), Strings.Get\(StringConsts.MISSION_TITLE_(LIGHT|DARK)(\d+)\)', source)
        for side in ['Republic' if name == 'LIGHT' else 'Separatist']}
    return {(side, n + 1, step + 1): (*room, goals[side, n + 1]) for side, missions in sides.items()
            for n, rooms in missions.items() for step, room in rooms.items()}


def original_room(source, scene_yaml):
    holders = {tid for tid, tree in source.types.items() if any(field.name == 'republicSides' for field in tree.children)}
    ident, = [i for i, (_, _, tid, _) in source.objects.items() if tid in holders]
    component = source.object(ident)
    root_id = component['m_GameObject']['m_PathID']
    root = source.object(root_id)
    if root['m_Tag'] != 20003 or not root['m_IsActive']:
        raise ValueError('Missing original active RoomRoot')
    expected_names = {}
    for team, field in (('Republic', 'republicSides'), ('Separatist', 'separatistSides')):
        for layer, ptr in enumerate(component[field]):
            go_id = ptr['m_PathID']
            if not go_id:
                continue
            branch = source.object(go_id)
            targets = []

            def visit(go_id):
                go = source.object(go_id)
                if go['m_Name'] == 'EntitySpawnPoint' + team:
                    targets.append(go_id)
                transform = next(c['second']['m_PathID'] for c in go['m_Component'] if c['first'] == 4)
                for child in source.object(transform)['m_Children']:
                    visit(source.object(child['m_PathID'])['m_GameObject']['m_PathID'])

            visit(go_id)
            if len(targets) != 1:
                raise ValueError(f'Unexpected spawn count in {branch["m_Name"]}')
            expected_names[team, layer] = (branch['m_Name'], go_id, targets[0])
    by_id = {}
    for match in re.finditer(rb'(?ms)^--- !u!1 &(\d+)\r?\nGameObject:\r?\n(?:(?!^--- !u!).)*?^  m_Name: ([^\r\n]*)', scene_yaml):
        by_id[int(match[1])] = match[2].decode('utf-8')
    if by_id[root_id] != root['m_Name']:
        raise ValueError('Exported room root differs')
    for (team, _), (name, branch, spawn) in expected_names.items():
        if by_id[branch] != name or by_id[spawn] != 'EntitySpawnPoint' + team:
            raise ValueError('Exported branch or spawn differs')
    return root['m_Name'], root_id, expected_names


def compare(game, project, log, output, player):
    data = log.read_text(encoding='utf-8', errors='replace')
    if '[Matrix] PASS loadedRooms=22' not in data or '[Matrix failure]' in data:
        raise ValueError('Headless scene sweep incomplete')
    actors = set(re.findall(r'(?m)^\[Matrix actors\] ([^\r\n]+)', data))
    if len(actors) != 1 or len(next(iter(actors)).split('|')) != 4:
        raise ValueError(f'Expected the four original hero references in Splash: {actors}')
    rows = [json.loads(line.split('] ', 1)[1]) for line in data.splitlines() if line.startswith('[Matrix row] ')]
    scripts = REPO / 'legacy/recovered-source/CSharp'
    expected = original_routes((scripts / 'Levels.cs').read_text(encoding='utf-8-sig'))
    bundle = legacy_bundle.read(game)
    if legacy_bundle.sha(bundle) != legacy_bundle.SOURCE_SHA:
        raise ValueError('Unexpected original bundle')
    _, payload, entries, _, _ = legacy_bundle.unpack(bundle)
    entries = {item['name'].lower(): item for item in entries}
    paths = re.findall(r'(?m)^    path: (Assets/[^\r\n]+)', (project / 'ProjectSettings/EditorBuildSettings.asset').read_text())
    scenes = {}
    for index, path in enumerate(paths[5:], 5):
        origin = f'level{index - 1}'
        item = entries[origin]
        start = item['offset']
        scenes[Path(path).stem] = (index, origin, *original_room(
            SerializedFile(payload[start:start + item['size']]), (project / path).read_bytes()))
    for row in rows:
        key = (row['team'], row['mission'], row['step'])
        values = (row['scene'], row['layer'], row['items'], row['enemies'], row['gate'])
        if expected.pop(key) != values:
            raise ValueError(f'Original and modern room routing differ for {key}')
        index, origin, name, root_id, branches = scenes[row['scene']]
        branch_name, branch_id, spawn_id = branches[row['team'], row['layer']]
        if (row['buildIndex'], row['root'], row['branch'], row['spawnCount']) != (index, name, branch_name, 1):
            raise ValueError(f'Original and modern scene graph differ for {key}')
        row['original'] = {'file': origin, 'roomRootID': root_id, 'branchID': branch_id, 'spawnID': spawn_id}
    if expected or len(rows) != 86:
        raise ValueError('Not all original room visits were checked')
    rows.sort(key=lambda r: (r['mission'], r['team'], r['step']))
    terminal = {}
    for row in rows:
        terminal[row['team'], row['mission']] = row
    for row in terminal.values():
        goal = row['gate'].replace('KILL_EM_ALL', 'KILLEM_ALL')
        if not any(component.endswith('/' + goal) for component in row['objectives']):
            raise ValueError(f'No authored terminal objective for {row["team"]} mission {row["mission"]}')
    sha = lambda p: hashlib.sha256(p.read_bytes()).hexdigest()
    report = {'basis': 'Isolated Unity 6000.3.30f1 Windows Player 10 loaded Splash and 22 room scenes; component and spawn inspection before authored gameplay Start callbacks.',
              'dataSource': legacy_bundle.SOURCE_SHA, 'playerExecutableSha256': sha(player),
              'releaseManagedSha256': sha(player.parent / (player.stem + '_Data/Managed/Assembly-CSharp.dll')),
              'diagnosticManagedSha256': sha(log.parent / 'Assembly-CSharp.dll'),
              'heroesInOriginalSelectionOrder': next(iter(actors)).split('|'), 'roomScenes': len(scenes),
              'terminalObjectivesChecked': len(terminal),
              'slotsPerTeam': 15, 'visitsByTeam': dict(Counter(r['team'] for r in rows)), 'visits': rows}
    output.parent.mkdir(exist_ok=True, parents=True)
    output.write_text(json.dumps(report, indent=2, ensure_ascii=False) + '\n', encoding='utf-8')
    return report


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('log', type=Path)
    parser.add_argument('player', type=Path)
    parser.add_argument('output', type=Path)
    parser.add_argument('--game', type=Path, default=REPO / 'legacy/originals/d66ca361-8381-2257-70e7-1157e1ef6bd2-1711285296243.zip')
    parser.add_argument('--project', type=Path, default=REPO / 'unity-project')
    args = parser.parse_args()
    report = compare(args.game, args.project, args.log, args.output, args.player)
    print(json.dumps({k: report[k] for k in ('heroesInOriginalSelectionOrder', 'roomScenes', 'visitsByTeam')}))
