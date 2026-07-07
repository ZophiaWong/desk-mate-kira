using UnityEngine;
using UnityEngine.UI;

namespace DeskMate
{
    public sealed class CountdownView : MonoBehaviour
    {
        [SerializeField] private Text label;

        private void Awake()
        {
            if (label == null)
            {
                label = GetComponent<Text>();
            }
        }

        public void SetRemaining(float remainingSeconds)
        {
            if (label == null)
            {
                return;
            }

            int totalSeconds = Mathf.CeilToInt(Mathf.Max(0f, remainingSeconds));
            int minutes = totalSeconds / 60;
            int seconds = totalSeconds % 60;
            label.text = $"{minutes:00}:{seconds:00}";
        }

        public void SetVisible(bool visible)
        {
            gameObject.SetActive(visible);
        }
    }
}
