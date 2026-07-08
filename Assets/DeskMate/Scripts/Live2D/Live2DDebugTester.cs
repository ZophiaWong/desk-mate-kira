using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace DeskMate
{
    public sealed class Live2DDebugTester : MonoBehaviour
    {
        private readonly HashSet<string> warningKeys = new HashSet<string>();

        [SerializeField] private Live2DModelController modelController;

        private void Awake()
        {
            if (modelController == null)
            {
                modelController = GetComponent<Live2DModelController>();
            }
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null)
            {
                return;
            }

            if (keyboard.digit1Key.wasPressedThisFrame)
            {
                TriggerDebugSlot(1);
            }
            else if (keyboard.digit2Key.wasPressedThisFrame)
            {
                TriggerDebugSlot(2);
            }
            else if (keyboard.digit3Key.wasPressedThisFrame)
            {
                TriggerDebugSlot(3);
            }
            else if (keyboard.digit4Key.wasPressedThisFrame)
            {
                TriggerDebugSlot(4);
            }
            else if (keyboard.digit5Key.wasPressedThisFrame)
            {
                TriggerDebugSlot(5);
            }
            else if (keyboard.digit6Key.wasPressedThisFrame)
            {
                TriggerDebugSlot(6);
            }
        }

        public void Initialize(Live2DModelController controller)
        {
            modelController = controller != null ? controller : modelController;
            if (modelController == null)
            {
                modelController = GetComponent<Live2DModelController>();
            }
        }

        public void TriggerDebugSlot(int slot)
        {
            if (modelController == null)
            {
                WarnOnce("missing-model", "[Live2DDebugTester] Missing Live2DModelController. Ignoring debug input.");
                return;
            }

            switch (slot)
            {
                case 1:
                    modelController.PlayMotion("idle");
                    break;
                case 2:
                    modelController.PlayMotion("hover");
                    break;
                case 3:
                    modelController.PlayMotion("click");
                    break;
                case 4:
                    modelController.PlayExpression("neutral");
                    break;
                case 5:
                    modelController.PlayExpression("happy");
                    break;
                case 6:
                    modelController.PlayExpression("surprised");
                    break;
            }
        }

        private void WarnOnce(string key, string message)
        {
            if (warningKeys.Add(key))
            {
                Debug.LogWarning(message, this);
            }
        }
    }
}
