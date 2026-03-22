using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using System;
using XL.Game.Language;

public class UICareerCreateTeam : UICareerBase
{
    public InputField _name;
    public Text _nameError;

    public Image _teamLogo;
    public UIScrollViewLayoutGroup _teamLogos;
    public Button _btnConfirm;

    private List<Sprite> _selectTeamIcon;
    private int _currentIndex;
    private Action _callback;

    public override void Open(params object[] argument)
    {
        base.Open(argument);
        _callback = argument[0] as Action;
        _btnConfirm.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.Career_UI_Click, OnClickConfirm);
        _name.onValueChanged.RemoveAllListeners();
        _name.onValueChanged.AddListener(OnNameChanged);
        _selectTeamIcon = GameManager.Instance._careerGame._playerManager._selectTeamIcon;
        _teamLogos.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnUpdateItem),_selectTeamIcon.Count);
        _nameError.gameObject.SetActive(false);
        _name.text = "";
        Utility.SetActive(_btnConfirm.gameObject, false);
        SelectIndex(0);
    }

    public override void Close(params object[] argument)
    {
        base.Close(argument);

        if (_callback != null)
            _callback();
    }

    protected override void ShowBottomBar()
    {
    }

    protected override void HideBottomBar()
    {
    }

    bool OnUpdateItem(int index,GameObject item)
    {
        if (index >= _selectTeamIcon.Count)
            return false;
        item.GetComponent<UICareerCreateTeamLogoItem>().Show(index,_selectTeamIcon[index]);
        item.GetComponent<UICareerCreateTeamLogoItem>().OnSelect = SelectIndex;
        return true;
    }

    void SelectIndex(int index)
    {
        _currentIndex = index;
        _teamLogos.Refresh();
        RectTransform item = _teamLogos.GetItem(index);
        if (item != null)
        {
            item.gameObject.GetComponent<UICareerCreateTeamLogoItem>().Select(true);
            _teamLogo.sprite = item.gameObject.GetComponent<UICareerCreateTeamLogoItem>()._teamLogo.sprite;
        }
    }

    void OnNameChanged(string name)
    {
        if (name != null && name != "")
        {
            Utility.SetActive(_btnConfirm.gameObject,true);
            _nameError.gameObject.SetActive(false);

            //if (name.Length > 10)
            //{
            //    name = name.Substring(0, 10);
            //    _name.text = name;
            //    _nameError.gameObject.SetActive(true);
            //    _nameError.ShowText("STRINGS.UI.CAREERUI.CREATEPLAYERTEAM.NAMEERROR_TEAMNAME");
            //}
            //else
            //{
            //    _nameError.gameObject.SetActive(false);
            //}
        }
        else
        {
            Utility.SetActive(_btnConfirm.gameObject, false);
        }
    }

    void OnClickConfirm()
    {
        if (Language.Instance.ContainSensitiveWords(_name.text))
        {
            _nameError.gameObject.SetActive(true);
            _nameError.ShowText("STRINGS.UI.LOGIN.CONTAINSENSITIVE");
            return;
        }

        GameManager.Instance._careerGame._player._teamName = _name.text;
        GameManager.Instance._careerGame._player._teamIconName = _teamLogo.sprite.name;
        GameManager.Instance._careerGame._player._teamIcon = null;
        GameManager.Instance._careerGame._player.GetTeamLogo();
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.CareerCreateTeam, UIManager.CanvasType.normal);
    }

    protected override void Update()
    {
        base.Update();

        if (Input.GetKeyDown(KeyCode.Return) && _btnConfirm.gameObject.activeSelf)
        {
            OnClickConfirm();
        }
    }
}
