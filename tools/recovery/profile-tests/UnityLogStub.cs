// Test-only adapter for Unity's native logger under the desktop CLR.
// All campaign classes, XML serialization and XML parsing come from the game DLL.
namespace UnityEngine
{
    public static class Debug
    {
        public static void Log(object value) { System.Console.WriteLine(value); }
    }
}
