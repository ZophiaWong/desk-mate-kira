using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace DeskMate
{
    public sealed class KeyboardActivitySampler
    {
        private const float TypingWindowSeconds = 2f;
        private const int MaxSamples = 64;

        private readonly Queue<float> keyDownTimes = new Queue<float>(MaxSamples);

        public void PollUnityKeyboard(float timestamp)
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && keyboard.anyKey.wasPressedThisFrame)
            {
                RecordKeyDown(timestamp);
            }
        }

        public void RecordKeyDown(float timestamp)
        {
            keyDownTimes.Enqueue(timestamp);
            while (keyDownTimes.Count > MaxSamples)
            {
                keyDownTimes.Dequeue();
            }
        }

        public DesktopInputStats ApplyTo(DesktopInputStats stats, float timestamp)
        {
            TrimOldSamples(timestamp);
            stats.IsTyping = keyDownTimes.Count > 0;
            stats.TypingSpeed = keyDownTimes.Count / TypingWindowSeconds;
            return stats;
        }

        private void TrimOldSamples(float timestamp)
        {
            while (keyDownTimes.Count > 0 && timestamp - keyDownTimes.Peek() > TypingWindowSeconds)
            {
                keyDownTimes.Dequeue();
            }
        }
    }
}
