using System.Collections;
public class ParserSrcValue
{
    public static Hashtable Parse()
    {
        return new Hashtable {
            { "config", "config.xml" }, { "trivia", "trivia.xml" }, { "starWarText", "text.png" }
        };
    }
}
