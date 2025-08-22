using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace TBOB
{
    [System.Serializable]
    public class SliderSettings
    {
        public Slider slider;
        public TMP_Text txtSlider;
        [Tooltip("The actual maximum value for your settings. The user will not see this!")]
        public float maxSettingsValue;
        [Tooltip("The actual minimum value for your settings. The user will not see this!")]
        public float minSettingsValue;
    }
}
