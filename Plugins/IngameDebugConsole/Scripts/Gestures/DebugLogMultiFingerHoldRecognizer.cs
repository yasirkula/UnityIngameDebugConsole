using System.Collections.Generic;
using UnityEngine;

namespace IngameDebugConsole
{
	// Recognizes a number of fingers held still on the screen for a while
	public class DebugLogMultiFingerHoldRecognizer : IDebugLogGestureRecognizer
	{
		private enum State
		{
			Idle,
			Holding,
			WaitingForRelease
		}

		private readonly int fingerCount;
		private readonly float holdDuration;
		private readonly float movementTolerancePixels;

		private readonly List<DebugLogTouch> startTouches;
		private float startTime;
		private State state = State.Idle;

		public DebugLogMultiFingerHoldRecognizer( int fingerCount, float holdDuration, float movementTolerancePixels )
		{
			this.fingerCount = fingerCount;
			this.holdDuration = holdDuration;
			this.movementTolerancePixels = movementTolerancePixels;

			startTouches = new List<DebugLogTouch>( fingerCount );
		}

		public bool Update( List<DebugLogTouch> touches, float time )
		{
			if( touches.Count == 0 )
			{
				state = State.Idle;
				return false;
			}

			if( state == State.Idle )
			{
				if( touches.Count < fingerCount )
					return false;

				if( touches.Count > fingerCount )
				{
					state = State.WaitingForRelease;
					return false;
				}

				startTouches.Clear();
				startTouches.AddRange( touches );
				startTime = time;
				state = State.Holding;
			}
			else if( state == State.WaitingForRelease )
				return false;
			else if( !AreStillHeld( touches ) )
			{
				state = State.WaitingForRelease;
				return false;
			}

			if( time - startTime < holdDuration )
				return false;

			state = State.WaitingForRelease;
			return true;
		}

		private bool AreStillHeld( List<DebugLogTouch> touches )
		{
			if( touches.Count != startTouches.Count )
				return false;

			for( int i = 0; i < touches.Count; i++ )
			{
				int startIndex = IndexOfStartTouch( touches[i].id );
				if( startIndex < 0 || Vector2.Distance( touches[i].position, startTouches[startIndex].position ) > movementTolerancePixels )
					return false;
			}

			return true;
		}

		private int IndexOfStartTouch( int id )
		{
			for( int i = 0; i < startTouches.Count; i++ )
			{
				if( startTouches[i].id == id )
					return i;
			}

			return -1;
		}
	}
}
