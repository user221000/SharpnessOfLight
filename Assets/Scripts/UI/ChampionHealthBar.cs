using UnityEngine;
using UnityEngine.UI;

namespace SharpnessOfLight.Client.UI
{
    public class ChampionHealthBar : MonoBehaviour
    {
        [SerializeField] private Image fillImage;
        [SerializeField] private Text nameText;
        [SerializeField] private Transform worldTarget;
        [SerializeField] private UnityEngine.Camera worldCamera;
        [SerializeField] private Vector3 worldOffset = new(0f, 2.2f, 0f);

        private void LateUpdate()
        {
            if (worldTarget == null || worldCamera == null)
            {
                return;
            }

            transform.position = worldCamera.WorldToScreenPoint(worldTarget.position + worldOffset);
        }

        public void Configure(Transform target, UnityEngine.Camera camera)
        {
            worldTarget = target;
            worldCamera = camera;
        }

        public void SetDisplayName(string displayName)
        {
            if (nameText != null)
            {
                nameText.text = displayName;
            }
        }

        public void SetHealth(float currentHealth, float maxHealth)
        {
            if (fillImage == null)
            {
                return;
            }

            float ratio = maxHealth <= 0f
                ? 0f
                : Mathf.Clamp01(currentHealth / maxHealth);

            fillImage.fillAmount = ratio;
        }
    }
}
