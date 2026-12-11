using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.Script.Serialization;
using Mono.Cecil;

internal static class ReadGameMetadata
{
    private static void Visit(TypeDefinition type, string sourceType, List<object> types)
    {
        var fields = type.Fields.Where(field => !field.IsStatic && !field.IsNotSerialized &&
            (field.IsPublic || field.CustomAttributes.Any(a => a.AttributeType.FullName == "UnityEngine.SerializeField")));
        types.Add(new {
            token = "0x" + type.MetadataToken.ToInt32().ToString("x8"),
            name = type.Name, ns = type.Namespace, full_name = type.FullName,
            declaring_type = type.DeclaringType == null ? null : type.DeclaringType.FullName,
            source_type = sourceType, base_type = type.BaseType == null ? null : type.BaseType.FullName,
            methods = type.Methods.Count,
            serialized_field_candidates = fields.Select(f => new {name = f.Name, type = f.FieldType.FullName}).ToArray()
        });
        foreach (var nested in type.NestedTypes)
            Visit(nested, sourceType, types);
    }

    public static void Main(string[] args)
    {
        using (var assembly = AssemblyDefinition.ReadAssembly(args[0]))
        {
            var module = assembly.MainModule;
            var types = new List<object>();
            foreach (var type in module.Types.Where(t => t.Name != "<Module>"))
                Visit(type, type.FullName, types);
            var unityReferences = module.GetMemberReferences()
                .Where(m => m.DeclaringType.Scope.Name == "UnityEngine")
                .Select(m => m.FullName).Distinct().OrderBy(s => s, StringComparer.Ordinal).ToArray();
            var data = new {
                file = Path.GetFileName(args[0]), assembly = assembly.Name.FullName,
                module = module.Name, mvid = module.Mvid.ToString(),
                references = module.AssemblyReferences.Select(r => r.FullName).ToArray(),
                unity_member_references = unityReferences, types = types.ToArray()
            };
            var serializer = new JavaScriptSerializer {MaxJsonLength = Int32.MaxValue};
            File.WriteAllText(args[1], serializer.Serialize(data), new UTF8Encoding(false));
        }
    }
}
