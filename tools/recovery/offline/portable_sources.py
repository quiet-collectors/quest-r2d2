"""Apply the Windows player's local data source to the pinned ILSpy export.

Call adapt(name, source) on the normalized C# export before Unity API updates.
Only the three small assets originally delivered alongside the bundle are read.
"""
from pathlib import Path

def block(text, start, end, replacement):
    begin = text.index(start)
    finish = text.index(end, begin + len(start))
    if text[begin:finish].count(start) != 1:
        raise ValueError(f"Ambiguous starting anchor {start!r}")
    return text[:begin] + replacement + text[finish:]

def adapt(name, source):
    if name == "LegoBackEnd":
        return Path(__file__).with_name("LegoBackEnd.cs.txt").read_text(encoding="utf-8")
    if name == "ParserSrcValue":
        return """using System.Collections;
public class ParserSrcValue
{
    public static Hashtable Parse()
    {
        return new Hashtable {
            { "config", "config.xml" }, { "trivia", "trivia.xml" }, { "starWarText", "text.png" }
        };
    }
}
"""
    if name == "SceneMasterFG":
        source = block(source, "\t\tHashtable hashtable;", "\t\tif (hashtable != null)",
                       "\t\tHashtable hashtable = ParserSrcValue.Parse();\n")
        source = source.replace("private WWW _starWarsTextWWW;", "private QuestGameFile _starWarsTextWWW;")
        begin = source.index("public static void LoadStarWarsText()")
        source = source[:begin] + block(source[begin:], "\t\tif (Application.platform", "\t\t_instance._loadingStarWarsText = true;",
                       "\t\t_instance._starWarsTextWWW = new QuestGameFile(ConfigParams.starWarsTextPath);\n")
        # LoadImage resizes the destination texture to the decoded PNG dimensions.
        source = source.replace("_starWarsTextWWW.texture.width", "2").replace("_starWarsTextWWW.texture.height", "2")
    if name in ("ConfigLocalizationLoader", "TriviaManager"):
        source = source.replace("WWW _strWWW;", "QuestGameFile _strWWW;")
        for method, argument in [("StartLoadFromWeb(string configFile)", "configFile"),
                                 ("RetryLoadFromWeb()", "_configFile" if name == "TriviaManager" else "_strConfigFile")]:
            begin = source.index("void " + method)
            source = source[:begin] + block(source[begin:], "\t\tif (Application.platform", "\n\t}",
                                            f"\t\t_strWWW = new QuestGameFile({argument});")
    if name == "LocalizeText":
        source = source.replace('Strings.LoadFromFile(Application.dataPath + "/../Deploy/lsw-strings-en.xml");',
                                'Strings.LoadFromStream(new QuestGameFile("config.xml").bytes);')
    return source
