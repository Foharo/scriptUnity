using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace TBOB
{
    public static class LoadSettingsFile
    {
        public static SO_Settings settings;
        public static SO_Settings defaultSettings;

        public static void InitiateSettings()
        {
            SettingsFile data = SaveAndLoadSettings.LoadSettings();

            // File Exists
            if (data != null)
            {
                settings.widthValue = data.screenWidth;
                settings.heightValue = data.screenHeight;
                settings.displayTypeValue = data.displayType;
                settings.brightnessValue = data.brightness;
                settings.renderDistanceValue = data.renderDistance;
            }
            // If the file does not exist. Find the default settings and assing them
            else
            {
                // Default Video Settings
                settings.widthValue = Screen.width;
                settings.heightValue = Screen.height;
                settings.displayTypeValue = Screen.fullScreenMode.ToString();
                settings.brightnessValue = defaultSettings.brightnessValue;
                settings.renderDistanceValue = defaultSettings.renderDistanceValue;
                SaveAndLoadSettings.SaveSettings(settings);

            }
        }
    }
}