using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;

public class UIGameSettingEmailEnable : MonoBehaviour
{
    public List<EmailType> _emailEnableNames;
    public List<GameObject> _emailEnableItems;
    public bool _isInit = false;

    void Awake()
    {
        while(_emailEnableNames.Count> _emailEnableItems.Count)
        {
            GameObject item = GameObject.Instantiate(_emailEnableItems[0]);
            item.transform.SetParent(_emailEnableItems[0].transform.parent);
            item.transform.localScale = Vector3.one;
            _emailEnableItems.Add(item);
        }

        for(int i=0;i< _emailEnableItems.Count;i++)
        {
            if (i >= _emailEnableNames.Count)
            {
                Utility.SetActive(_emailEnableItems[i], false);
                continue;
            }

            Utility.SetActive(_emailEnableItems[i], true);
            _emailEnableItems[i].name = _emailEnableNames[i].ToString();
            _emailEnableItems[i].transform.GetChild(0).GetComponent<Toggle>().isOn = !GameManager.Instance._game.GameSetting.GetEmailEnable(_emailEnableNames[i]);
            _emailEnableItems[i].transform.GetChild(0).transform.GetChild(1).GetComponent<Text>().ShowText("STRINGS.UI.UIGAMESETTING.EMAIL_"+ _emailEnableNames[i].ToString().ToUpper());
        }
        _isInit = true;
    }

    public void BtnReset()
    {
        for (int i = 0; i < _emailEnableItems.Count; i++)
        {
            if (i >= _emailEnableNames.Count)
            {
                Utility.SetActive(_emailEnableItems[i], false);
                continue;
            }

            Utility.SetActive(_emailEnableItems[i], true);
            _emailEnableItems[i].name = _emailEnableNames[i].ToString();
            _emailEnableItems[i].transform.GetChild(0).GetComponent<Toggle>().isOn = false;
        }
    }
}
