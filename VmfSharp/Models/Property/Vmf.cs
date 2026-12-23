using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using VmfSharp.Interfaces;

namespace VmfSharp.Models.Property
{
  public class Vmf<TValue> : IVmf
  {
    public string Name { get; }
    // null when only the name was given and TValue is a reference type; written as ""
    [MaybeNull]
    public virtual TValue Value { get; set; }

    public Vmf(string name) => Name = name;
    public Vmf(string name, TValue value) : this(name) => Value = value;

    public virtual string GetValueString() =>
      (Value is IFormattable number ? number.ToString(null, CultureInfo.InvariantCulture) : Value?.ToString())
      ?? string.Empty;

    public override string ToString() => ToString(0);

    public string ToString(int indentation) => ToString(GetIndentPadding(indentation));
    public virtual string ToString(string indentPadding) =>
      indentPadding + $"\"{Checked(Name)}\" \"{Checked(GetValueString())}\"";
    protected static string GetIndentPadding(int indentation) => new string('\t', indentation);

    // VMF has no escape for these: a quote ends the string early, a line break leaves it open
    private protected static string Checked(string? text) =>
      text?.IndexOfAny(new[] {'"', '\r', '\n'}) >= 0
        ? throw new ArgumentException($"VMF cannot contain quotes or line breaks: {text}")
        : text ?? string.Empty;
  }
}