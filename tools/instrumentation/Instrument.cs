// Diagnostic instrumentation only. Does not bypass failures or alter mission selection.
// Build with .NET Framework csc + Mono.Cecil 0.11.6 net40 and Mono.Cecil.Rocks.
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Security.Cryptography;
using Mono.Cecil;
using Mono.Cecil.Cil;
using Mono.Cecil.Rocks;
class Instrument {
 const string Expected = "65dd546e2f7b6c50818484b9e285c184a7223824dc5023949402a142c8ea196d";
 static string Hash(string p) { using(var h=SHA256.Create()) return BitConverter.ToString(h.ComputeHash(File.ReadAllBytes(p))).Replace("-", "").ToLowerInvariant(); }
 static readonly HashSet<string> Targets = new HashSet<string> {
  "SceneMasterFG::Start", "GuiLevelGridManager::selectLevel", "GuiMainMenuManager::goToSection", "GuiMainMenuManager::showSection", "GuiMainMenuManager::hideSection",
  "GuiLevelGridManager::hideContents", "GuiLevelSelected::Show", "GuiLevelSelected::reset", "GuiLevelSelected::colorizeGui", "GuiLevelSelected::showContents", "GuiLevelSelected::showLevel", "GuiLevelSelected::OnShown",
  "GuiObjectiveImage::setObjectiveImage", "GuiObjectiveImage::setTexture", "GridLevel::goToSelected", "GridLevel::setVisible", "AnimCameraPosition::goToSection",
  "GuiLevelSelected::StartButtonHandle", "GuiMainMenuManager::onLevelLoadingShown", "SceneMasterFG::ShowLoadLevelPreloader", "SceneMasterFG::SwitchToFirstRoom",
  "GuiTextScrollManager::OnGetURLDone", "GuiTextScrollManager::OnLoadDone", "BackEnd::OnLoadDone"
 };
 static void LogBefore(MethodDefinition m, Instruction target, string message, MethodReference log, bool redirect) {
  var il=m.Body.GetILProcessor(); var str=il.Create(OpCodes.Ldstr, message); var call=il.Create(OpCodes.Call, log);
  if(redirect) {
   foreach(var i in m.Body.Instructions) {
    if(i.Operand==target) i.Operand=str;
    var choices=i.Operand as Instruction[];
    if(choices!=null) for(int j=0;j<choices.Length;j++) if(choices[j]==target) choices[j]=str;
   }
   foreach(var e in m.Body.ExceptionHandlers) {
    if(e.TryStart==target)e.TryStart=str; if(e.TryEnd==target)e.TryEnd=str;
    if(e.HandlerStart==target)e.HandlerStart=str; if(e.HandlerEnd==target)e.HandlerEnd=str;
    if(e.FilterStart==target)e.FilterStart=str;
   }
  }
  il.InsertBefore(target,str); il.InsertBefore(target,call);
 }
 static int Main(string[] a) {
  if(a.Length<3 || a.Length>4) { Console.Error.WriteLine("Instrument INPUT.dll OUTPUT.dll BUILD_MARKER [scheduler]"); return 2; }
  bool scheduler=a.Length==4 && a[3]=="scheduler";
  if(a.Length==4 && !scheduler)throw new ArgumentException("Unknown instrumentation mode");
  if(scheduler) foreach(var n in new [] { "GuiLevelSelected::Awake", "GuiLevelSelected::Start", "GuiLevelGridManager::Hide", "GuiLevelGridManager::hideLevels", "GuiLevelGridManager::hideLevelGridGUI", "GuiLevelGridManager::OnHidden", "GuiLevelGridManager::onLevelsHidden", "GuiLevelGridManager::setLevelsVisible", "IntervalEx::SetInterval", "IntervalEx::ClearInterval", "CustomTimerEx::Wake", "CustomTimerEx::Sleep", "CustomTimerEx::UpdateTimer", "GridLevel::startFromAnim" }) Targets.Add(n);
  if(Hash(a[0])!=Expected) throw new InvalidDataException("Unexpected source DLL SHA256");
  if(!System.Text.RegularExpressions.Regex.IsMatch(a[2],"^[A-Za-z0-9._-]+$")) throw new ArgumentException("Unsafe marker");
  var module=ModuleDefinition.ReadModule(a[0]);
  var all=module.Types.SelectMany(t=>t.Methods).Where(m=>m.HasBody).ToArray();
  var log=all.SelectMany(m=>m.Body.Instructions).Select(i=>i.Operand as MethodReference).First(r=>r!=null && r.FullName=="System.Void UnityEngine.Debug::Log(System.Object)");
  int count=0;
  foreach(var m in all) {
   var n=m.DeclaringType.Name+"::"+m.Name;
   if(!Targets.Contains(n))continue;
   var old=m.Body.Instructions.ToArray();
   var offsets=old.ToDictionary(i=>i,i=>i.Offset);
   m.Body.SimplifyMacros();
   string prefix="[R2D2:"+a[2]+"] "+n+"/"+m.Parameters.Count;
   // UpdateTimer runs every frame. Record only the actual due callback dispatch.
   bool dispatchOnly=scheduler && n=="CustomTimerEx::UpdateTimer";
   if(!dispatchOnly) LogBefore(m,old[0],prefix+" ENTER",log,false);
   // Log around calls on the transition, but avoid flooding startup and sound/section internals.
   bool fine=n.StartsWith("GuiLevelSelected::") || n.StartsWith("GuiObjectiveImage::") || n=="GridLevel::goToSelected" || (scheduler && (n.StartsWith("GuiLevelGridManager::") || n=="GuiMainMenuManager::showSection" || n=="CustomTimerEx::UpdateTimer"));
   foreach(var i in old) {
    if(!dispatchOnly && i.OpCode==OpCodes.Ret) LogBefore(m,i,prefix+" EXIT",log,true);
    if(scheduler && n=="GuiMainMenuManager::showSection" && i.OpCode==OpCodes.Ldftn) LogBefore(m,i,prefix+" BIND "+((MethodReference)i.Operand).FullName,log,true);
    if(fine && (i.OpCode==OpCodes.Call || i.OpCode==OpCodes.Callvirt || i.OpCode==OpCodes.Newobj)) {
     var r=i.Operand as MethodReference;
     if(r==null || r.DeclaringType.FullName=="UnityEngine.Debug")continue;
     string desc=prefix+" IL_"+offsets[i].ToString("x4")+" "+r.FullName;
     LogBefore(m,i,desc+" BEFORE",log,true);
     var il=m.Body.GetILProcessor();var s=il.Create(OpCodes.Ldstr,desc+" AFTER");il.InsertAfter(i,s);il.InsertAfter(s,il.Create(OpCodes.Call,log));
    }
   }
   // Explicit parameter values reuse existing runtime type identities.
   var p=m.Parameters.FirstOrDefault(x=>x.ParameterType.FullName=="System.Int32" || x.ParameterType.FullName=="CommResult");
   if(p!=null && !dispatchOnly) {
    var first=m.Body.Instructions[0];var il=m.Body.GetILProcessor();
    il.InsertBefore(first,il.Create(OpCodes.Ldstr,prefix+" ARG "+p.Name));il.InsertBefore(first,il.Create(OpCodes.Call,log));
    il.InsertBefore(first,il.Create(OpCodes.Ldarg,p));il.InsertBefore(first,il.Create(OpCodes.Box,p.ParameterType));il.InsertBefore(first,il.Create(OpCodes.Call,log));
   }
   m.Body.MaxStackSize+=4;
   Console.WriteLine(prefix+" token="+m.MetadataToken+" originalRVA=0x"+m.RVA.ToString("x"));count++;
  }
  if(count<20)throw new InvalidDataException("Missing instrumentation targets");
  module.Write(a[1]);
  using(var check=ModuleDefinition.ReadModule(a[1])) {
   if(check.Types.Count!=module.Types.Count)throw new InvalidDataException("Type count changed");
  }
  Console.WriteLine("output_sha256="+Hash(a[1])+" methods="+count);
  return 0;
 }
}
