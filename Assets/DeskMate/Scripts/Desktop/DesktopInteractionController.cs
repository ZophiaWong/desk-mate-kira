using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace DeskMate
{
    public sealed class DesktopInteractionController : MonoBehaviour
    {
        [SerializeField] private CharacterHitArea hitArea;
        [SerializeField] private Transform characterRoot;
        [SerializeField] private Camera interactionCamera;
        [SerializeField] private BubbleTextManager bubbleTextManager;
        [SerializeField] private SettingsManager settingsManager;
        [SerializeField] private float dragThresholdPixels = 8f;
        [SerializeField] private float clickReactionSeconds = 0.5f;
        [SerializeField] private float hoverSuppressAfterDragSeconds = 0.1f;

        private BehaviorEngine behaviorEngine;
        private bool hovered;
        private bool pressedInside;
        private bool dragging;
        private bool clickReactionPending;
        private float clickReactionEndTime;
        private float suppressHoverUntil;
        private Vector2 pressScreenPosition;
        private Vector3 dragOffset;

        public event Action<ActivityEventType> ActivityEmitted;

        public bool IsPointerInside { get; private set; }
        public bool IsDragging => dragging;

        public string InteractionState
        {
            get
            {
                if (dragging)
                {
                    return "Dragging";
                }

                if (pressedInside)
                {
                    return "Pressed";
                }

                if (hovered)
                {
                    return "Hovered";
                }

                return "Idle";
            }
        }

        public void Initialize(
            CharacterHitArea characterHitArea,
            Transform root,
            Camera camera,
            BehaviorEngine behavior,
            BubbleTextManager bubbleManager,
            SettingsManager settings)
        {
            hitArea = characterHitArea;
            characterRoot = root;
            interactionCamera = camera;
            behaviorEngine = behavior;
            bubbleTextManager = bubbleManager;
            settingsManager = settings;
        }

        private void Update()
        {
            Mouse mouse = Mouse.current;
            if (mouse == null)
            {
                return;
            }

            ProcessPointer(
                mouse.position.ReadValue(),
                mouse.leftButton.wasPressedThisFrame,
                mouse.leftButton.isPressed,
                mouse.leftButton.wasReleasedThisFrame,
                Time.unscaledTime);
        }

        public void ProcessPointer(
            Vector2 screenPosition,
            bool pressedThisFrame,
            bool held,
            bool releasedThisFrame,
            float timestamp)
        {
            if (!CanInteract())
            {
                ResetInteractionState();
                return;
            }

            HandleClickReactionTimeout(timestamp);

            bool inside = hitArea != null && hitArea.IsPointerInside(screenPosition);
            IsPointerInside = inside;

            if (!dragging && !pressedInside)
            {
                UpdateHoverState(inside, timestamp);
            }

            if (pressedThisFrame)
            {
                BeginPress(screenPosition, inside);
            }

            if (held && pressedInside)
            {
                UpdatePressOrDrag(screenPosition, timestamp);
            }

            if (releasedThisFrame)
            {
                EndPressOrDrag(screenPosition, timestamp);
            }
        }

        private bool CanInteract()
        {
            if (settingsManager == null || settingsManager.Current == null)
            {
                return true;
            }

            AppSettings settings = settingsManager.Current;
            return !settings.clickThroughEnabled || settings.automaticHitTestEnabled;
        }

        private void UpdateHoverState(bool inside, float timestamp)
        {
            if (inside && !hovered && timestamp >= suppressHoverUntil)
            {
                hovered = true;
                Emit(ActivityEventType.MouseHover, timestamp);
                ShowBubble("mouse_hover");
                return;
            }

            if (!inside && hovered)
            {
                hovered = false;
                Emit(ActivityEventType.MouseHoverEnd, timestamp);
            }
        }

        private void BeginPress(Vector2 screenPosition, bool inside)
        {
            clickReactionPending = false;
            if (!inside)
            {
                pressedInside = false;
                return;
            }

            pressedInside = true;
            pressScreenPosition = screenPosition;
            dragOffset = characterRoot != null && TryScreenToWorld(screenPosition, out Vector3 mouseWorld)
                ? characterRoot.position - mouseWorld
                : Vector3.zero;
        }

        private void UpdatePressOrDrag(Vector2 screenPosition, float timestamp)
        {
            if (!dragging && Vector2.Distance(pressScreenPosition, screenPosition) >= dragThresholdPixels)
            {
                dragging = true;
                hovered = false;
                Emit(ActivityEventType.DragStart, timestamp);
                ShowBubble("drag_start");
            }

            if (dragging)
            {
                MoveCharacter(screenPosition);
            }
        }

        private void EndPressOrDrag(Vector2 screenPosition, float timestamp)
        {
            if (!pressedInside && !dragging)
            {
                return;
            }

            if (dragging)
            {
                MoveCharacter(screenPosition);
                dragging = false;
                pressedInside = false;
                hovered = false;
                suppressHoverUntil = timestamp + hoverSuppressAfterDragSeconds;
                Emit(ActivityEventType.DragEnd, timestamp);
                ShowBubble("drag_end");
                return;
            }

            pressedInside = false;
            Emit(ActivityEventType.MouseClick, timestamp);
            ShowBubble("mouse_click");
            clickReactionPending = true;
            clickReactionEndTime = timestamp + clickReactionSeconds;
        }

        private void HandleClickReactionTimeout(float timestamp)
        {
            if (!clickReactionPending || timestamp < clickReactionEndTime)
            {
                return;
            }

            clickReactionPending = false;
            Emit(ActivityEventType.MouseClickEnd, timestamp);
        }

        private void MoveCharacter(Vector2 screenPosition)
        {
            if (characterRoot == null || !TryScreenToWorld(screenPosition, out Vector3 mouseWorld))
            {
                return;
            }

            Vector3 target = mouseWorld + dragOffset;
            characterRoot.position = new Vector3(target.x, target.y, characterRoot.position.z);
        }

        private bool TryScreenToWorld(Vector2 screenPosition, out Vector3 worldPosition)
        {
            Camera camera = interactionCamera != null ? interactionCamera : Camera.main;
            if (camera == null || characterRoot == null)
            {
                worldPosition = Vector3.zero;
                return false;
            }

            float depth = characterRoot.position.z - camera.transform.position.z;
            worldPosition = camera.ScreenToWorldPoint(new Vector3(screenPosition.x, screenPosition.y, depth));
            return true;
        }

        private void Emit(ActivityEventType eventType, float timestamp)
        {
            behaviorEngine?.Handle(new ActivityEvent(eventType, timestamp));
            ActivityEmitted?.Invoke(eventType);
        }

        private void ShowBubble(string lineId)
        {
            if (bubbleTextManager == null)
            {
                return;
            }

            if (settingsManager != null && !settingsManager.Current.showBubbleText)
            {
                return;
            }

            bubbleTextManager.ShowLine(lineId);
        }

        private void ResetInteractionState()
        {
            IsPointerInside = false;
            hovered = false;
            pressedInside = false;
            dragging = false;
            clickReactionPending = false;
        }
    }
}
