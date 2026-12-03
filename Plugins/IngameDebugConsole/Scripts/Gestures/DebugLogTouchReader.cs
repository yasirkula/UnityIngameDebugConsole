using System.Collections.Generic;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
#endif

namespace IngameDebugConsole
{
	public static class DebugLogTouchReader
	{
		// Clears the list and fills it with the fingers that are currently down
		public static void Read( List<DebugLogTouch> touches )
		{
			touches.Clear();

#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
			Touchscreen touchscreen = Touchscreen.current;
			if( touchscreen == null )
				return;

			var screenTouches = touchscreen.touches;
			for( int i = 0; i < screenTouches.Count; i++ )
			{
				TouchControl touch = screenTouches[i];
				if( touch.press.isPressed )
					touches.Add( new DebugLogTouch( touch.touchId.ReadValue(), touch.position.ReadValue() ) );
			}
#else
			for( int i = 0, count = Input.touchCount; i < count; i++ )
			{
				Touch touch = Input.GetTouch( i );
				if( touch.phase != TouchPhase.Ended && touch.phase != TouchPhase.Canceled )
					touches.Add( new DebugLogTouch( touch.fingerId, touch.position ) );
			}
#endif
		}
	}
}
