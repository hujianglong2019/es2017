using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using XL.Game.Language;

public class UITeamTacticMOBACreate : MonoBehaviour {

    public UITeamTacticMOBADynamicManager _manager;
    public TMPro.TMP_InputField _input;
    public UIScrollView2 _scroll;

    private List<string> _names;

    void Awake()
    {
        _scroll.Init(OnScrollUpdate);
    }

    public void Show(string name)
    {
        gameObject.SetActive(true);
        _input.text = Language.Instance.GetText(name);
        _names = GameManager.Instance._game._tacticManager.GetPlayerCustomTacticNames();
        _scroll.Reload(_names.Count);
    }

    bool OnScrollUpdate(bool init, int index, GameObject item)
    {
        if (init)
            return false;

        if (index >= _names.Count)
            return false;

        item.GetComponentInChildren<Text>().text = _names[index];
        item.SetActive(true);

        return true;
    }

    public void OnClickName(Text text)
    {
        _input.text = Language.Instance.GetText(text.text);
    }

    public void OnClickCancle()
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);
        gameObject.SetActive(false);
    }

    public void OnClickSave()
    {
        //TODO 弹出确定框？
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);

        // check for sensitive content
        if (Language.Instance.ContainSensitiveWords(_input.text))
        {
            _input.text = Language.Instance.GetText("STRINGS.UI.LOGIN.CONTAINSENSITIVE");
            return;
        }
        //判断玩家战术库中是否有该名字的战术 有的话替换 没有就新建
        int index = -1;
        for (int i = 0; i < _names.Count; i++)
        {

            if (_names[i].Equals(_input.text))
            {
                index = i;
                break;
            }
        }

        if(index >= 0) //替换
        {
            _manager.SaveEditTactic();
        }
        else //新建
        {
            _manager.SaveCreateTactic(_input.text);
        }

        gameObject.SetActive(false);
    }
}
