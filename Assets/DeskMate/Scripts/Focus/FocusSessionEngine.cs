using System;

namespace DeskMate
{
    public sealed class FocusSessionEngine
    {
        public FocusSessionState State { get; private set; } = FocusSessionState.Idle;
        public FocusPhase Phase { get; private set; } = FocusPhase.None;
        public float DurationSeconds { get; private set; }
        public float RemainingSeconds { get; private set; }

        public event Action<FocusSessionEngine> Started;
        public event Action<FocusSessionEngine> Ticked;
        public event Action<FocusSessionEngine> Completed;

        public void StartSession(float durationSeconds)
        {
            DurationSeconds = Math.Max(1f, durationSeconds);
            RemainingSeconds = DurationSeconds;
            State = FocusSessionState.Running;
            Phase = FocusPhase.FocusCountdown;
            Started?.Invoke(this);
            Ticked?.Invoke(this);
        }

        public void Tick(float deltaSeconds)
        {
            if (State != FocusSessionState.Running)
            {
                return;
            }

            RemainingSeconds = Math.Max(0f, RemainingSeconds - Math.Max(0f, deltaSeconds));
            Ticked?.Invoke(this);

            if (RemainingSeconds <= 0f)
            {
                State = FocusSessionState.Completed;
                Phase = FocusPhase.None;
                Completed?.Invoke(this);
            }
        }

        public void Reset()
        {
            State = FocusSessionState.Idle;
            Phase = FocusPhase.None;
            DurationSeconds = 0f;
            RemainingSeconds = 0f;
        }
    }
}
