STATIC IL REFERENCE HELPER

This is the small reader used during the investigation. It reads a managed PE;
it does not load or execute the game assembly. It is not a Unity asset extractor,
C# decompiler, patcher, complete IL verifier, or build tool.

Use a separate Python environment with requirements.txt. Place the extracted
Assembly - CSharp.dll in tools/internal/ beside this script's directory.
Expected SHA-256:
65dd546e2f7b6c50818484b9e285c184a7223824dc5023949402a142c8ea196d

From the package root, an example invocation is:
python tools/disasm_reference.py LegoBackEndGetURLs LegoBackEndHttpUtil

Arguments are substring filters over method names. No filter prints no methods.
The script also checks tools/vendor on the import path; this folder is not
included because ordinary imports from the prepared environment suffice.
The original game DLL and the Python dependencies are not bundled here.
This helper was used successfully for the supplied DLL and the selected methods;
it is not claimed to parse arbitrary game binaries or extract all assets.
