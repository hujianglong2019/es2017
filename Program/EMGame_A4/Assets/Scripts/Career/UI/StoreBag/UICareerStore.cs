using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class UICareerStore : UICareerBase
{
    public Text _title;
    public Button _btnBack, _btnConfirm, _btnSell, _btnBuy,_btnUse;
    protected UICareerStorePanel _storePanel;
    protected string _storeName;
    protected bool _isBuy;
    protected bool _isForceRefresh;
    private Action _callback;

    protected override void Awake()
    {
        base.Awake();

        _storePanel = Instantiate(Resources.Load<UICareerStorePanel>("UIPrefabs/Career/StoreBag/UICareerStorePanel"));
        _storePanel.transform.SetParent(transform);
        _btnBack.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnBack);
        _btnConfirm.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnConfirm);
        _btnSell.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnSell);
        _btnBuy.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnBuy);
        _btnUse.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnUse);
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);
        this.GetComponent<CanvasGroup>().alpha = 0F;
        this.GetComponent<CanvasGroup>().DOFade(1, 0.5F);

        _storeName = argument[0].ToString();
        _isForceRefresh = (bool)argument[1];
        _isBuy = (bool)argument[2];

        if(_isForceRefresh)
        {
            GameManager.Instance._careerGame.RefreshStore(_storeName);
        }

        if (argument.Length > 3)
            _callback = argument[3] as Action;

        Show();
    }

    public override void Reopen()
    {
        base.Reopen();
        Show();
    }

    protected override void HideBottomBar()
    {
        base.HideBottomBar();
    }

    public override void Close(params object[] argument)
    {
        base.Close(argument);

        if (_callback != null)
            _callback();
    }

    void Show()
    {
        _title.ShowText(_storeName);

        Dictionary<int, int> goods = new Dictionary<int, int>();
        foreach (var item in GameManager.Instance._careerGame._bagItems)
        {
            CfgCareerGoods good = GameManager.Instance._careerGame._goodsManager.GetGoods(item.Key);
            if (item.Value > 0 && good._useType != EMCareerGoodsUseType.CannotUse)
            {
                goods.Add(item.Key, item.Value);
            }
        }

        //if(goods.Count> 0)
        //    Utility.SetActive(_btnUse.gameObject, true);
        //else Utility.SetActive(_btnUse.gameObject, false);

        if (_isBuy)
        {
            CfgCareerStore cfgStore = GameManager.Instance._careerGame._storeManager.GetStore(_storeName);
            Dictionary<int,int> StoreGoods = GameManager.Instance._careerGame.GetStoreGood(cfgStore._name);
            _storePanel.Show(_storeName, StoreGoods, _isBuy,this);
            Utility.SetActive(_btnSell.gameObject, true);
            Utility.SetActive(_btnBuy.gameObject, false);
            Utility.SetActive(_btnConfirm.gameObject, StoreGoods.Count > 0);
        }
        else
        {
            _storePanel.Show("",goods, _isBuy,this);
            Utility.SetActive(_btnSell.gameObject, false);
            Utility.SetActive(_btnBuy.gameObject, true);
        }
    }

    void OnBack()
    {
        if (UIManager.Instance._UIListTop.Count > 0)
        {
            UIManager.Instance.Command(UIOperation.Hide, UIManager.Instance._UIListTop[UIManager.Instance._UIListTop.Count - 1]._modleName, UIManager.Instance._UIListTop[UIManager.Instance._UIListTop.Count - 1]._canvasType);
        }
    }

    void OnUse()
    {
        UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerBag,UIManager.CanvasType.top,_callback);
    }

    void OnConfirm()
    {
        if(_storePanel._currentItem!=null)
        {
            if(_isBuy)
            {
                int cost = _storePanel._currentItem._good._cost * _storePanel._currentItem._currentCount;
                int have = GameManager.Instance._careerGame._player.GetResoruce(_storePanel._currentItem._good._costType);
                if (cost< have)
                {
                    List<UICareerDialogueCustom.DialogData> data = new List<UICareerDialogueCustom.DialogData>();

                    UICareerDialogueCustom.DialogData dataItem = new UICareerDialogueCustom.DialogData();
                    dataItem._content = "STRINGS.UI.CAREERUI.STOREBAG.CONFRIM_BUY";
                    dataItem._type = UICareerDialogueCustom.DialogDataType.MultipleChoice;
                    dataItem._choices = new List<string>();
                    dataItem._choices.Add(LanguageManager.Instance.GetText("STRINGS.WORD.CONFIRM"));
                    dataItem._choices.Add(LanguageManager.Instance.GetText("STRINGS.WORD.CANCEL"));
                    dataItem._choiceEffect = new List<UICareerDialogueCustom.DialogAction>();
                    UICareerDialogueCustom.DialogAction action1 = new UICareerDialogueCustom.DialogAction();
                    action1._type = UICareerDialogueCustom.DialogActionType.DoMethod;
                    action1._method = new UICareerDialogueCustom.OnDialogComplete(OnConfirm_Buy);
                    dataItem._choiceEffect.Add(action1);

                    UICareerDialogueCustom.DialogAction action2 = new UICareerDialogueCustom.DialogAction();
                    action2._type = UICareerDialogueCustom.DialogActionType.DoMethod;
                    action2._method = null;
                    dataItem._choiceEffect.Add(action2);

                    data.Add(dataItem);
                    UICareerDialogueCustom.ShowTop(data, null);
                }
            }
            else if(!_isBuy && _storePanel._currentItem._good._useType != EMCareerGoodsUseType.CannotUse)
            {
                List<UICareerDialogueCustom.DialogData> data = new List<UICareerDialogueCustom.DialogData>();

                UICareerDialogueCustom.DialogData dataItem = new UICareerDialogueCustom.DialogData();
                dataItem._content = "STRINGS.UI.CAREERUI.STOREBAG.CONFRIM_SELL";

                dataItem._type = UICareerDialogueCustom.DialogDataType.MultipleChoice;
                dataItem._choices = new List<string>();
                dataItem._choices.Add(LanguageManager.Instance.GetText("STRINGS.WORD.CONFIRM"));
                dataItem._choices.Add(LanguageManager.Instance.GetText("STRINGS.WORD.CANCEL"));
                dataItem._choiceEffect = new List<UICareerDialogueCustom.DialogAction>();
                UICareerDialogueCustom.DialogAction action1 = new UICareerDialogueCustom.DialogAction();
                action1._type = UICareerDialogueCustom.DialogActionType.DoMethod;
                action1._method = new UICareerDialogueCustom.OnDialogComplete(OnConfirm_Sell);
                dataItem._choiceEffect.Add(action1);

                UICareerDialogueCustom.DialogAction action2 = new UICareerDialogueCustom.DialogAction();
                action2._type = UICareerDialogueCustom.DialogActionType.DoMethod;
                action2._method = null;
                dataItem._choiceEffect.Add(action2);

                data.Add(dataItem);
                UICareerDialogueCustom.ShowTop(data, null);
            }
        }
    }

    void OnConfirm_Buy(bool value)
    {

        CfgCareerGoods good =  _storePanel._currentItem._good;
        if (good == null)
            return;

        GameManager.Instance._careerGame.ReduceStoreGoodCount(_storeName, good._id, _storePanel._currentItem._currentCount);
        int cost = good._cost * _storePanel._currentItem._currentCount;
        GameManager.Instance._careerGame._player.AddResoruce(good._costType, -cost);

        if (good._useImmediately)
        {
            if (good._useOnce)
                GameManager.Instance._careerGame.AddComsumedGoods(good._id);

            string desc = "";
            foreach (var e in good._effect)
            {
                EMCareerActionManager.TakeAction(e);
                desc += EMCareerActionManager.GetActionDesc(e);
            }

            List<UICareerDialogueCustom.DialogData> data = new List<UICareerDialogueCustom.DialogData>();
            UICareerDialogueCustom.DialogData dataItem = new UICareerDialogueCustom.DialogData();
            dataItem._content = desc;
            dataItem._type = UICareerDialogueCustom.DialogDataType.Subtitles;
            data.Add(dataItem);
            UICareerDialogueCustom.ShowTop(data, null);
        }
        else
        {
            GameManager.Instance._careerGame.AddGoods(_storePanel._currentItem._good._id, _storePanel._currentItem._currentCount);
        }
       
        Show();
    }

    void OnConfirm_Sell(bool value)
    {
        CfgCareerGoods good = _storePanel._currentItem._good;
        if (good == null)
            return;

        int cost = ((int)(0.5F * _storePanel._currentItem._good._cost))* _storePanel._currentItem._currentCount ;
        GameManager.Instance._careerGame._player.AddResoruce(good._costType, cost);
        GameManager.Instance._careerGame.AddGoods(_storePanel._currentItem._good._id, -_storePanel._currentItem._currentCount);
        Show();
    }

    void OnSell()
    {
        _isBuy = false;
        Show();
    }

    void OnBuy()
    {
        _isBuy = true;
        Show();
    }

    protected override bool UpdateHotKey()
    {
        if (!base.UpdateHotKey())
        {
            return false;
        }

        if (Input.GetKeyDown(KeyCode.U) && _btnUse.gameObject.activeSelf)
        {
            OnUse();
        }
        else if(Input.GetKeyDown(KeyCode.Escape))
        {
            OnBack();
        }
        else if (Input.GetKeyDown(KeyCode.S) && _btnSell.gameObject.activeSelf)
        {
            OnSell();
        }
        else if (Input.GetKeyDown(KeyCode.B) && _btnBuy.gameObject.activeSelf)
        {
            OnBuy();
        }
        else if (Input.GetKeyDown(KeyCode.Return) && _btnConfirm.gameObject.activeSelf && _btnConfirm.interactable)
        {
            OnConfirm();
        }
        return true;
    }
}
