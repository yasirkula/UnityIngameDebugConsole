using System;
using System.Reflection;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace IngameDebugConsole
{
    public abstract class BaseWrapperDrawer<T> : PropertyDrawer where T : Object
    {
        protected virtual string TargetFieldName => "Target";
        protected abstract string NullValueHint { get; }

        private static readonly FieldInfo lastControlIDField = typeof(EditorGUIUtility).GetField("s_LastControlID", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static);
        private static readonly Func<int, bool> hasKeyboardFocusMethod = typeof(GUIUtility).GetMethod("HasKeyFocus", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static) is MethodInfo method ? (Func<int, bool>)Delegate.CreateDelegate(typeof(Func<int, bool>), method) : (_ => false);

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            SerializedProperty targetProp = property.FindPropertyRelative(TargetFieldName);
            using EditorGUI.PropertyScope scope = new(position, label, property);
            position = EditorGUI.PrefixLabel(position, scope.content);

            bool showMixedValue = EditorGUI.showMixedValue;
            EditorGUI.showMixedValue = targetProp.hasMultipleDifferentValues;

            EditorGUI.BeginChangeCheck();
            T target = EditorGUI.ObjectField(position, GUIContent.none, targetProp.objectReferenceValue, typeof(T), true) as T;
            if (EditorGUI.EndChangeCheck() && (target == null || IsTargetValid(target)))
                targetProp.objectReferenceValue = target;

            EditorGUI.showMixedValue = showMixedValue;

            /// Replace the default "None (T)" text with <see cref="NullValueHint"/>.
            if (Event.current.type == EventType.Repaint && target == null && !targetProp.hasMultipleDifferentValues)
            {
                int id = (int)(lastControlIDField?.GetValue(null) ?? -1); // ObjectField's id
                bool isHover = position.Contains(Event.current.mousePosition);

                using GUI.ClipScope _ = new(new Rect(position.x, position.y, position.width - 19f, position.height));
                EditorStyles.objectField.Draw(new Rect(0f, 0f, position.width, position.height), new GUIContent(NullValueHint),
                    isHover,
                    GUIUtility.hotControl == id,
                    DragAndDrop.activeControlID == id,
                    hasKeyboardFocusMethod(id));
            }
        }

        protected abstract bool IsTargetValid(T target);
    }

    [CustomPropertyDrawer(typeof(TextWrapper))]
    public class TextWrapperDrawer : BaseWrapperDrawer<Graphic>
    {
        protected override string NullValueHint => "None (Text)";
        protected override bool IsTargetValid(Graphic target) => target is Text || target is TextMeshProUGUI;
    }

    [CustomPropertyDrawer(typeof(FontWrapper))]
    public class FontWrapperDrawer : BaseWrapperDrawer<Object>
    {
        protected override string NullValueHint => "None (Font)";
        protected override bool IsTargetValid(Object target) => target is Font || target is TMP_FontAsset;
    }
}
