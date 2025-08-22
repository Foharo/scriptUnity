using UnityEngine;

namespace TBOB
{
    public class MenuController : MonoBehaviour
    {
        public SO_GameObject settingsMenu;
        private Comp_PlayerInputs inputs;

        private void Start()
        {
            inputs = GetComponent<Comp_PlayerInputs>();
            settingsMenu.gameObject.SetActive(false);
        }

        private void Update()
        {
            if (inputs.Escape.PressedUp())
            {
                if (settingsMenu.gameObject.activeSelf)
                {
                    if (settingsMenu.gameObject.GetComponentInParent<Settings>().resPopUp.activeSelf)
                        settingsMenu.gameObject.GetComponentInParent<Settings>().btnRevert.onClick.Invoke();
                    else
                        settingsMenu.gameObject.SetActive(false);
                }
                else
                    settingsMenu.gameObject.SetActive(true);
            }
        }
    }
}