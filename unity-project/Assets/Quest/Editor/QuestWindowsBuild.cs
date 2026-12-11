using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.Rendering;

namespace QuestR2D2.EditorTools
{
    public static class QuestWindowsBuild
    {
        public static void Build()
        {
            string[] args = Environment.GetCommandLineArgs();
            int index = Array.IndexOf(args, "-questOutput");
            if (index < 0 || index + 1 >= args.Length)
                throw new ArgumentException("Supply -questOutput and a new output directory.");
            string output = Path.GetFullPath(args[index + 1]);
            if (Directory.Exists(output) && Directory.EnumerateFileSystemEntries(output).Any())
                throw new IOException("Choose an empty build directory: " + output);
            string[] scenes = EditorBuildSettings.scenes.Where(scene => scene.enabled).Select(scene => scene.path).ToArray();
            if (scenes.Length == 0 || !string.Equals(Path.GetFileNameWithoutExtension(scenes[0]), "PreloaderFullGame", StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("Expected the recovered Preloader as the first enabled build scene.");
            foreach (string scene in scenes)
                if (AssetDatabase.LoadAssetAtPath<SceneAsset>(scene) == null)
                    throw new InvalidDataException("Missing recovered scene: " + scene);
            foreach (string file in new[] { "config.xml", "trivia.xml", "text.png" })
                if (!File.Exists(Path.Combine(Application.streamingAssetsPath, "Quest", file)))
                    throw new FileNotFoundException("Missing original game resource", file);

            PlayerSettings.companyName = "Quest R2D2 Restoration";
            PlayerSettings.productName = "The Quest for R2-D2";
            PlayerSettings.defaultScreenWidth = 750;
            PlayerSettings.defaultScreenHeight = 500;
            PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.StandaloneWindows64, false);
            PlayerSettings.SetGraphicsAPIs(BuildTarget.StandaloneWindows64, new[] { GraphicsDeviceType.Direct3D11 });
            var options = new BuildPlayerOptions {
                scenes = scenes,
                locationPathName = Path.Combine(output, "QuestForR2D2.exe"),
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.StrictMode,
            };
            BuildReport report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result != BuildResult.Succeeded)
                throw new Exception("Windows build failed. See Editor log: " + report.summary.result);
            Debug.Log("Windows x64 build created: " + report.summary.outputPath);
        }
    }
}
