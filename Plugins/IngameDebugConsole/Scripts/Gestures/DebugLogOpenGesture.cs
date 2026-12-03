using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using Screen = UnityEngine.Device.Screen; // To support Device Simulator on Unity 2021.1+
#endif

namespace IngameDebugConsole
{
	public enum DebugLogOpenGestureType
	{
		None = 0,
		MultiFingerHold = 1
	}

	// Settings of the touch gesture that opens the console window
	[System.Serializable]
	public class DebugLogOpenGesture
	{
		private const float MILLIMETRES_PER_INCH = 25.4f;
		private const float FALLBACK_DPI = 160f;

		[SerializeField]
		private DebugLogOpenGestureType type = DebugLogOpenGestureType.None;

		[SerializeField]
		[Min( 1 )]
		[Tooltip( "Number of fingers that should be held on the screen" )]
		private int fingerCount = 3;

		[SerializeField]
		[Min( 0f )]
		[Tooltip( "How long (in seconds) the fingers should be held, unaffected by time scale" )]
		private float holdDuration = 0.6f;

		[SerializeField]
		[Min( 0f )]
		[Tooltip( "How far (in millimetres) each finger is allowed to move during the hold" )]
		private float movementTolerance = 2.5f;

		private IDebugLogGestureRecognizer recognizer;
		private readonly List<DebugLogTouch> touches = new List<DebugLogTouch>( 8 );

		public void Initialize()
		{
			switch( type )
			{
				case DebugLogOpenGestureType.MultiFingerHold:
					float dpi = Screen.dpi > 0f ? Screen.dpi : FALLBACK_DPI;
					recognizer = new DebugLogMultiFingerHoldRecognizer( fingerCount, holdDuration, movementTolerance / MILLIMETRES_PER_INCH * dpi );
					break;
				default:
					recognizer = null;
					break;
			}
		}

		// Should be called every frame
		public bool IsPerformed()
		{
			if( recognizer == null )
				return false;

			DebugLogTouchReader.Read( touches );
			return recognizer.Update( touches, Time.realtimeSinceStartup );
		}
	}
}
