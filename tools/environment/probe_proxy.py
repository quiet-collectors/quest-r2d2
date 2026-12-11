"""Fetch exact game URLs only through the specified running Flashpoint loopback proxy.

This verifies server responses, not which bytes a browser cache actually executed.
Run markers in the Unity log are still required for instrumented builds.
"""
import argparse, datetime, hashlib, http.client, json, pathlib, urllib.parse

BASE = 'http://files.maskofdestiny.com/LEGO/gms/download/StarWars/QuestForR2-D2.zip/QuestForR2-D2/'
QUERY = '?config=config.xml&starWarText=text.png&trivia=trivia.xml&be=Info&retUrl=&obiwanURL=&anakinURL=&asajjURL=&dookuURL='

def main():
    p = argparse.ArgumentParser(description=__doc__)
    p.add_argument('--out', type=pathlib.Path, required=True)
    p.add_argument('--port', type=int, default=22500)
    p.add_argument('--bundle', default='LegoStarWars-QuestForR2D2-1.7.3c-en.unity3d')
    a = p.parse_args(); a.out.mkdir(parents=True, exist_ok=True); rows = []
    for name in ['Launcher.html', 'config.xml', 'trivia.xml', 'text.png', a.bundle + QUERY]:
        url = BASE + name; c = http.client.HTTPConnection('127.0.0.1', a.port, timeout=30)
        try:
            c.request('GET', url, headers={'Host': urllib.parse.urlsplit(url).netloc,
                                          'Connection': 'close', 'User-Agent': 'Quest-R2D2-Diagnostic-Probe'})
            r = c.getresponse(); data = r.read(); filename = name.split('?')[0]
            (a.out / filename).write_bytes(data)
            rows.append(dict(url=url, method='GET', status=r.status, headers=dict(r.getheaders()),
                             size=len(data), sha256=hashlib.sha256(data).hexdigest(),
                             captured_at=datetime.datetime.now().astimezone().isoformat()))
        finally:
            c.close()
    (a.out / 'responses.json').write_text(json.dumps(rows, indent=2), encoding='utf-8')
    print(json.dumps(rows, indent=2))
    if any(r['status'] != 200 for r in rows):
        raise SystemExit(1)

if __name__ == '__main__':
    main()
