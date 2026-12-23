# vmfSharp

A small C# library that produces the text of Source engine `.vmf` (Valve Map Format) files for Hammer.

## Vision

Typed VMF output with no dependencies. The library knows the VMF text format, not your source data or your game. Your project owns the map model.

## Capabilities

- Typed key-value properties: `VmfString`, `VmfInt`, `VmfBool` (writes `1` or `0`), `VmfDecimal`, `VmfRgb`, `VmfVertex` (writes `(x y z)`), `VmfObject` (uses `ToString()` of any object).
- Nested blocks with tab indentation: `VmfClass`.
- Value types: `Vertex` (3D point, `double`) and `Rgb` (color, `byte`).
- Interfaces for your own model: `IVmf`, `IVmfSerializable`, `IVmfRoot` (supplies unique ids), `IVmfSerializableRoot` (writes a file). The library declares these interfaces. You implement the last three.

### What it does not do

- It does not read or parse VMF.
- It has no `Map`, `World`, `Solid`, `Side` or `Entity` models.
- It does not write files, assign ids or check geometry.

### Format rules

- Numbers use the invariant culture on every system.
- A `VmfString` or `VmfObject` created with a name only has a `null` `Value` and writes `""`.
- A name or value with `"` or a line break throws `ArgumentException` when you convert it to text. VMF has no escape for these. Remove or replace them in untrusted text.

### Limitations

- A backslash is written as is. Hammer reads it as the start of an escape sequence: `\n` is a line break, and it drops other pairs. Use `/` in paths.
- `double` values are not range-checked. `0.00001` is written as `1E-05`, and `NaN` as `NaN`. Round and validate coordinates first.
- A `VmfClass` name is written without quotes. Do not use spaces or braces in it.

## Usage

There is no NuGet package. Add the repository as a git submodule and reference the project:

```bash
git submodule add https://github.com/h45h74x/vmfSharp libs/vmfSharp
dotnet add <your-project> reference libs/vmfSharp/VmfSharp/VmfSharp.csproj
```

This `Program.cs` writes one entity:

```csharp
using System;
using System.IO;
using VmfSharp.Models;
using VmfSharp.Models.Property;
using VmfSharp.Models.Structs;

var entity = new VmfClass("entity");
entity.Value.Add(new VmfInt("id", 1));
entity.Value.Add(new VmfString("classname", "env_sprite"));
entity.Value.Add(new VmfRgb("rendercolor", new Rgb(255, 240, 200)));
entity.Value.Add(new VmfString("origin", new Vertex(0, 64.5, 128).ToString()));
entity.Value.Add(new VmfClass("editor", new[] { new VmfBool("visgroupshown", true) }));

Console.WriteLine(entity);
File.WriteAllText("map.vmf", entity.ToString());
```

It prints this text and writes the same text to `map.vmf`:

```text
entity
{
	"id" "1"
	"classname" "env_sprite"
	"rendercolor" "255 240 200"
	"origin" "0 64.5 128"
	editor
	{
		"visgroupshown" "1"
	}
}
```

This is a fragment, not a complete map. A complete map also needs blocks such as `versioninfo` and `world`.

## Development

Requirements: the .NET 10 SDK. The test project targets `net10.0`.

```bash
git clone https://github.com/h45h74x/vmfSharp
cd vmfSharp
dotnet build VmfSharp.sln
dotnet test VmfSharp.sln
```

The tests cover number formatting, empty values and rejected characters only. There is no CI.

### Layout

| Path in `VmfSharp/` | Content |
|---|---|
| `Interfaces/` | `IVmf`, `IVmfSerializable`, `IVmfRoot`, `IVmfSerializableRoot` |
| `Models/VmfClass.cs` | Nested blocks |
| `Models/Property/` | `Vmf<T>` and the property types |
| `Models/Structs/` | `Vertex`, `Rgb` |
| `ValveDirection3D.cs` | Direction enum; the library does not use it |

`VmfSharp.Test/` next to it holds the xunit tests.

### Add a property type

Derive from `Vmf<T>` in `Models/Property/`. Provide both constructors. Override `GetValueString()` if `T.ToString()` is not the VMF form. The base class already formats `IFormattable` values, such as numbers, with the invariant culture. A `T` of your own that contains numbers must do this in its `ToString()`.

```csharp
namespace VmfSharp.Models.Property
{
  public class VmfDouble : Vmf<double>
  {
    public VmfDouble(string name) : base(name)
    {
    }

    public VmfDouble(string name, double value) : base(name, value)
    {
    }
  }
}
```

### Conventions

- Keep the target `netstandard2.1` and add no dependencies.
- Keep nullable reference types enabled.
- Name property types `Vmf<Type>`.
- Keep game-specific code out of the library.

## License

[MIT](LICENSE)

## Related projects

- [mc-source](https://github.com/h45h74x/mc-source) converts Minecraft builds to Source maps. Its [McSource.Models.Vmf](https://github.com/h45h74x/mc-source/tree/master/McSource.Models.Vmf) folder is a real-world example of a map model on top of this library.
