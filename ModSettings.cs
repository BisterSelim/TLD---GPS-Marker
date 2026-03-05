using ModSettings;
using UnityEngine;

namespace GPSMod
{
    public enum MarkerColor
    {
        Cyan, Green, Red, Yellow, White, Magenta
    }

    internal class GPSModSettings : JsonModSettings
    {
        [Name("Enable GPS Marker")]
        [Description("Master switch for the GPS icon on the map.")]
        public bool enableGps = true;

        [Name("Icon Scale")]
        [Description("Adjust the size of the player arrow (1.0 is vanilla).")]
        [Slider(0.5f, 3.0f)]
        public float iconScale = 1.2f;

        [Name("Marker Color")]
        [Description("Choose the color of your GPS indicator.")]
        public MarkerColor selectedColor = MarkerColor.Cyan;

        [Name("Auto-Center on Open")]
        [Description("Automatically centers the map on your position when you open it.")]
        public bool centerOnOpen = true;

        [Name("Hide Indoors")]
        [Description("If enabled, the GPS marker will be hidden while inside buildings.")]
        public bool hideIndoors = true;

        public Color GetColor()
        {
            switch (selectedColor)
            {
                case MarkerColor.Green: return Color.green;
                case MarkerColor.Red: return Color.red;
                case MarkerColor.Yellow: return Color.yellow;
                case MarkerColor.White: return Color.white;
                case MarkerColor.Magenta: return Color.magenta;
                default: return new Color(0f, 1f, 1f, 1f); // Cyan
            }
        }
    }

    internal static class Settings
    {
        public static GPSModSettings options;

        public static void OnLoad()
        {
            options = new GPSModSettings();
            options.AddToModSettings("GPS Marker Settings");
        }
    }
}