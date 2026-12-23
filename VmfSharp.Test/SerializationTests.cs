using System.Globalization;
using VmfSharp.Models;
using VmfSharp.Models.Property;
using VmfSharp.Models.Structs;

namespace VmfSharp.Test;

public class SerializationTests
{
  // de-DE writes 0,5; sv-SE writes the minus sign as U+2212
  [Theory]
  [InlineData("de-DE")]
  [InlineData("sv-SE")]
  public void WritesNumbersIndependentOfCulture(string culture)
  {
    var previous = CultureInfo.CurrentCulture;
    CultureInfo.CurrentCulture = new CultureInfo(culture);
    try
    {
      Assert.Equal("\"d\" \"-0.5\"", new VmfDecimal("d", -0.5m).ToString());
      Assert.Equal("\"i\" \"-5\"", new VmfInt("i", -5).ToString());
      Assert.Equal("\"o\" \"-0.25\"", new VmfObject("o", -0.25).ToString());
      Assert.Equal("-0.5 -1.25 2", new Vertex(-0.5, -1.25, 2).ToString());
      Assert.Equal("\"v\" \"(-0.5 -1.25 2)\"", new VmfVertex("v", new Vertex(-0.5, -1.25, 2)).ToString());
    }
    finally
    {
      CultureInfo.CurrentCulture = previous;
    }
  }

  [Theory]
  [InlineData("say \"hi\"")]
  [InlineData("line1\nline2")]
  [InlineData("line1\rline2")]
  public void RejectsQuotesAndLineBreaks(string text)
  {
    Assert.Throws<ArgumentException>(() => new VmfString("name", text).ToString());
    Assert.Throws<ArgumentException>(() => new VmfString(text, "value").ToString());
    Assert.Throws<ArgumentException>(() => new VmfClass(text).ToString());
    Assert.Throws<ArgumentException>(() => new VmfClass("solid", new[] {new VmfString("k", text)}).ToString());
  }

  [Fact]
  public void WritesNullAsEmptyText()
  {
    Assert.Equal("\"\" \"v\"", new VmfString(null!, "v").ToString());
    Assert.Equal("\"k\" \"\"", new NullValue("k").ToString());
    Assert.StartsWith(Environment.NewLine + "{", new VmfClass(null!).ToString());
  }

  [Fact]
  public void NameOnlyPropertiesHaveNoValue()
  {
    Assert.Null(new VmfString("k").Value);
    Assert.Equal("\"k\" \"\"", new VmfString("k").ToString());
    Assert.Equal("\"k\" \"\"", new VmfObject("k").ToString());
    Assert.Empty(new VmfClass("solid").Value);
    Assert.NotNull(typeof(VmfClass).GetProperty("Value"));
  }

  private class NullValue : Vmf<int>
  {
    public NullValue(string name) : base(name)
    {
    }

    public override string GetValueString() => null!;
  }
}
