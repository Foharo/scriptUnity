using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Cinemachine;

namespace TBOB
{
    public class Settings : MonoBehaviour
    {
        public Volume volume;

        [Header("GameObjects")]
        public GameObject resPopUp;

        [Header("Scriptable Objects")]
        public SO_Settings settings;
        public SO_Settings defaultSettings;
        public SO_GameObject cameraGameObject;

        [Header("Buttons")]
        public Button btnSave;
        public Button btnAccept;
        public Button btnRevert;

        [Header("Text")]
        public TMP_Text txtCountDown;

        [Header("Dropdowns")]
        public TMP_Dropdown resolutionDimension;
        public TMP_Dropdown display;
        public TMP_Dropdown quality;
        //public TMP_Dropdown shadow;
        //public TMP_Dropdown antiAliasing;
        //public TMP_Dropdown dificulty;

        [Header("Sliders")]
        public SliderSettings brightnessSlider;
        public SliderSettings renderDistanceSlider;

        [Header("Camera")]
        public CinemachineFreeLook cam;

        //private variables
        private Resolution[] storeResolutions;
        private FullScreenMode screenMode;
        private int prevScreenModeIndex;
        private int prevResolutionIndex;
        private int maximumPupUpTimer = 15;

        private int countRes;

        #region Resolution and Display
        void AddResolution(Resolution[] res)
        {
            countRes = 0;
            //Display resolution at the current screen refresh rate
            for (int i = 0; i < res.Length; i++)
            {
                if (res[i].refreshRate == Screen.currentResolution.refreshRate && res[i].width > 640 && res[i].height > 400)
                {
                    storeResolutions[countRes] = res[i];
                    countRes++;
                }
            }

            for (int i = 0; i < countRes; i++)
            {
                resolutionDimension.options.Add(new TMP_Dropdown.OptionData(ResolutionToString(storeResolutions[i])));
            }
        }

        void ScreenOptions(string mode)
        {
            if (mode == "Exclusive Fullscreen")
            {
                display.value = 0;
                screenMode = FullScreenMode.ExclusiveFullScreen;
            }
            else if (mode == "Janela")
            {
                display.value = 1;
                screenMode = FullScreenMode.Windowed;
            }
            else
            {
                display.value = 2;
                screenMode = FullScreenMode.FullScreenWindow;
            }

            settings.displayTypeValue = mode;
            display.RefreshShownValue();
        }

        string ResolutionToString(Resolution screenRes)
        {
            return screenRes.width + " x " + screenRes.height;
        }
        #endregion

        void PopUpHandler (int index, TMP_Dropdown dropdown)
        {
            if (!resPopUp.activeSelf)
            {
                resPopUp.SetActive(true);
                btnAccept.onClick.RemoveAllListeners();
                btnRevert.onClick.RemoveAllListeners();
                if (dropdown == resolutionDimension)
                {
                    SetScreen(index);
                    btnAccept.onClick.AddListener(delegate { Apply(dropdown, index); });
                    btnRevert.onClick.AddListener(delegate { Revert(dropdown, prevResolutionIndex); });
                }
                else
                {
                    SetDisplay(index);
                    btnAccept.onClick.AddListener(delegate { Apply(dropdown, index); });
                    btnRevert.onClick.AddListener(delegate { Revert(dropdown, prevScreenModeIndex); });
                }

                StartCoroutine("Timer", dropdown);
            }
        }

        void Apply(TMP_Dropdown drop, int newIndex)
        {
            if (drop == resolutionDimension)
            {
                prevResolutionIndex = newIndex;
            }
            else
            {
                prevScreenModeIndex = newIndex;
            }

            ClosePopUp();
        }

        void Revert(TMP_Dropdown drop, int index)
        {
            if (drop == resolutionDimension)
            {
                SetScreen(index);
            }
            else
            {
                SetDisplay(index);
            }

            ClosePopUp();
        }

        public void SetQuality(int qualityIndex)
        {
            QualitySettings.SetQualityLevel(qualityIndex);
        }s

        void SetScreen(int index)
        {
            Screen.SetResolution(storeResolutions[index].width, storeResolutions[index].height, screenMode);
            settings.widthValue = storeResolutions[index].width;
            settings.heightValue = storeResolutions[index].height;
            resolutionDimension.value = index;
            resolutionDimension.RefreshShownValue();
            SaveAndLoadSettings.SaveSettings(settings);
        }

        void SetDisplay(int index)
        {
            ScreenOptions(display.options[index].text);
            Screen.fullScreenMode = screenMode;
            StartCoroutine("SetDisplayAtEnd");
            SaveAndLoadSettings.SaveSettings(settings);
        }

        void ClosePopUp()
        {
            resPopUp.SetActive(false);
            StopCoroutine("Timer");
        }
        IEnumerator SetDisplayAtEnd()
        {
            yield return new WaitForFixedUpdate();
            Screen.SetResolution(settings.widthValue, settings.heightValue, screenMode);
        }

        IEnumerator Timer(TMP_Dropdown dropdown)
        {
            int currentTimer = maximumPupUpTimer;
            while (currentTimer >= 0)
            {
                txtCountDown.text = currentTimer.ToString();
                yield return new WaitForSeconds(1);
                currentTimer--;

                if (currentTimer < 0)
                {
                    if (dropdown == resolutionDimension)
                    {
                        Revert(dropdown, prevResolutionIndex);
                    }
                    else
                    {
                        Revert(dropdown, prevScreenModeIndex);
                    }
                }
            }
        }
        void LoadSettings()
        {
            LoadSettingsFile.settings = settings;
            LoadSettingsFile.defaultSettings = defaultSettings;
            LoadSettingsFile.InitiateSettings();
            for (int i = 0; i < storeResolutions.Length; i++)
            {
                if (storeResolutions[i].width == settings.widthValue && storeResolutions[i].height == settings.heightValue)
                    resolutionDimension.value = i;
            }
            resolutionDimension.RefreshShownValue();
            ScreenOptions(settings.displayTypeValue);
            Screen.SetResolution(settings.widthValue, settings.heightValue, screenMode);

            brightnessSlider.slider.value = settings.brightnessValue;
            Brightness(settings.brightnessValue);

            renderDistanceSlider.slider.value = settings.renderDistanceValue;
            RenderDistance(settings.renderDistanceValue);
        }

        void Brightness (float currentValue)
        {
            float finalValue = SliderConversion(brightnessSlider, currentValue);

            if (volume.profile.TryGet(out ColorAdjustments colorAdjustments))
            {
                colorAdjustments.postExposure.Override(finalValue);
            }

            settings.brightnessValue = currentValue;
        }

        void RenderDistance(float currentValue)
        {
            float finalValue = SliderConversion(renderDistanceSlider, currentValue);
            cam.m_Lens.FarClipPlane = finalValue;
            settings.renderDistanceValue = currentValue;
        }

        float SliderConversion(SliderSettings set, float currentValue)
        {
            float conversion = ConvertValue(set.slider.minValue, set.slider.maxValue, set.minSettingsValue,
                set.maxSettingsValue, currentValue);
            set.txtSlider.text = Mathf.RoundToInt(currentValue).ToString();
            return conversion;
        }

        #region Start Operations

        void InitializeBeforeLoad()
        {
            Resolution[] resolutions = Screen.resolutions;
            Array.Reverse(resolutions);
            storeResolutions = new Resolution[resolutions.Length];
            AddResolution(resolutions);
        }

        void InitializaAfterLoad()
        {
            resPopUp.SetActive(false);
            prevResolutionIndex = resolutionDimension.value;
            prevScreenModeIndex = display.value;
        }

        void ButtonEvents()
        {
            //Relosutions and Display Settings
            display.onValueChanged.AddListener(delegate { PopUpHandler(display.value, display); });
            resolutionDimension.onValueChanged.AddListener(delegate { PopUpHandler(resolutionDimension.value, resolutionDimension); });
            brightnessSlider.slider.onValueChanged.AddListener(delegate { Brightness(brightnessSlider.slider.value); });
            renderDistanceSlider.slider.onValueChanged.AddListener(delegate { RenderDistance(renderDistanceSlider.slider.value); });
            btnSave.onClick.AddListener(delegate { SaveAndLoadSettings.SaveSettings(settings); });
        }
        #endregion

        void Start()
        {
            InitializeBeforeLoad();
            LoadSettings();
            InitializaAfterLoad();
            ButtonEvents();
        }

        #region Helper Functions
        float ConvertValue(float virtualMin, float virtualMax, float actualMin, float actualMax, float currentValue)
        {
            float ratio = (actualMax - actualMin) / (virtualMax - virtualMin);
            float returnValue = ((currentValue * ratio) - (virtualMin * ratio)) + actualMin;
            return returnValue;
        }
        #endregion
    }
}