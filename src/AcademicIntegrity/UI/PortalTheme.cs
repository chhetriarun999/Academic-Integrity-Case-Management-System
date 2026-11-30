using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace AcademicIntegrity
{
    // Reads a deliberately small subset of CSS: custom properties in :root.
    // Native WinForms controls, not image assets or a browser, draw the interface.
    internal static class PortalTheme
    {
        private static readonly Dictionary<string,string> Tokens = Load();
        private static Dictionary<string,string> Load()
        {
            var values = new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);
            using (var stream = typeof(PortalTheme).Assembly.GetManifestResourceStream("AcademicIntegrity.UI.theme.css"))
            {
                if (stream == null) throw new InvalidOperationException("Embedded portal theme is missing.");
                using (var reader = new StreamReader(stream))
                {
                    string text = Regex.Replace(reader.ReadToEnd(), @"/\*[\s\S]*?\*/", "");
                    var root = Regex.Match(text, @":root\s*\{([^}]*)\}");
                    foreach (Match item in Regex.Matches(root.Groups[1].Value, @"--([a-z-]+)\s*:\s*([^;]+);"))
                        values[item.Groups[1].Value] = item.Groups[2].Value.Trim();
                }
            }
            return values;
        }
        internal static Color ColorValue(string name)
        {
            return ColorTranslator.FromHtml(Tokens[name]);
        }
        internal static Font FontValue(float size = 0, bool bold = false)
        {
            if (size == 0) size = float.Parse(Tokens["font-size"].Replace("pt", ""), CultureInfo.InvariantCulture);
            return new Font(Tokens["font-family"], size, bold ? FontStyle.Bold : FontStyle.Regular, GraphicsUnit.Point);
        }
        internal static TextBox TextInput(bool multiline, bool readOnly)
        {
            var box = new TextBox { Font = FontValue(12), ForeColor = ColorValue("text"),
                BackColor = ColorValue(readOnly ? "readonly" : "surface"), ReadOnly = readOnly,
                Multiline = multiline, AcceptsReturn = multiline, BorderStyle = BorderStyle.FixedSingle,
                ScrollBars = multiline ? ScrollBars.Vertical : ScrollBars.None };
            if (multiline) { box.Height = 132; box.MinimumSize = new Size(0,132); }
            return box;
        }
    }
}
