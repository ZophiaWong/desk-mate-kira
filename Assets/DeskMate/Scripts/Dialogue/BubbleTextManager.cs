using System.IO;
using UnityEngine;

namespace DeskMate
{
    public sealed class BubbleTextManager : MonoBehaviour
    {
        private const string SourceDefaultRelativePath = "DeskMate/Dialogue/default_dialogue.json";

        [SerializeField] private float displaySeconds = 3f;

        private BubbleTextView view;
        private float hideAtTime;

        public DialogueCatalog Catalog { get; private set; } = DialogueCatalog.CreateDefault();
        public string CurrentText { get; private set; } = string.Empty;

        public void Initialize(BubbleTextView bubbleTextView)
        {
            view = bubbleTextView;
            LoadDefaultCatalog();
            ApplyVisibleState();
        }

        public void SetCatalog(DialogueCatalog catalog)
        {
            Catalog = catalog ?? DialogueCatalog.CreateDefault();
        }

        public void ShowLine(string id)
        {
            string line = Catalog.GetLine(id);
            if (string.IsNullOrEmpty(line))
            {
                return;
            }

            CurrentText = line;
            hideAtTime = Time.time + displaySeconds;
            ApplyVisibleState();
        }

        public void Hide()
        {
            CurrentText = string.Empty;
            ApplyVisibleState();
        }

        private void Update()
        {
            if (!string.IsNullOrEmpty(CurrentText) && Time.time >= hideAtTime)
            {
                Hide();
            }
        }

        private void LoadDefaultCatalog()
        {
            string sourcePath = Path.Combine(Application.dataPath, SourceDefaultRelativePath);
            Catalog = File.Exists(sourcePath)
                ? DialogueCatalog.FromJson(File.ReadAllText(sourcePath))
                : DialogueCatalog.CreateDefault();
        }

        private void ApplyVisibleState()
        {
            if (view != null)
            {
                view.SetText(CurrentText);
            }
        }
    }
}
