using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using XL.Game.Language;

public class UINextDayItemMessage : MonoBehaviour
{
    public enum NextDayItemMessageType
    {
        email,
    }

    public Image _typeIcon;
    public Text _content;

    public void ShowMessage(string content, NextDayItemMessageType type)
    {
        _content.ShowText(content);
    }
}
