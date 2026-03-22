using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class UIContractPlayerItem : MonoBehaviour
{
    public Text _dic;
    public Image _icon;

    public void Show(string name, bool smileColor)
    {
        _dic.text = name;
        if(smileColor)
        {
            _icon.sprite= ResourceManager.FindSprite("UI/common", "face_1");
        }
        else
        {
            _icon.sprite = ResourceManager.FindSprite("UI/common", "face_3");
        }
    }
}
