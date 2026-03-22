using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using System;
using System.Collections.Generic;
using XL.Game.Language;

public class UIFacilityShowMedias : UIBase
{
    protected List<int> _mediaID;
    protected LuaManager.CfgMediaPublicity Data;

    public UIScrollView2 _MediaScroll;
    public Slider _strength;
    public Text _sliderNum;
    public Text _cost;
    public Button[] _weekBtn;
    public Button _configBtn;
    public Button _cancelBtn;
    public Text _planText;
    public Text _platformText;
    public Text _weekText;
    public Text _strengText;
    public Text _feeText;


    private int mediaId = 0;
    private GameObject lastSelectMedia;
    private int Week = 1;
    private float Strength = 0.05f;//后面strength*2  到达200%
    private long Cost;
    
    protected override void Awake()
    {
        base.Awake();
        _MediaScroll.Init(new UIScrollView2.ItemUpdateDeleget(OnMediaItem));
        _strength.onValueChanged.AddListener(SliderChange);

        _weekBtn[0].OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, delegate { OnClickOK(_weekBtn[0]); });
        _weekBtn[1].OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, delegate { OnClickOK(_weekBtn[1]); });
        _weekBtn[2].OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, delegate { OnClickOK(_weekBtn[2]); });
        _configBtn.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnConfig);
        _cancelBtn.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, Cancel);
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);
        ShowList();
    }

    public void ShowList()
    {
        _mediaID = new List<int>();
        foreach (var item in LuaManager.Instance._mediaPublicity)
        {
            //if(GameManager.Instance._game.GetRoomLevel(EMRoomType.Media) >= item.Value.lockLevel)
                _mediaID.Add(item.Key);
        }
        if (_mediaID.Count > 0)
        {
            int a = Mathf.FloorToInt(_mediaID.Count / 5);
            if (_mediaID.Count % 5 > 0)
                a += 1;
            _MediaScroll.Reload(a);
        }
        for (int i = 0; i < 3; i++)
        {
            _weekBtn[i].transform.GetChild(0).GetComponent<Text>().text = (i+1) + Language.Instance.GetText("STRINGS.UI.BUSINESS.WEEK");
        }
        _planText.text = Language.Instance.GetText("STRINGS.UI.BUSINESS.CURRENTPUBLICITYPLAN");
        _platformText.text = Language.Instance.GetText("STRINGS.UI.BUSINESS.SELECTPLATFORM");
        _weekText.text = Language.Instance.GetText("STRINGS.UI.BUSINESS.PUBLICITYDURATION");
        _strengText.text = Language.Instance.GetText("STRINGS.UI.BUSINESS.PUBLICITYINTENSITY");
        _feeText.text = Language.Instance.GetText("STRINGS.UI.BUSINESS.COST");
        _configBtn.interactable = false;
        for (int i = 0; i < _weekBtn.Length; i++)
        {
            _weekBtn[i].interactable = true;
        }
        _weekBtn[0].interactable = false;
        _sliderNum.text = "10%";
        _strength.value = 0.05f;
        _cost.text = "0";
        mediaId = 0;
        Week = 1;
        Strength = 0.1f;
    }

    bool OnMediaItem(bool init, int index, GameObject item)
    {
        if (init)
            return false;
        int a = Mathf.FloorToInt(_mediaID.Count / 5);
        if (_mediaID.Count % 5 > 0)
            a += 1;

        if (index >= a)
            return false;

        item.gameObject.name = index.ToString();

        if (index == 0)
        {
            for (int i = 0; i < 5; i++)
            {
                if (i < _mediaID.Count)
                {
                    Transform myItem = item.transform.GetChild(i);
                    myItem.gameObject.SetActive(true);
                    myItem.name = _mediaID[i].ToString();
                    myItem.GetComponent<UIFacilityMediaItem>().Show(_mediaID[i]);
                    myItem.GetComponent<Button>().onClick.RemoveAllListeners();
                    myItem.GetComponent<Button>().OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, delegate {
                        OnclickMedia(myItem.gameObject);
                    });
                }
            }
        }
        else
        {
            int startIndex = 5 * index;
            int thisCount = _mediaID.Count - 5 * index;
            for (int i = startIndex; i < _mediaID.Count; i++)
            {
                Transform myItem = item.transform.GetChild(i - startIndex);
                myItem.gameObject.SetActive(true);
                myItem.name = _mediaID[i].ToString();
                myItem.GetComponent<UIFacilityMediaItem>().Show(_mediaID[i]);
                myItem.GetComponent<Button>().onClick.RemoveAllListeners();
                myItem.GetComponent<Button>().OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, delegate { OnclickMedia(myItem.gameObject); });
            }
        }
        return true;
    }

    void OnclickMedia(GameObject go)
    {
        mediaId = int.Parse(go.gameObject.name);
        _strength.interactable = true;
        Data = LuaManager.Instance.GetPubulicityData(mediaId);
        if (lastSelectMedia != null)
            lastSelectMedia.transform.Find("select").gameObject.SetActive(false);
        go.transform.Find("select").gameObject.SetActive(true);
        lastSelectMedia = go;
        _cost.text = Utility.GetMoneyWithSymbol(-Convert.ToInt64(Data.cost * Week * Strength), GameConst.CurrencyType());
        if (GameManager.Instance._game._finance.TotalMoney <= Convert.ToInt64(Data.cost * Week * Strength))
            _configBtn.interactable = false;
        else
            _configBtn.interactable = true;
    }

    void SliderChange(float value)
    {
        if (mediaId <= 0)
        {
            _strength.interactable = false;
            return;
        }

        if (value < 0.05f)
            value = 0.05f;
        Strength = value*2;
        _sliderNum.text = ((int)(Strength*100)).ToString()+"%";
        _cost.text = Utility.GetMoneyWithSymbol(-Convert.ToInt64(Data.cost * Week * Strength),GameConst.CurrencyType());
        if (GameManager.Instance._game._finance.TotalMoney <= Convert.ToInt64(Data.cost * Week * Strength))
            _configBtn.interactable = false;
        else
            _configBtn.interactable = true;
    }

    void OnClickOK(Button go)
    {
        if (mediaId <= 0)
            return;
        for (int i = 0; i < _weekBtn.Length; i++)
        {
            _weekBtn[i].interactable = true;
            _weekBtn[i].name = (i + 1).ToString();
        }
        go.interactable = false;
        Week = int.Parse(go.name);
        _cost.text = Utility.GetMoneyWithSymbol(-Convert.ToInt64(Data.cost * Week * Strength), GameConst.CurrencyType());
        if (GameManager.Instance._game._finance.TotalMoney <= Convert.ToInt64(Data.cost * Week * Strength))
            _configBtn.interactable = false;
        else
            _configBtn.interactable = true;
    }

    void OnConfig()
    {
        if (mediaId <= 0)
            Cancel();

        Cost = Convert.ToInt64(Data.cost * Week * Strength);

        TransactionItem act = new TransactionItem();
        act.title = Language.Instance.GetText("STRINGS.UI.BUSINESS.CURRENTPUBLICITYCOST");
        act.cost = -Cost;
        UIManager.Instance.Command(UIOperation.Show, UIModelName.FinanceExpense, UIManager.CanvasType.top, act,new UIFinanceExpense.UIFinanceExpenseCallBack(CostCallBack));
    }

    void CostCallBack(UIDialogBtnStat stat)
    {
        if (stat == UIDialogBtnStat.ok)
        {
            GameManager.Instance._game._mediaPublicityManager.setData.mediaID = mediaId;
            GameManager.Instance._game._mediaPublicityManager.setData.startTime = GameManager.Instance._game.CurrentDate;
            GameManager.Instance._game._mediaPublicityManager.setData.endTime = GameManager.Instance._game.CurrentDate.AddDays(Week * 7 - 1);
            GameManager.Instance._game._mediaPublicityManager.setData.week = Week;
            GameManager.Instance._game._mediaPublicityManager.setData.strength = Strength;
            GameManager.Instance._game._finance.Expense(GameManager.Instance._game.CurrentDate, "STRINGS.UI.BUSINESS.PUBLICITY", -Cost, TransactionItem.ExpensesType.MediaCosts);//如有多个代言，金钱一起结算
            (UIManager.Instance.GetUI(UIModelName.Business, UIManager.CanvasType.normal) as UIBusiness)._publicity.Show();
            Cancel();

        }
    }

    void Cancel()
    {
        UIManager.Instance.Command(UIOperation.Hide, this._modleName, this._canvasType);
    }
}
