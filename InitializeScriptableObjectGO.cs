using UnityEngine;

namespace TBOB
{
    public class InitializeScriptableObjectGO : MonoBehaviour
    {
        public SO_GameObject soGameObject;
        public GameObject assingThisGO;

        private void Awake()
        {
            soGameObject.gameObject = assingThisGO;
        }
    }
}