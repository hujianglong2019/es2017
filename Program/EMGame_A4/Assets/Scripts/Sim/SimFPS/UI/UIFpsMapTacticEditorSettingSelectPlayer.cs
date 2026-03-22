using UnityEngine;
using UnityEngine.UI;
using System;
using System.Linq;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;

public class UIFpsMapTacticEditorSettingSelectPlayer : MonoBehaviour {

    public GameObject _ct, _t, _select;
    public Text _name;

    private UIFpsMapTacticEditorSetting _UITacticEditorSetting;
    private int _playerIndex;

    public void OnClick()
    {
        _UITacticEditorSetting.ShowPlayer(_playerIndex);
    }

    public void Select(bool value)
    {
        Utility.SetActive(_select, value);
    }

    public void Show(int playerIndex,bool isCT, UIFpsMapTacticEditorSetting UITacticEditorSetting)
    {
        _playerIndex = playerIndex;
        _name.text = (playerIndex+1).ToString();
        _UITacticEditorSetting = UITacticEditorSetting;

        Utility.SetActive(_ct.gameObject, false);
        Utility.SetActive(_t.gameObject, false);
        if (isCT)
        {
            Utility.SetActive(_ct.gameObject, true);
        }
        else
        {
            Utility.SetActive(_t.gameObject, true);
        }
    }

}
