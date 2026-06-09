using UnityEngine;
using UnityEngine.UI;

namespace SharpnessOfLight.Client.UI
{
    public class AbilityCooldownHud : MonoBehaviour
    {
        [SerializeField] private Image cooldownFill;
        [SerializeField] private Text cooldownText;

        public void SetCooldown(int currentCooldown, int maxCooldown)
        {
            float ratio = maxCooldown <= 0
                ? 0f
                : Mathf.Clamp01((float)currentCooldown / maxCooldown);

            if (cooldownFill != null)
            {
                cooldownFill.fillAmount = ratio;
            }

            if (cooldownText != null)
            {
                cooldownText.text = currentCooldown > 0 ? currentCooldown.ToString() : "";
            }
        }
    }
}
