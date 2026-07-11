using System;
using UnityEngine;

namespace DeskMate
{
    [Serializable]
    public sealed class DialogueCatalog
    {
        public DialogueLine[] lines = Array.Empty<DialogueLine>();

        public static DialogueCatalog CreateDefault()
        {
            return new DialogueCatalog
            {
                lines = new[]
                {
                    new DialogueLine("focus_started", "开始吧，我坐好了。"),
                    new DialogueLine("focus_completed", "完成。休息一下。"),
                    new DialogueLine("mouse_hover", "嗯？"),
                    new DialogueLine("mouse_click", "别戳太多次。"),
                    new DialogueLine("drag_start", "我换个位置。"),
                    new DialogueLine("drag_end", "好了。"),
                    new DialogueLine("typing_started", "我在。")
                }
            };
        }

        public static DialogueCatalog FromJson(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
            {
                return CreateDefault();
            }

            try
            {
                DialogueCatalog catalog = JsonUtility.FromJson<DialogueCatalog>(json);
                return catalog == null || catalog.lines == null ? CreateDefault() : catalog;
            }
            catch (ArgumentException)
            {
                return CreateDefault();
            }
        }

        public string GetLine(string id)
        {
            if (string.IsNullOrEmpty(id) || lines == null)
            {
                return string.Empty;
            }

            for (int i = 0; i < lines.Length; i++)
            {
                DialogueLine line = lines[i];
                if (line != null && line.id == id)
                {
                    return line.text ?? string.Empty;
                }
            }

            return string.Empty;
        }
    }

    [Serializable]
    public sealed class DialogueLine
    {
        public string id;
        public string text;

        public DialogueLine()
        {
        }

        public DialogueLine(string id, string text)
        {
            this.id = id;
            this.text = text;
        }
    }
}
