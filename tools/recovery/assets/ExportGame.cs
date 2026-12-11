using System;
using System.IO;
using uTinyRipper;
using uTinyRipper.Converters;
using uTinyRipper.Layout;

internal static class ExportGame
{
    public static void Main(string[] args)
    {
        if (args.Length != 2 || !Directory.Exists(args[0]) || Directory.Exists(args[1]))
            throw new ArgumentException("Supply a staged WebPlayer folder and fresh export destination.");
        Logger.Instance = uTinyRipperConsole.ConsoleLogger.Instance;
        var source = Path.GetFullPath(args[0]);
        var output = Path.GetFullPath(args[1]);
        var layout = new LayoutInfo(uTinyRipper.Version.Parse("2.5.1f5"),
            Platform.WebPlayerLZMAStreamed, TransferInstructionFlags.SerializeGameRelease);
        using (var game = GameStructure.Load(new[] { source }, layout))
        {
            using (var deps = new StreamWriter(output + "-dependencies.tsv"))
                foreach (var file in game.FileCollection.GameFiles.Values)
                    foreach (var dep in file.Dependencies)
                        deps.WriteLine(string.Join("\t", file.Name, dep.PathNameOrigin, dep.AssetPath, dep.Guid, dep.Type));
            using (var missing = new StreamWriter(output + "-unread-components.tsv"))
                foreach (var obj in game.FileCollection.FetchAssets())
                    if (obj is uTinyRipper.Classes.MonoBehaviour mb && mb.Structure == null)
                        missing.WriteLine(string.Join("\t", mb.File.Name, mb.PathID, mb.File.GetAssetEntry(mb.PathID).ByteSize,
                            mb.Script.ToLogString(mb.File), mb.GameObject.FindAsset(mb.File)?.Name ?? mb.Name));
            using (var stats = new StreamWriter(output + "-component-reads.tsv"))
                foreach (var pair in uTinyRipper.Classes.MonoBehaviour.QuestStructureReads)
                    stats.WriteLine(pair.Key + "\t" + pair.Value);
            using (var map = new StreamWriter(output + "-scripts.tsv"))
            {
                foreach (var asset in game.FileCollection.FetchAssets())
                    if (asset is uTinyRipper.Classes.MonoScript script)
                        map.WriteLine(string.Join("\t", script.File.Name, script.PathID,
                            script.ClassName, script.AssemblyName, script.GUID, script.PathName));
            }
            game.FileCollection.Exporter.OverrideExporter(ClassIDType.TextAsset, new TextAssetExporter());
            game.FileCollection.Exporter.OverrideExporter(ClassIDType.Font, new FontAssetExporter());
            game.Export(output, asset => true);
        }
        Console.WriteLine("QUEST_EXPORT_COMPLETE");
    }
}
