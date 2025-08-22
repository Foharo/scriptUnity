using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace TBOB
{
    [Serializable]
    public class SettingsFile
    {
        public int screenWidth;
        public int screenHeight;
        public string displayType;
        public float brightness;
        public float renderDistance;

        public SettingsFile(SO_Settings set)
        {
            screenWidth = set.widthValue;
            screenHeight = set.heightValue;
            displayType = set.displayTypeValue;
            brightness = set.brightnessValue;
            renderDistance = set.renderDistanceValue;
        }
    }
}
