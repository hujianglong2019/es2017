using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using System;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;
using rail;

public class UIWorkshopMods_Wegame : UIBase
{
    public Toggle[] _tabSelect;
    public Button _btnMangerMod;
    public Button _btnClose;
    public UIScrollViewLayoutGroup _mods;
    public UIWorkshopModsItemDetail_Wegame _detail;

    private List<ModWeGame> _modItems;
    private int _selectedIndex = 0;

    private int _finishedFetchIndex;

    protected override void Awake()
    {
        base.Awake();
        this._btnClose.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, new UnityAction(this.BtnClose));
        this._btnMangerMod.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, new UnityAction(this.OnClickManagerMod));
    }

    bool UpdateModItem(int index,GameObject obj)
    {
        if(index>= _modItems.Count)
            return false;

        obj.name = index.ToString();
        obj.GetComponent<UIWorkshopModsItem_Wegame>().Show(_modItems[index], index, new Action<int>(OnSelectItem), _tabSelect[1].isOn);
        return true;
    }

    void OnSelectItem(int index)
    {
        _selectedIndex = index;
        this._mods.SelectedIndex = index;
        _detail.gameObject.SetActive(true);
        _detail.Show(_modItems[_selectedIndex]);
    }

    #region  Popular
    private void OnFetchMostPopularSuccess(AsyncQuerySpaceWorksResult result)
    {
        _finishedFetchIndex++;
        if(_finishedFetchIndex>=3)
        {
            _tabSelect[0].isOn = true;
            UIManager.Instance.Command(UIOperation.Hide, UIModelName.NetworkWait, UIManager.CanvasType.top);
        }  
    }

    private void OnFetchMostPopularFailure(string inErrorType)
    {
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.NetworkWait, UIManager.CanvasType.top);
        UIManager.Instance.Command(UIOperation.Show, UIModelName.Dialog, UIManager.CanvasType.top, "", string.Format(Language.Instance.GetText("STRINGS.UI.MOD.MODSUBMIT.ONFETCHMOSTPOPULARFAILURE"), inErrorType), UIDialogBtnStat.ok, null);
    }
    #endregion

    #region my publish
    private void OnFetchMyPublishedSuccess(AsyncQuerySpaceWorksResult result)
    {
        _finishedFetchIndex++;
        if (_finishedFetchIndex >= 3)
        {
            _tabSelect[0].isOn = true;
            UIManager.Instance.Command(UIOperation.Hide, UIModelName.NetworkWait, UIManager.CanvasType.top);
        }
    }

    private void OnFetchMyPublishedFailure(string inErrorType)
    {
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.NetworkWait, UIManager.CanvasType.top);
        UIManager.Instance.Command(UIOperation.Show, UIModelName.Dialog, UIManager.CanvasType.top, "", string.Format(Language.Instance.GetText("STRINGS.UI.MOD.MODSUBMIT.GETMYPUBLISHED_FAILED"), inErrorType), UIDialogBtnStat.ok, null);
    }
    #endregion

    #region Subscribed
    private void OnFetchSubscribedSuccess(AsyncGetMySubscribedWorksResult result)
    {
        _finishedFetchIndex++;
        if (_finishedFetchIndex >= 3)
        {
            _tabSelect[0].isOn = true;
            UIManager.Instance.Command(UIOperation.Hide, UIModelName.NetworkWait, UIManager.CanvasType.top);
        }
    }

    private void OnFetchSubscribedFailure(string inErrorType)
    {
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.NetworkWait, UIManager.CanvasType.top);
        UIManager.Instance.Command(UIOperation.Show, UIModelName.Dialog, UIManager.CanvasType.top, "", string.Format(Language.Instance.GetText("STRINGS.UI.MOD.MODSUBMIT.ONFETCHSUBSCRIBEDFAILURE"), inErrorType), UIDialogBtnStat.ok, null);
    }
    #endregion

    public void OnClilkMore()
    {
        IRailFloatingWindow window = rail_api.RailFactory().RailFloatingWindow();
        RailResult result = window.AsyncShowRailFloatingWindow(EnumRailWindowType.kRailWindowUserSpaceStore, "");
        if (result == RailResult.kSuccess)
        {
            Debug.Log("ShowRailFloatingWindow success!");
        }
        else
        {
            Debug.Log("ShowRailFloatingWindow failed!");
        }
    }

    void BtnClose()
    {
        UIManager.Instance.Command(UIOperation.Hide, this._modleName, this._canvasType);

        if (WeGameManager.Initialized)
        {
            WeGameModManager modManager = WeGameManager.Instance.ModManager;
            if (modManager.ModPublisher.StagingMod.IsTestLocal)
            {
                return;
            }

            foreach (var mod in WeGameManager.Instance.ModManager._allSubscribed)
            {
                if(mod.IsActive)
                    mod.Init();
            }

            GameManager.Instance.MODInit();
        }
    }

    void OnClickManagerMod()
    {
        UIManager.Instance.Command(UIOperation.Show, UIModelName.WorkshopModsSubmit_Wegame, UIManager.CanvasType.top);
    }

    void OnTabChanged_0(bool value)
    {
        _modItems = WeGameManager.Instance.ModManager._allMostPopular;
        _mods.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(UpdateModItem), _modItems.Count);
        if (_modItems.Count > 0)
        {
            OnSelectItem(0);
        }
    }

    void OnTabChanged_1(bool value)
    {
        _modItems = WeGameManager.Instance.ModManager._allSubscribed;
        _mods.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(UpdateModItem), _modItems.Count);

        if (_modItems.Count > 0)
        {
            OnSelectItem(0);
        }
    }

    void OnTabChanged_2(bool value)
    {
        _modItems = WeGameManager.Instance.ModManager._allPublished;
        _mods.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(UpdateModItem), _modItems.Count);
        if (_modItems.Count > 0)
        {
            OnSelectItem(0);
        }
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        if (WeGameManager.Initialized)
        {
            _finishedFetchIndex = 0;
            UIManager.Instance.Command(UIOperation.Show, UIModelName.NetworkWait, UIManager.CanvasType.top);
            WeGameManager.Instance.ModManager.ModFetcher.OnFetchMostPopularSuccess = this.OnFetchMostPopularSuccess;
            WeGameManager.Instance.ModManager.ModFetcher.OnFetchMostPopularFailure = this.OnFetchMostPopularFailure;
            WeGameManager.Instance.ModManager.ModFetcher.GetMostPopular();

            WeGameManager.Instance.ModManager.ModFetcher.OnFetchSubscribedSuccess = this.OnFetchSubscribedSuccess;
            WeGameManager.Instance.ModManager.ModFetcher.OnFetchSubscribedFailure = this.OnFetchSubscribedFailure;
            WeGameManager.Instance.ModManager.ModFetcher.GetMySubscribed();

            WeGameManager.Instance.ModManager.ModFetcher.OnFetchMyPublishedSuccess = this.OnFetchMyPublishedSuccess;
            WeGameManager.Instance.ModManager.ModFetcher.OnFetchMyPublishedFailure = this.OnFetchMyPublishedFailure;
            WeGameManager.Instance.ModManager.ModFetcher.GetMyPublished();

            foreach (var item in _tabSelect)
            {
                item.onValueChanged.RemoveAllListeners();
                item.isOn = false;
            }
            _tabSelect[0].onValueChanged.AddListener(OnTabChanged_0);
            _tabSelect[1].onValueChanged.AddListener(OnTabChanged_1);
            _tabSelect[2].onValueChanged.AddListener(OnTabChanged_2);

        }
        else
        {
            UIManager.Instance.Command(UIOperation.Show, UIModelName.Dialog, UIManager.CanvasType.top, "", "STRINGS.UI.MOD.WORKSHOP.STEAMCONNECTERROR", UIDialogBtnStat.ok, new UIDialog.UIDialogCallBack(CloseCallBack));
        }

    }

    void CloseCallBack(UIDialogBtnStat stat)
    {
        BtnClose();
    }
}
