using System;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
using UnityEngine.InputSystem;
#endif

namespace IngameDebugConsole
{
    [Serializable]
    public class ToggleConsoleWithKey : IConsoleVisibilityTrigger
    {
        [SerializeField]
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
        private InputAction binding = new InputAction("Toggle Binding", type: InputActionType.Button, binding: "<Keyboard>/backquote", expectedControlType: "Button");
#else
        private KeyCode key = KeyCode.BackQuote;
#endif

#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
        public void Initialize(DebugLogManager manager)
        {
            binding.performed += (context) => ToggleVisibility(manager);
        }

        public void OnEnable(DebugLogManager manager)
        {
            binding.Enable();
        }

        public void OnDisable(DebugLogManager manager)
        {
            if (binding.enabled)
                binding.Disable();
        }
#endif

#if !ENABLE_INPUT_SYSTEM || ENABLE_LEGACY_INPUT_MANAGER
        public void OnUpdate(DebugLogManager manager)
        {
            if (Input.GetKeyDown(key))
                ToggleVisibility(manager);
        }
#endif

        private void ToggleVisibility(DebugLogManager manager)
        {
            if (manager.IsLogWindowVisible)
                manager.HideLogWindow();
            else
                manager.ShowLogWindow();
        }
    }
}
