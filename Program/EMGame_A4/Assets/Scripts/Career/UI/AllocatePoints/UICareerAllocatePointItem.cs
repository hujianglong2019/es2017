using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UICareerAllocatePointItem : MonoBehaviour
{
    public Text _point;
    public Button _btnReduce, _btnAdd;

    protected UICareerAllocatePoints _ui;
    protected int _index;
    protected int _base, _add;

    public int AddPoints
    {
        get
        {
            return _add;
        }
    }

    void Awake()
    {
        _btnReduce.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnReduceClick);
        _btnAdd.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnAddClick);
    }

    public void Init(UICareerAllocatePoints ui, int index)
    {
        _ui = ui;
        _index = index;
        _base = (int)GameManager.Instance._careerGame._player._gamerAbility[index];
        _add = 0;
    }

    public void Show()
    {
        string text = _base.ToString();
        if(_add > 0)
        {
            text += "  <color=#497C14>+" + _add.ToString() + "</color>";
        }

        _point.text = text;

        _btnAdd.interactable = !(_base + _add >= 100 || _ui.points <= 0);
        _btnReduce.interactable = (_add != 0);
    }

    public void OnAddClick()
    {
        if(_ui.points > 0)
        {
            _ui.points--;
            _add++;

            _ui.RefreshAbility();
        }
    }

    public void OnReduceClick()
    {
        if(_add > 0)
        {
            _add--;
            _ui.points++;

            _ui.RefreshAbility();
        }
    }
}
