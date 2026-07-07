using UnityEngine;

namespace DeskMate
{
    public sealed class CharacterInteractionController : MonoBehaviour
    {
        private DesktopCompanionApp app;
        private bool dragging;

        public void Initialize(DesktopCompanionApp desktopCompanionApp)
        {
            app = desktopCompanionApp;
        }

        private void OnMouseEnter()
        {
            app?.HandleActivity(ActivityEventType.MouseHover);
        }

        private void OnMouseDown()
        {
            dragging = false;
            app?.HandleActivity(ActivityEventType.MouseClick);
        }

        private void OnMouseDrag()
        {
            if (dragging)
            {
                return;
            }

            dragging = true;
            app?.HandleActivity(ActivityEventType.DragStart);
        }

        private void OnMouseUp()
        {
            if (dragging)
            {
                app?.HandleActivity(ActivityEventType.DragEnd);
            }

            dragging = false;
        }
    }
}
