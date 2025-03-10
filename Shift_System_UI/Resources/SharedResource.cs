using System.Xml.Linq;

namespace Shift_System_UI.Resources
{
  public static class SharedResource
  {
    private static readonly string ResourceFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Resources");

    public static string GetString(string key, string culture)
    {
      string resourceFile = Path.Combine(ResourceFolder, $"SharedResource.{culture}.resx");

      if (!File.Exists(resourceFile))
        return $"⚠ {key} Not Found!";

      XDocument doc = XDocument.Load(resourceFile);
      var element = doc.Descendants("data")
                       .FirstOrDefault(e => e.Attribute("name")?.Value == key);

      return element?.Element("value")?.Value ?? $"⚠ {key} Not Found!";
    }
  }
}
