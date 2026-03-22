using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.EventSystems;

public class UICareerTeamMemberSelectItem : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public Text _name;
    public Image _icon;
    public Text _position;

    public GameObject _select;
    public UnityAction<int> OnSelect;
    public int _index;
    public uint _ID;

    private void Awake()
    {
        this.GetComponent<Button>().OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickItem);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        Select(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        Select(false);
    }

    public void Show(int index,uint ID)
    {
        _ID = ID;
        _index = index;

        EMCareerRole role;
        if (ID == 0)
            role = GameManager.Instance._careerGame._player;
        else
            role = GameManager.Instance._careerGame.GetNPC(ID);

        if (null != _name)
            _name.text =LanguageManager.Instance.GetText(role._nickName);

        if (null != _icon)
            _icon.sprite = role.GetRoleHeadImage();

        if (null != _position)
            _position.text = LanguageManager.Instance.GetText("STRINGS.CONFIG.POSITION_MOBA." + role._position.ToString().ToUpper());

        Select(false);
    }

    public void Select(bool value)
    {
        Utility.SetActive(_select, value);
    }

    void OnClickItem()
    {
        if (OnSelect != null)
            OnSelect(_index);
    }
}
