using System;
using System.IO;
using System.Globalization;
using System.Linq;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using Mono.Cecil;
using Mono.Cecil.Cil;

class CompareGameIl
{
    static string Hash(string s)
    { using (var h=SHA256.Create()) return BitConverter.ToString(h.ComputeHash(Encoding.UTF8.GetBytes(s))).Replace("-","").ToLowerInvariant(); }

    static string Operand(object x)
    {
        if (x==null) return "";
        var target=x as Instruction;
        if (target!=null) return target.Offset.ToString();
        var targets=x as Instruction[];
        if (targets!=null) return string.Join(",",targets.Select(v=>v.Offset.ToString()));
        var variable=x as VariableDefinition;
        if (variable!=null) return "V"+variable.Index;
        var param=x as ParameterDefinition;
        if (param!=null) return "P"+param.Index;
        var member=x as MemberReference;
        if (member!=null) return member.FullName;
        if (x is string) return "str:"+Convert.ToBase64String(Encoding.UTF8.GetBytes((string)x));
        if (x is float) return BitConverter.ToString(BitConverter.GetBytes((float)x));
        if (x is double) return BitConverter.ToString(BitConverter.GetBytes((double)x));
        return Convert.ToString(x,CultureInfo.InvariantCulture);
    }

    static void Dump(string dll, string output)
    {
        using (var module=ModuleDefinition.ReadModule(dll))
        using (var writer=new StreamWriter(output,false,new UTF8Encoding(false)))
        {
            foreach(var r in module.AssemblyReferences.OrderBy(v=>v.FullName,StringComparer.Ordinal))
                writer.WriteLine("ref\t"+r.FullName);
            foreach(var t in module.GetTypes().OrderBy(v=>v.FullName,StringComparer.Ordinal))
            {
                writer.WriteLine("type\t"+t.FullName+"\t"+t.Attributes+"\t"+(t.BaseType==null?"":t.BaseType.FullName));
                foreach(var i in t.Interfaces.OrderBy(v=>v.InterfaceType.FullName,StringComparer.Ordinal))
                    writer.WriteLine("interface\t"+t.FullName+"\t"+i.InterfaceType.FullName);
                foreach(var f in t.Fields.OrderBy(v=>v.FullName,StringComparer.Ordinal))
                    writer.WriteLine("field\t"+f.FullName+"\t"+f.Attributes+"\t"+Operand(f.Constant)+"\t"+BitConverter.ToString(f.InitialValue));
                foreach(var m in t.Methods.OrderBy(v=>v.FullName,StringComparer.Ordinal))
                {
                    var b=new StringBuilder();
                    if(m.HasBody)
                    {
                        b.AppendLine(m.Body.InitLocals+" "+m.Body.MaxStackSize);
                        foreach(var v in m.Body.Variables) b.AppendLine("var "+v.VariableType.FullName);
                        foreach(var e in m.Body.ExceptionHandlers)
                            b.AppendLine(e.HandlerType+" "+Operand(e.CatchType)+" "+Operand(e.TryStart)+" "+Operand(e.TryEnd)+" "+
                                Operand(e.HandlerStart)+" "+Operand(e.HandlerEnd)+" "+Operand(e.FilterStart));
                        foreach(var i in m.Body.Instructions) b.AppendLine(i.OpCode.Name+" "+Operand(i.Operand));
                    }
                    writer.WriteLine("method\t"+m.FullName+"\t"+m.Attributes+"\t"+m.ImplAttributes+"\t"+Hash(b.ToString()));
                }
            }
        }
    }
    static void Main(string[] args) { Dump(args[0],args[1]); }
}
