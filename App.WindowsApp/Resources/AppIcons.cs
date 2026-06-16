using System.Drawing;
using System.IO;
using System.Reflection;

namespace App.WindowsApp.Resources
{
    /// <summary>
    /// Provides icons loaded from the embedded Resources/Icons folder.
    /// Usage: AppIcons.Get("add")  — returns an Image or null if not found.
    /// </summary>
    public static class AppIcons
    {
        private static readonly Assembly _asm = Assembly.GetExecutingAssembly();
        private static readonly string _ns  = "App.WindowsApp.Resources.Icons";

        public static Image? Get(string name)
        {
            string resourceName = $"{_ns}.{name}.png";
            using Stream? stream = _asm.GetManifestResourceStream(resourceName);
            if (stream == null) return null;
            return Image.FromStream(stream);
        }

        public static Icon? GetIcon(string name)
        {
            string resourceName = $"{_ns}.{name}.ico";
            using Stream? stream = _asm.GetManifestResourceStream(resourceName);
            if (stream == null) return null;
            return new Icon(stream);
        }
    }
}
