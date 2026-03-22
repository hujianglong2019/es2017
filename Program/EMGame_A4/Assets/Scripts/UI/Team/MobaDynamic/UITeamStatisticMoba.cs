using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using System;
using XL.Game.Language;

public class UITeamStatisticMoba : MonoBehaviour
{
    public LayoutGroup _blueGroup;
    public LayoutElement _blueItem;
    public LayoutGroup _redGroup;
    public LayoutElement _redItem;
    public Transform _toggle;
    public Button _close;
    [HideInInspector]
    public List<int> ToggleOnEnum;

    // Use this for initialization
    private void Awake()
    {
        for (int i = 0; i < 4; i++)//clone 4 item each team
        {
            GameObject tempBlue = Instantiate(_blueItem.gameObject, Vector3.zero, Quaternion.identity) as GameObject;
            tempBlue.transform.SetParent(_blueGroup.transform);
            tempBlue.transform.localScale = new Vector3(1f, 1f, 1f);
            tempBlue.transform.SetAsLastSibling();
            tempBlue.SetActive(true);
            tempBlue.name = (i + 1).ToString();

            GameObject tempRed = Instantiate(_redItem.gameObject, Vector3.zero, Quaternion.identity) as GameObject;
            tempRed.transform.SetParent(_redGroup.transform);
            tempRed.transform.localScale = new Vector3(1f, 1f, 1f);
            tempBlue.transform.SetAsLastSibling();
            tempRed.SetActive(true);
            tempRed.name = (i + 1).ToString();
        }

        for (int i = 0; i < _toggle.childCount; i++)
        {
            _toggle.GetChild(i).GetComponent<Toggle>().onValueChanged.AddListener(CalculateToggle);
        }
        _close.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, Close);
    }

    public void Show()
    {
        MobaGame.Instance.ShowBlurEffect(true);

        foreach (var item in MobaGame.Instance.GetTeam(0)._players)//player
        {
            _blueGroup.transform.GetChild((int)item._playerPosition).GetComponent<UITeamStatisticMobaItem>().Show(item);
        }

        foreach (var item in MobaGame.Instance.GetTeam(1)._players)//ai
        {
               _redGroup.transform.GetChild((int)item._playerPosition).GetComponent<UITeamStatisticMobaItem>().Show(item);
        }
        ToggleOnEnum = new List<int>();
        CalculateToggle(true);
        _close.gameObject.SetActive(!MobaUIMain.Instance.End);
    }

    void CalculateToggle(bool value)
    {
        for (int i = 0; i < _toggle.childCount; i++)
        {
            if (_toggle.GetChild(i).GetComponent<Toggle>().isOn)
            {
                switch (i)
                {
                    case 0:
                        if(!ToggleOnEnum.Contains(1))
                            ToggleOnEnum.Add(1);//output
                        break;

                    case 1:
                        if(!ToggleOnEnum.Contains(2))
                            ToggleOnEnum.Add(2);//damage
                        break;
                }
            }
            else
            {
                switch (i)
                {
                    case 0:
                        if (ToggleOnEnum.Contains(1))
                            ToggleOnEnum.Remove(1);//output
                        break;

                    case 1:
                        if (ToggleOnEnum.Contains(2))
                            ToggleOnEnum.Remove(2);//damage
                        break;
                }
            }
        }
        float maxNum = float.MinValue;
        for (int i = 0; i < 5; i++)
        {
            if (MobaGame.Instance.GetPlayer(0, i).OutPut > maxNum)
                maxNum = MobaGame.Instance.GetPlayer(0, i).OutPut;
            if (MobaGame.Instance.GetPlayer(1, i).OutPut > maxNum)
                maxNum = MobaGame.Instance.GetPlayer(1, i).OutPut;
            if (MobaGame.Instance.GetPlayer(0, i).SufferDamage > maxNum)
                maxNum = MobaGame.Instance.GetPlayer(0, i).SufferDamage;
            if (MobaGame.Instance.GetPlayer(1, i).SufferDamage > maxNum)
                maxNum = MobaGame.Instance.GetPlayer(1, i).SufferDamage;
        }
        for (int i = 0; i < 5; i++)
        {
            _blueGroup.transform.GetChild(i).GetComponent<UITeamStatisticMobaItem>().SetSliders(maxNum);
            _redGroup.transform.GetChild(i).GetComponent<UITeamStatisticMobaItem>().SetSliders(maxNum);
        }
    }

    void Close()
    {
        UITeamDetailsDynamicManager.Instance.Close();
    }

}
