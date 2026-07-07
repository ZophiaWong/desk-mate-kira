namespace DeskMate
{
    public sealed class RandomPromptScheduler
    {
        private readonly PromptPolicy policy;

        public RandomPromptScheduler(PromptPolicy policy)
        {
            this.policy = policy ?? PromptPolicy.Disabled();
        }

        public bool ShouldPrompt(float elapsedSeconds)
        {
            return policy.Enabled && elapsedSeconds >= policy.MinimumIntervalSeconds;
        }
    }
}
