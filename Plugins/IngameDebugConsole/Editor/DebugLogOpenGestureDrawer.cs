using UnityEditor;
using UnityEngine;

namespace IngameDebugConsole
{
	[CustomPropertyDrawer( typeof( DebugLogOpenGesture ) )]
	public class DebugLogOpenGestureDrawer : PropertyDrawer
	{
		private static readonly string[] multiFingerHoldProperties = { "fingerCount", "holdDuration", "movementTolerance" };

		public override void OnGUI( Rect position, SerializedProperty property, GUIContent label )
		{
			SerializedProperty type = property.FindPropertyRelative( "type" );

			position.height = EditorGUIUtility.singleLineHeight;
			EditorGUI.PropertyField( position, type, label );

			if( !IsMultiFingerHold( type ) )
				return;

			EditorGUI.indentLevel++;
			for( int i = 0; i < multiFingerHoldProperties.Length; i++ )
			{
				position.y += position.height + EditorGUIUtility.standardVerticalSpacing;
				EditorGUI.PropertyField( position, property.FindPropertyRelative( multiFingerHoldProperties[i] ) );
			}
			EditorGUI.indentLevel--;
		}

		public override float GetPropertyHeight( SerializedProperty property, GUIContent label )
		{
			float height = EditorGUIUtility.singleLineHeight;
			if( IsMultiFingerHold( property.FindPropertyRelative( "type" ) ) )
				height += multiFingerHoldProperties.Length * ( EditorGUIUtility.singleLineHeight + EditorGUIUtility.standardVerticalSpacing );

			return height;
		}

		private bool IsMultiFingerHold( SerializedProperty type )
		{
			return !type.hasMultipleDifferentValues && type.intValue == (int) DebugLogOpenGestureType.MultiFingerHold;
		}
	}
}
