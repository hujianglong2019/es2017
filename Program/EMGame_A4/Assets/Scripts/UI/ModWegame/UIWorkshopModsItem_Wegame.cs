using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using System;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;
using rail;

public class UIWorkshopModsItem_Wegame : UIScrollViewLayoutGroupItem
{
    public RawImage _previewImage;
    public GameObject _noImageObject;
    public Text _title;
    public Text _subCount;
    public Text _rating;
 
    public Button _btnSubscribe;
    public Button _btnUnsubscribe;
    public Toggle _toggleActive;



    public GameObject _installed;
    public Image _installingValue;
    public Text _installingText;

    public Button _btnSelect;
    public Image _selectBg;

    public Action<int> OnSelected;
 

    private ModWeGame _modWegame;
    private int _modIndex;
    private bool _needUpdate;

    private void Awake()
    {
        _btnSubscribe.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickSubscribe);
        _btnUnsubscribe.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickUnSubscribe);
        this._toggleActive.onValueChanged.AddListener(new UnityAction<bool>(this.OnActivateToggle));

        if(_btnSelect!=null)
        {
            _btnSelect.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickSelect);
        }
    }

    private void Update()
    {
        if (_modWegame == null)
            return;

        if (!this._needUpdate)
            return;

        if (_modWegame.IsDownloading)
        {
            Utility.SetActive(_installed.gameObject,false);
            Utility.SetActive(this._installingValue.transform.parent.gameObject, true);

            RailSpaceWorkSyncProgress progress = new RailSpaceWorkSyncProgress();
            _modWegame.ModDetail.GetSyncProgress(progress);
            _installingText.text = ((int)(progress.progress*100)).ToString() + "%";
        }
        else if(_modWegame.IsInstalled)
        {
            Utility.SetActive(_installed.gameObject, true);
            Utility.SetActive(this._installingValue.transform.parent.gameObject, false);
        }
        
    }

    public override void Selected(bool value)
    {
        base.Selected(value);

        Utility.SetActive(this._selectBg.gameObject, value);
    }

    void OnClickSelect()
    {
        if (OnSelected != null)
            OnSelected(_modIndex);
    }

    #region Subscribe
    void OnClickSubscribe()
    {
        WeGameManager.Instance.ModManager.ModSubscriber.OnSuccess += SubscribeSuccess;
        WeGameManager.Instance.ModManager.ModSubscriber.OnFailure += SubscribeFailed;
        WeGameManager.Instance.ModManager.ModSubscriber.Subscribe(_modWegame.ID_Wegame, true);
    }

    void OnClickUnSubscribe()
    {
        WeGameManager.Instance.ModManager.ModSubscriber.OnSuccess += UnSubscribeSuccess;
        WeGameManager.Instance.ModManager.ModSubscriber.OnFailure += SubscribeFailed;
        WeGameManager.Instance.ModManager.ModSubscriber.Subscribe(_modWegame.ID_Wegame, false);
    }

    private void SubscribeSuccess(AsyncSubscribeSpaceWorksResult result)
    {
        if (result.user_data != "Subscribe" + _modWegame.ID.ToString())
            return;

        WeGameManager.Instance.ModManager.ModSubscriber.OnSuccess -= SubscribeSuccess;
        WeGameManager.Instance.ModManager.ModSubscriber.OnFailure -= SubscribeFailed;

        UIManager.Instance.Command(UIOperation.Show, UIModelName.Dialog, UIManager.CanvasType.top, "", Language.Instance.GetText("STRINGS.UI.MOD.WORKSHOP.SUBSCRIBESUCCESSED"), UIDialogBtnStat.ok, null);

        _modWegame.IsSubscribed = true;
        if(WeGameManager.Instance.ModManager.GetSubscribedMod(_modWegame.ID)==null)
        {
            WeGameManager.Instance.ModManager._allSubscribed.Add(_modWegame);
        }

        OnUpdate();
    }

    private void UnSubscribeSuccess(AsyncSubscribeSpaceWorksResult result)
    {
        if (result.user_data != "Subscribe" + _modWegame.ID.ToString())
            return;

        WeGameManager.Instance.ModManager.ModSubscriber.OnSuccess -= UnSubscribeSuccess;
        WeGameManager.Instance.ModManager.ModSubscriber.OnFailure -= SubscribeFailed;

        UIManager.Instance.Command(UIOperation.Show, UIModelName.Dialog, UIManager.CanvasType.top, "", Language.Instance.GetText("STRINGS.UI.MOD.WORKSHOP.UNSUBSCRIBESUCCESSED"), UIDialogBtnStat.ok, null);

        _modWegame.IsSubscribed = false;

        ModWeGame item = WeGameManager.Instance.ModManager.GetSubscribedMod(_modWegame.ID);
        if (item != null)
        {
            WeGameManager.Instance.ModManager._allSubscribed.Remove(item);
        }

        OnUpdate();
    }

    private void SubscribeFailed(AsyncSubscribeSpaceWorksResult result)
    {
        if (result.user_data == "Subscribe" + _modWegame.ID.ToString())
            return;

        WeGameManager.Instance.ModManager.ModSubscriber.OnSuccess -= SubscribeSuccess;
        WeGameManager.Instance.ModManager.ModSubscriber.OnFailure -= SubscribeFailed;

        UIManager.Instance.Command(UIOperation.Show, UIModelName.Dialog, UIManager.CanvasType.top, "", string.Format(Language.Instance.GetText("STRINGS.UI.MOD.WORKSHOP.SUBSCRIBEFAILED"), result.result), UIDialogBtnStat.ok, null);
    }
    #endregion

    void OnActivateToggle(bool inActivate)
    {
        this._modWegame.IsActive = inActivate;
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1,false, 0f);
        if (this._toggleActive.isOn)
            this._toggleActive.transform.GetChild(1).GetComponent<Text>().ShowText("STRINGS.UI.MOD.MODSUBMIT.TESTON");
        else this._toggleActive.transform.GetChild(1).GetComponent<Text>().ShowText("STRINGS.UI.MOD.MODSUBMIT.TESTOFF");
    }

    public void Show(ModWeGame modItem, int index, Action<int> OnSelect,bool needUpdate)
    {
        Utility.SetActive(this.gameObject, true);

        this._needUpdate = needUpdate;
        this._modWegame = modItem;
        this._modIndex = index;
        this.OnSelected = OnSelect;
        this._modWegame.OnUpdate = OnUpdate;

        ShowInfo(modItem);
    }

    void OnUpdate()
    {
        ShowInfo(_modWegame);
    }

    void ShowInfo(ModWeGame modItem)
    {
        ModWeGame SubscribedMod = WeGameManager.Instance.ModManager.GetSubscribedMod(modItem.ID);
        if (SubscribedMod != null)
            modItem.IsSubscribed = true;
        else modItem.IsSubscribed = false;

        _title.text = modItem.Name;

        if(modItem.PreviewTexture == null )
        {
            Utility.SetActive(_noImageObject.gameObject,true);
            Utility.SetActive(_previewImage.gameObject,false);
        }
        else
        {
            Utility.SetActive(_previewImage.gameObject, true);
            _previewImage.texture = modItem.PreviewTexture;
        }

        _subCount.text = Language.Instance.GetText("STRINGS.UI.MOD.WORKSHOP.SUBSCRIBEDCOUNT") + " : " + modItem.TotalSubs;
        _rating.text = Language.Instance.GetText("STRINGS.UI.MOD.WORKSHOP.RATING") + " : " + modItem.Score + "%";

        _btnSubscribe.gameObject.SetActive(!modItem.IsSubscribed);
        _btnUnsubscribe.gameObject.SetActive(modItem.IsSubscribed);
        _toggleActive.isOn = modItem.IsActive;

        if (modItem.IsInstalled && modItem.IsSubscribed && this._needUpdate)
            _toggleActive.transform.parent.gameObject.SetActive(true);
        else _toggleActive.transform.parent.gameObject.SetActive(false);

        Utility.SetActive(_installed.gameObject, false);
        Utility.SetActive(this._installingValue.transform.parent.gameObject, false);

        if (this._needUpdate && modItem.NeedsUpdate)
        {
            modItem.UpdateWorkspace();
        }
    }
}
