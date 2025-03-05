using System.Globalization;
using System.Resources;

namespace Shift_System_UI.Resources
{
    public static class SharedResource
    {
        private static readonly ResourceManager ResourceManager =
            new ResourceManager("Shift_System_UI.Resources.SharedResource", typeof(SharedResource).Assembly);

        public static string GetString(string key, string culture)
        {
            return ResourceManager.GetString(key, new CultureInfo(culture)) ?? $"⚠ {key} Not Found!";
        }
    }
}
