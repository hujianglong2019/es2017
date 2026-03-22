using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using DG.Tweening;
using XL.Game.Language;

public class UICareerCreateTeamLogoItem : MonoBehaviour 
{
    public Image _teamLogo;
    public GameObject _select;
    public UnityAction<int> OnSelect;
    public int _index;

    private void Awake()
    {
        this.GetComponent<Button>().OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.Career_UI_Click, OnClickSelect);
    }

    public void Show(int index,Sprite logo)
    {
        _index = index;
        _teamLogo.sprite = logo;
        Select(false);
    }

    public void Select(bool value)
    {
        Utility.SetActive(_select,value);
    }

    void OnClickSelect()
    {
        if (OnSelect != null)
            OnSelect(_index);
    }
}
