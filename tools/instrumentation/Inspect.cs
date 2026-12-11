using System;
using System.Linq;
using Mono.Cecil;
using Mono.Cecil.Cil;
class Inspect {
static void Main(string[] a) {
var m=ModuleDefinition.ReadModule(a[0]);
foreach(var t in m.Types) foreach(var f in t.Methods) if(f.HasBody && a.Skip(1).Any(p => (t.Name+"::"+f.Name).Contains(p))) {
Console.WriteLine("\nMETHOD "+f.FullName+" TOKEN "+f.MetadataToken+" RVA "+f.RVA.ToString("x"));
foreach(var i in f.Body.Instructions) Console.WriteLine(i);
}
}
}
