using System;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace IngameDebugConsole
{
    [Serializable]
    public struct TextWrapper
    {
        public Graphic Target;

        public readonly RectTransform rectTransform => Target.rectTransform;

        public readonly string text
        {
            get
            {
                if (Target is TextMeshProUGUI tmpText)
                    return tmpText.text;
                else if (Target is Text legacyText)
                    return legacyText.text;
                else
                    return null;
            }
            set
            {
                if (Target is TextMeshProUGUI tmpText)
                    tmpText.text = value;
                else if (Target is Text legacyText)
                    legacyText.text = value;
            }
        }

        public readonly void SetText(int value)
        {
            if (Target is TextMeshProUGUI tmpText)
                tmpText.SetText("{0}", value);
            else if (Target is Text legacyText)
                legacyText.text = value.ToString();
        }

        public readonly void SetText(string text, int startIndex, int length, DebugLogManager manager)
        {
            if (Target is TextMeshProUGUI tmpText)
            {
                if (manager.textBuffer.Length < length)
                    manager.textBuffer = new char[length];

                text.CopyTo(startIndex, manager.textBuffer, 0, length);
                tmpText.SetText(manager.textBuffer, 0, length);
            }
            else if (Target is Text legacyText)
                legacyText.text = text.Substring(startIndex, length);
        }

        public readonly void SetText(StringBuilder sb, DebugLogManager manager)
        {
            if (Target is TextMeshProUGUI tmpText)
            {
                if (manager.textBuffer.Length < sb.Length)
                    manager.textBuffer = new char[sb.Length];

                sb.CopyTo(0, manager.textBuffer, 0, sb.Length);
                tmpText.SetText(manager.textBuffer, 0, sb.Length);
            }
            else if (Target is Text legacyText)
                legacyText.text = sb.ToString();
        }
    }
}
