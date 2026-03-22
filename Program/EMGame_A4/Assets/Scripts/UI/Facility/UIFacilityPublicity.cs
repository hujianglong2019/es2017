using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using System.Collections.Generic;
using XL.Game.Language;
using System;

public class UIFacilityPublicity : UIFacilityInfoBase
{

    public RectTransform _tabInfo, _tabList;
    public Text _content;
    public Image[] _face;
    public Image[] _value;
    public Text[] _valueName;
    public UIMultilayerTag[] _tags;
    public UIMultilayerTag[] _faceTags;
    public Text _titleText;
    public Text _noMediaText;
    public Text _platformText;
    public Text _processText;
    public Text _weekText;
    public Text _strengText;
    public Text _feeText;
    public Text _week;
    public Text _sliderNum;
    public Text _cost;
    public Button _btnOK;
    public GameObject _selectMeidaItem;
    public UIFacilityProgress _process;
    public TextScript _myFunc;

    Dictionary<int, List<int>> _mediaEffect;
    List<int> _mediaID;

    protected override void Awake()
    {
        base.Awake();
        _btnOK.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickOK);
    }

    void OnClickOK()
    {
        if (GameManager.Instance._game.GetRoomLevel(EMRoomType.Media) > 0)
        {
            UIManager.Instance.Command(UIOperation.Show, UIModelName.UISetPublicity, UIManager.CanvasType.top);
        }
        else
        {
            UIManager.Instance.Command(UIOperation.Show,UIModelName.Dialog,UIManager.CanvasType.top, "", "STRINGS.UI.FACILITY.NEEDMEDIAROOM", UIDialogBtnStat.ok, null);
        }
    }

    public override void Close()
    {
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.UISetPublicity, UIManager.CanvasType.top);
    }

    public override void Show()
    {
        base.Show();
        //_facility.ResetCenter(_data.name, new string[2] { "word.baseinfo", "word.media" }, new RectTransform[2] { _tabInfo, _tabList }, new UnityAction[2] { ShowInfo, ShowList });
    }

    void ShowInfo()
    {
        //_tabInfo.gameObject.SetActive(true);
    }

    public override void Refresh()
    {
        base.Refresh();

        if (_level > 0)
        {
            _myFunc.ShowText("STRINGS.UI.FACILITY.MEDIAROOMEFFECT");
        }
        else
        {
            _myFunc.ShowText("-");
        }

        ShowList();
    }

    void ShowList()
    {
        EMMediaPublicityManager.SetMedaiData Media = GameManager.Instance._game._mediaPublicityManager.setData;
        _titleText.text = Language.Instance.GetText("STRINGS.UI.BUSINESS.CURRENTPUBLICITYPLAN");
        _platformText.text = Language.Instance.GetText("STRINGS.UI.BUSINESS.PLATFORM");
        _processText.text = Language.Instance.GetText("STRINGS.UI.BUSINESS.PUBLICITYPROGRESS");
        _content.text = Language.Instance.GetText("STRINGS.UI.BUSINESS.ATTITUDETOCLUB");
        _weekText.text = Language.Instance.GetText("STRINGS.UI.BUSINESS.PUBLICITYDURATION");
        _strengText.text = Language.Instance.GetText("STRINGS.UI.BUSINESS.PUBLICITYINTENSITY");
        _feeText.text = Language.Instance.GetText("STRINGS.UI.BUSINESS.COST");
        if (Media.mediaID != 0)
        {
            LuaManager.CfgMediaPublicity Data = LuaManager.Instance.GetPubulicityData(Media.mediaID);
            _selectMeidaItem.name = Media.mediaID.ToString();
            _btnOK.interactable = false;
            _selectMeidaItem.SetActive(true);
            _noMediaText.gameObject.SetActive(false);
            _selectMeidaItem.GetComponent<UIFacilityMediaItem>().Show(Media.mediaID);
            _process.gameObject.SetActive(true);
            _platformText.gameObject.SetActive(true);
            _process.Show((GameManager.Instance._game.CurrentDate - Media.startTime).Days, Media.week * 7);
            _week.text = GameManager.Instance._game._mediaPublicityManager.setData.week.ToString()+ Language.Instance.GetText("STRINGS.UI.BUSINESS.WEEK");
            _sliderNum.text = ((int)(GameManager.Instance._game._mediaPublicityManager.setData.strength*100)).ToString() + "%";
            _cost.text = Utility.GetMoneyWithSymbol(Convert.ToInt64(-Data.cost * GameManager.Instance._game._mediaPublicityManager.setData.week * GameManager.Instance._game._mediaPublicityManager.setData.strength), GameConst.CurrencyType());
        }
        else
        {
            _btnOK.interactable = true;
            _selectMeidaItem.SetActive(false);
            _noMediaText.gameObject.SetActive(true);
            _noMediaText.text = Language.Instance.GetText("STRINGS.UI.BUSINESS.HAVENOPLAN");
            _process.gameObject.SetActive(false);
            _platformText.gameObject.SetActive(false);
        }
            
        for (int i = 0; i < _value.Length; i++)
        {
            _valueName[i].text = Language.Instance.GetText("STRINGS.UI.BUSINESS." + ((EMMediaAudience)(i + 1)).ToString().ToUpper());
            int v = GameManager.Instance._game._mediaPublicityManager.GetImpression((EMMediaAudience)(i + 1));
            _value[i].GetComponent<RectTransform>().localScale = new Vector3(1, (float)v / 125, 1);

            LuaManager.CfgImpressionLevel level = LuaManager.Instance.GetImpressionLevelByValue(v);


            float x = _value[i].GetComponent<RectTransform>().localPosition.x + _value[i].GetComponent<RectTransform>().sizeDelta.x / 2;
            float y = _value[i].GetComponent<RectTransform>().localPosition.y + _value[i].GetComponent<RectTransform>().sizeDelta.y * _value[i].GetComponent<RectTransform>().localScale.y;
            _face[i].GetComponent<RectTransform>().localPosition = new Vector3(x, y, 0);

            if (level.impressionLevel < 3)
            {
                _face[i].sprite = ResourceManager.FindSprite("UI/Common", "face_3");
                _value[i].sprite = ResourceManager.FindSprite("UI/Common", "bg_title12");
                _valueName[i].GetComponent<RectTransform>().pivot = new Vector2(0.5f, 0);
                _valueName[i].GetComponent<RectTransform>().localPosition = Vector3.zero;
            }
            else if (level.impressionLevel < 6)
            {
                _face[i].sprite = ResourceManager.FindSprite("UI/Common", "face_2");
                _value[i].sprite = ResourceManager.FindSprite("UI/Common", "bg_title13");
                _valueName[i].GetComponent<RectTransform>().pivot = new Vector2(0.5f, 1);
                _valueName[i].GetComponent<RectTransform>().localPosition = Vector3.zero;
            }
            else
            {
                _face[i].sprite = ResourceManager.FindSprite("UI/Common", "face_1");
                _value[i].sprite = ResourceManager.FindSprite("UI/Common", "bg_title13");
                _valueName[i].GetComponent<RectTransform>().pivot = new Vector2(0.5f, 1);
                _valueName[i].GetComponent<RectTransform>().localPosition = Vector3.zero;
            }
            if (_tags[i] != null)
            {
                string desc = "";
                desc = Language.Instance.GetText(level.name) + "\n" + Language.Instance.GetText(LuaManager.Instance.GetCurrentLevelDescripetion(level.impressionLevel)[i]);
                _tags[i].hint[0] = desc;
            }

            if (_faceTags[i] != null)
            {
                string desc = "";
                desc = Language.Instance.GetText(level.name) + "\n" + Language.Instance.GetText(LuaManager.Instance.GetCurrentLevelDescripetion(level.impressionLevel)[i]);
                _faceTags[i].hint[0] = desc;
            }
        }
    }
}
