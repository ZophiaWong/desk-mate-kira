namespace DeskMate
{
    public sealed class PromptPolicy
    {
        public bool Enabled { get; set; }
        public float MinimumIntervalSeconds { get; set; } = 300f;

        public static PromptPolicy Disabled()
        {
            return new PromptPolicy
            {
                Enabled = false
            };
        }
    }
}
