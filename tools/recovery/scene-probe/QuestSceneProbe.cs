using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace QuestRecoveryDiagnostics
{
    public static class QuestSceneProbe
    {
        [Serializable] private class Issue
        {
            public string phase, severity, exceptionType, message, stack;
            public int occurrences;
        }

        [Serializable] private class Result
        {
            public string scenePath;
            public int index, rootObjects, gameObjects, components, missingComponentSlots;
            public bool opened, inspected, released;
            public List<Issue> issues = new List<Issue>();
        }

        [Serializable] private class Sample
        {
            public string path, type, name, details;
            public bool loaded;
        }

        [Serializable] private class Summary
        {
            public string unityVersion;
            public int expected, attempted, opened, inspected, scenesWithErrors, warnings, errors;
            public bool complete;
            public List<Result> scenes = new List<Result>();
            public List<Sample> importedAssets = new List<Sample>();
            public Result assetInspection;
        }

        private static readonly object Gate = new object();
        private static readonly Dictionary<string, Issue> Issues = new Dictionary<string, Issue>();
        private static StreamWriter journal;
        private static Result active;
        private static string phase, output;

        public static void Run()
        {
            if (!Application.isBatchMode) throw new InvalidOperationException("Run this probe in a batch-mode scratch editor.");
            string[] args = Environment.GetCommandLineArgs();
            int pos = Array.IndexOf(args, "-questSceneProbeOutput");
            if (pos < 0 || pos + 1 >= args.Length)
                throw new ArgumentException("Supply -questSceneProbeOutput with a fresh directory.");
            output = Path.GetFullPath(args[pos + 1]);
            if (Directory.Exists(output) && Directory.EnumerateFileSystemEntries(output).Any())
                throw new IOException("Choose a new report directory: " + output);
            Directory.CreateDirectory(output);
            string[] paths = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
            if (paths.Length != 27 || paths.Distinct().Count() != 27 ||
                paths.Any(p => !p.StartsWith("Assets/Recovered/Scenes/", StringComparison.Ordinal)) ||
                !paths[0].EndsWith("/PreloaderFullGame.unity", StringComparison.Ordinal))
                throw new InvalidDataException("Expected the 27 distinct recovered build scenes in original order.");
            var summary = new Summary { unityVersion = Application.unityVersion, expected = paths.Length };
            using (journal = new StreamWriter(Path.Combine(output, "events.tsv")))
            {
                journal.AutoFlush = true;
                journal.WriteLine("utc\tscene\tphase\tseverity\tmessage\tstack");
                Application.logMessageReceivedThreaded += OnLog;
                try
                {
                    for (int i = 0; i < paths.Length; i++)
                    {
                        Result result = new Result { index = i, scenePath = paths[i] };
                        Begin(result, "open");
                        try
                        {
                            Scene scene = EditorSceneManager.OpenScene(paths[i], OpenSceneMode.Single);
                            result.opened = scene.IsValid() && scene.isLoaded && scene.path == paths[i];
                            if (!result.opened) throw new IOException("Editor did not open the requested scene.");
                            SetPhase("inspect");
                            GameObject[] roots = scene.GetRootGameObjects();
                            result.rootObjects = roots.Length;
                            foreach (GameObject root in roots)
                            {
                                foreach (Transform item in root.GetComponentsInChildren<Transform>(true))
                                {
                                    result.gameObjects++;
                                    Component[] components = item.GetComponents<Component>();
                                    result.components += components.Length;
                                    foreach (Component component in components)
                                        if (component == null) result.missingComponentSlots++;
                                }
                            }
                            result.inspected = true;
                        }
                        catch (Exception exception)
                        {
                            Capture(exception);
                        }
                        finally
                        {
                            SetPhase("release");
                            try
                            {
                                EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                                result.released = true;
                            }
                            catch (Exception exception)
                            {
                                Capture(exception);
                            }
                            Finish();
                        }
                        summary.scenes.Add(result);
                        summary.attempted++;
                        if (result.opened) summary.opened++;
                        if (result.inspected) summary.inspected++;
                        if (result.issues.Any(IsError)) summary.scenesWithErrors++;
                        string report = i.ToString("D2", CultureInfo.InvariantCulture) + "-" +
                            Path.GetFileNameWithoutExtension(paths[i]) + ".json";
                        WriteReport(report, result);
                        UpdateSummary(summary);
                    }
                    if (summary.scenesWithErrors > 0 || Array.IndexOf(args, "-questProbeAssets") >= 0)
                    {
                        summary.assetInspection = new Result { index = -1, scenePath = "(imported assets)" };
                        Begin(summary.assetInspection, "asset-probe");
                        try { InspectAssets(summary); }
                        catch (Exception exception) { Capture(exception); }
                        finally { Finish(); }
                    }
                    summary.complete = summary.attempted == summary.expected;
                    UpdateSummary(summary);
                }
                finally
                {
                    Application.logMessageReceivedThreaded -= OnLog;
                    lock (Gate) active = null;
                }
            }
            Debug.Log("QUEST_SCENE_PROBE_COMPLETE scenes=" + summary.attempted + " withErrors=" +
                      summary.scenesWithErrors + " output=" + output);
        }

        private static void Begin(Result result, string stage)
        {
            lock (Gate)
            {
                Issues.Clear();
                active = result;
                phase = stage;
                Event("begin", "", "");
            }
        }

        private static void SetPhase(string value)
        {
            lock (Gate) { phase = value; Event("begin", "", ""); }
        }

        private static void Finish()
        {
            lock (Gate)
            {
                Event("done", "", "");
                active = null;
            }
        }

        private static void Capture(Exception e)
        {
            OnLog(e.GetType().FullName + ": " + e.Message, e.StackTrace ?? "", LogType.Exception);
        }

        private static void OnLog(string message, string stack, LogType type)
        {
            if (type == LogType.Log) return;
            lock (Gate)
            {
                if (active == null) return;
                string key = phase + "\0" + type + "\0" + message + "\0" + stack;
                if (!Issues.TryGetValue(key, out Issue issue))
                {
                    int colon = message.IndexOf(':');
                    string prefix = colon > 0 && colon < 160 ? message.Substring(0, colon).Trim() : "";
                    issue = new Issue { phase = phase, severity = type.ToString(),
                        exceptionType = prefix.EndsWith("Exception", StringComparison.Ordinal) ? prefix : "",
                        message = message, stack = stack };
                    Issues.Add(key, issue);
                    active.issues.Add(issue);
                    Event(issue.severity, message, stack);
                }
                issue.occurrences++;
            }
        }

        private static string Escape(string value)
        {
            return (value ?? "").Replace("\\", "\\\\").Replace("\r", "\\r").Replace("\n", "\\n").Replace("\t", "\\t");
        }

        private static void Event(string severity, string message, string stack)
        {
            journal.WriteLine(string.Join("\t", DateTime.UtcNow.ToString("O", CultureInfo.InvariantCulture),
                active.scenePath, phase, severity, Escape(message), Escape(stack)));
        }

        private static bool IsError(Issue issue) { return issue.severity != "Warning"; }

        private static void WriteReport(string name, object record)
        {
            string final = Path.Combine(output, name);
            string temp = final + ".tmp";
            File.WriteAllText(temp, JsonUtility.ToJson(record, true));
            if (File.Exists(final)) File.Replace(temp, final, null);
            else File.Move(temp, final);
        }

        private static void UpdateSummary(Summary report)
        {
            var issues = report.scenes.SelectMany(s => s.issues);
            if (report.assetInspection != null) issues = issues.Concat(report.assetInspection.issues);
            report.errors = issues.Where(IsError).Sum(i => i.occurrences);
            report.warnings = issues.Where(i => !IsError(i)).Sum(i => i.occurrences);
            WriteReport("summary.json", report);
        }

        private static void InspectAssets(Summary report)
        {
            var paths = new List<string> { "Assets/Recovered/Texture2D/screen_interference.asset" };
            foreach (string kind in new[] { "Font", "Mesh", "Prefab", "Material" })
            {
                string folder = kind == "Prefab" ? "PrefabInstance" : kind;
                string first = AssetDatabase.FindAssets("t:" + kind, new[] { "Assets/Recovered/" + folder })
                    .Select(AssetDatabase.GUIDToAssetPath).OrderBy(s => s, StringComparer.Ordinal).FirstOrDefault();
                if (first != null) paths.Add(first);
            }
            foreach (string path in paths)
            {
                var row = new Sample { path = path };
                report.importedAssets.Add(row);
                try
                {
                    UnityEngine.Object asset = AssetDatabase.LoadMainAssetAtPath(path);
                    row.loaded = asset != null;
                    if (!row.loaded) continue;
                    row.name = asset.name;
                    row.type = asset.GetType().FullName;
                    if (asset is Texture2D t)
                    {
                        row.details = $"{t.width}x{t.height} {t.format} readable={t.isReadable}";
                        if (t.isReadable) row.details += " firstPixel=" + t.GetPixel(0, 0);
                    }
                    else if (asset is Mesh m) row.details = $"vertices={m.vertexCount} submeshes={m.subMeshCount}";
                    else if (asset is Font f) row.details = $"dynamic={f.dynamic} size={f.fontSize}";
                    else if (asset is GameObject g) row.details = "transforms=" + g.GetComponentsInChildren<Transform>(true).Length;
                    else if (asset is Material mat) row.details = "shader=" + (mat.shader == null ? "(missing)" : mat.shader.name);
                }
                catch (Exception exception) { Capture(exception); }
            }
        }
    }
}
