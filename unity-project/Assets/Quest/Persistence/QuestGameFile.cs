using System.IO;
using UnityEngine;

// The original loaders poll for bytes on a later frame. Windows builds ship
// these three small resources in StreamingAssets beside the rest of the game.
public sealed class QuestGameFile
{
    public readonly byte[] bytes;
    public bool isDone { get { return true; } }
    public float progress { get { return 1f; } }

    public QuestGameFile(string name)
    {
        if (name != "config.xml" && name != "trivia.xml" && name != "text.png")
            throw new InvalidDataException("Unexpected Quest resource: " + name);
        string path = Path.Combine(Application.streamingAssetsPath, "Quest", name);
        try { bytes = File.ReadAllBytes(path); }
        catch (IOException ex) { Debug.LogError(path + ": " + ex.Message); bytes = new byte[0]; }
    }
}
