using System.Collections.Generic;
using UnityEngine;

namespace IngameDebugConsole
{
	// A finger that is currently down on the screen
	public struct DebugLogTouch
	{
		public int id;
		public Vector2 position;

		public DebugLogTouch( int id, Vector2 position )
		{
			this.id = id;
			this.position = position;
		}
	}

	public interface IDebugLogGestureRecognizer
	{
		// Receives the fingers that are currently down, returns true when the gesture is performed
		bool Update( List<DebugLogTouch> touches, float time );
	}
}
