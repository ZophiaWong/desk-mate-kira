using UnityEngine;
using UnityEngine.UI;

namespace DeskMate
{
    public sealed class BubbleTextView : MonoBehaviour
    {
        [SerializeField] private Text label;

        private void Awake()
        {
            if (label == null)
            {
                label = GetComponent<Text>();
            }
        }

        public void SetText(string text)
        {
            if (label == null)
            {
                return;
            }

            label.text = text ?? string.Empty;
            gameObject.SetActive(!string.IsNullOrEmpty(label.text));
        }
    }
}
