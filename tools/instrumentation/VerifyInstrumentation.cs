// Verify that removing the inserted log sequences restores every original IL instruction.
using System;
using System.Linq;
using System.Collections.Generic;
using Mono.Cecil;
using Mono.Cecil.Cil;
using Mono.Cecil.Rocks;
class VerifyInstrumentation {
 static List<Instruction> Strip(MethodDefinition m,string prefix) {
  m.Body.SimplifyMacros();var ins=m.Body.Instructions.ToList();var keep=new List<Instruction>();
  for(int j=0;j<ins.Count;j++) {
   var s=ins[j].Operand as string;
   if(ins[j].OpCode==OpCodes.Ldstr && s!=null && s.StartsWith(prefix)) {
    if(j+1>=ins.Count || ins[j+1].OpCode!=OpCodes.Call || ((MethodReference)ins[j+1].Operand).FullName!="System.Void UnityEngine.Debug::Log(System.Object)")throw new Exception("Malformed log pair");
    j++;
    if(s.Contains(" ARG ")) {
     if(ins[j+1].OpCode!=OpCodes.Ldarg || ins[j+2].OpCode!=OpCodes.Box || ins[j+3].OpCode!=OpCodes.Call || ((MethodReference)ins[j+3].Operand).FullName!="System.Void UnityEngine.Debug::Log(System.Object)")throw new Exception("Malformed arg log");
     j+=3;
    }
   } else keep.Add(ins[j]);
  }
  return keep;
 }
 static int Index(List<Instruction> list,Instruction i) { while(i!=null && !list.Contains(i))i=i.Next;return i==null?list.Count:list.IndexOf(i); }
 static string Operand(object x,List<Instruction> list) {
  if(x==null)return "";
  var t=x as Instruction;if(t!=null)return "branch:"+Index(list,t);
  var a=x as Instruction[];if(a!=null)return "switch:"+String.Join(",",a.Select(i=>Index(list,i)));
  var v=x as VariableDefinition;if(v!=null)return "local:"+v.Index;
  var p=x as ParameterDefinition;if(p!=null)return "arg:"+p.Index;
  var mr=x as MemberReference;if(mr!=null)return mr.FullName;
  return x.ToString();
 }
 static string[] Model(MethodDefinition m,List<Instruction> list) {return list.Select(i=>i.OpCode.Name+" "+Operand(i.Operand,list)).ToArray();}
 static void Main(string[] a) {
  if(a.Length!=3)throw new Exception("VerifyInstrumentation ORIGINAL PATCHED MARKER");
  using(var original=ModuleDefinition.ReadModule(a[0]))using(var patched=ModuleDefinition.ReadModule(a[1])) {
   if(original.RuntimeVersion!=patched.RuntimeVersion)throw new Exception("Runtime changed");
   if(!original.AssemblyReferences.Select(r=>r.FullName).SequenceEqual(patched.AssemblyReferences.Select(r=>r.FullName)))throw new Exception("References changed");
   if(!original.Types.Select(t=>t.FullName).SequenceEqual(patched.Types.Select(t=>t.FullName)))throw new Exception("Types changed");
   var om=original.Types.SelectMany(t=>t.Methods).ToArray();var pm=patched.Types.SelectMany(t=>t.Methods).ToArray();
   if(om.Length!=pm.Length)throw new Exception("Method count changed");
   int checkedMethods=0;
   for(int j=0;j<om.Length;j++) {
    var o=om[j];var p=pm[j];if(o.FullName!=p.FullName || o.Attributes!=p.Attributes || o.ImplAttributes!=p.ImplAttributes || o.HasBody!=p.HasBody)throw new Exception("Method identity changed");
    if(!o.HasBody)continue;
    if(!o.Body.Variables.Select(v=>v.VariableType.FullName).SequenceEqual(p.Body.Variables.Select(v=>v.VariableType.FullName)))throw new Exception("Locals changed "+o.FullName);
    var ol=Strip(o,"[R2D2:"+a[2]+"]");var pl=Strip(p,"[R2D2:"+a[2]+"]");
    if(!Model(o,ol).SequenceEqual(Model(p,pl)))throw new Exception("Non-diagnostic IL difference "+o.FullName);
    if(o.Body.ExceptionHandlers.Count!=p.Body.ExceptionHandlers.Count)throw new Exception("EH count changed");
    for(int k=0;k<o.Body.ExceptionHandlers.Count;k++) {
     var oe=o.Body.ExceptionHandlers[k];var pe=p.Body.ExceptionHandlers[k];
     if(oe.HandlerType!=pe.HandlerType || Index(ol,oe.TryStart)!=Index(pl,pe.TryStart) || Index(ol,oe.TryEnd)!=Index(pl,pe.TryEnd) || Index(ol,oe.HandlerStart)!=Index(pl,pe.HandlerStart) || Index(ol,oe.HandlerEnd)!=Index(pl,pe.HandlerEnd) || Index(ol,oe.FilterStart)!=Index(pl,pe.FilterStart))throw new Exception("EH changed");
    }
    checkedMethods++;
   }
   foreach(var ot in original.Types) {var pt=patched.Types.First(t=>t.FullName==ot.FullName);if(!ot.Fields.Select(f=>f.FullName).SequenceEqual(pt.Fields.Select(f=>f.FullName)))throw new Exception("Fields changed "+ot.FullName);}
   Console.WriteLine("PASS: "+checkedMethods+" method bodies match original after removing diagnostic logging; runtime, references, types, fields and EH preserved.");
  }
 }
}
