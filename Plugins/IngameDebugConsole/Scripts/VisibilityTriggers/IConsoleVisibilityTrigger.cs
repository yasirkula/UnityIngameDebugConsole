namespace IngameDebugConsole
{
    public interface IConsoleVisibilityTrigger
    {
        void Initialize(DebugLogManager manager) { }
        void OnEnable(DebugLogManager manager) { }
        void OnDisable(DebugLogManager manager) { }
        void OnUpdate(DebugLogManager manager) { }
    }
}
