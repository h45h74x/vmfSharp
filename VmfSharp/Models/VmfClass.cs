using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using VmfSharp.Interfaces;
using VmfSharp.Models.Property;

namespace VmfSharp.Models
{
  public class VmfClass : Vmf<ICollection<IVmf>>
  {
    public VmfClass(string name) : base(name, new List<IVmf>())
    {
    }

    public VmfClass(string name, IEnumerable<IVmf> properties) : base(name, new List<IVmf>(properties))
    {
    }

    // Every constructor sets a collection, so callers can use it without a null check
    [NotNull]
    public override ICollection<IVmf> Value
    {
      get => base.Value ?? throw new InvalidOperationException($"VMF class {Name} has no properties collection");
      set => base.Value = value;
    }

    public override string ToString(string indentPadding)
    {
      var stringBuilder = new StringBuilder();
      
      stringBuilder.Append(indentPadding);
      stringBuilder.AppendLine(Checked(Name));
      
      stringBuilder.Append(indentPadding);
      stringBuilder.AppendLine("{");

      var props = Value.Select(prop => prop.ToString(indentPadding + '\t'));
      foreach (var prop in props)
      {
        stringBuilder.AppendLine(prop);
      }

      stringBuilder.Append(indentPadding);
      stringBuilder.Append("}");

      return stringBuilder.ToString();
    }
  }
}