//using UnityEngine;
//using System;
//using UnityEngine.UI;
//using System.Collections;
//using System.Collections.Generic;
//using XL.Game.Language;

//public class UIEmailContentItemPublicity : UIEmailContentItem
//{
//    private EmailData.PublicityData _publicityData;
//    private EmailData _data;

//    public Text _content;
//    public Image[] _face;
//    public Image[] _value;
//    public Text[] _valueName;
//    public UIMultilayerTag[] _tags;
//    public UIMultilayerTag[] _faceTags;
//    public Dropdown _mediaName;
//    public Dropdown _mediaContent;
//    public Text _mediaResult;
//    public Text _resultValue;
//    public Button _btnOK;

//    Dictionary<int, List<int>> _mediaEffect;
//    List<int> _mediaID;

//    void Awake()
//    {
//        _btnOK.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickOK);
//        _mediaName.onValueChanged.AddListener(OnMediaValueChanged);
//        _mediaContent.onValueChanged.AddListener(OnContentValueChanged);
//    }

//    void OnClickOK()
//    {
//        int mediaId = _mediaID[_mediaName.value];
//        int contentId = _mediaEffect[mediaId][_mediaContent.value];

//        EMMediaPublicityManager.MediaPublicityData data = new EMMediaPublicityManager.MediaPublicityData();
//        data.mediaId = mediaId;
//        data.contentId = contentId;

//        data._promotionEndTime = GameManager.Instance._game.CurrentDate.AddDays(2);
//        GameManager.Instance._game._mediaPublicityManager._data.Add(data);

//        _publicityData.mediaId = _mediaName.value + 1;
//        _publicityData.mediaContentIndex = _mediaContent.value;

//        _data.Responed = true;

//        _btnOK.interactable = false;
//        _mediaName.interactable = false;
//        _mediaContent.interactable = false;
//    }

//    void OnMediaValueChanged(int value)
//    {
//        int mediaId = _mediaID[value];
//        //List<Dropdown.OptionData> options = new List<Dropdown.OptionData>();
//        //for (int i = 0; i < _mediaEffect[mediaId].Count; i++)
//        //{
//        //    int contentId = _mediaEffect[mediaId][i];
//        //    LuaManager.CfgMediaContent content = LuaManager.Instance.GetMediaContent(contentId);
//        //    string name = Language.Instance.GetText(content.name);
//        //    options.Add(new Dropdown.OptionData(name));
//        //}

//        //_mediaContent.ClearOptions();
//        //_mediaContent.AddOptions(options);
//        //_mediaContent.value = 0;
//        //OnContentValueChanged(0);
//    }

//    void OnContentValueChanged(int value)
//    {

//        int mediaId = _mediaID[_mediaName.value];
//        int contentId = _mediaEffect[mediaId][_mediaContent.value];

//        LuaManager.CfgMediaPublicityEffect effects = LuaManager.Instance.GetMediaPublicityEffect(mediaId, contentId);

//        string mediaName = "";
//        string mediaValue = "";
//        for (int i = 0; i < effects.profitMin.Length; i++)
//        {
//            int v = effects.profitMin[i];

//            LuaManager.CfgProfit profit = LuaManager.Instance.GetProfit(v);
//            if (v != 0)
//            {
//                mediaName += Language.Instance.GetText("word." + ((EMMediaAudience)(i + 1)).ToString().ToLower());
//                mediaName += "\n";
//                mediaValue += Language.Instance.GetText(profit.description);
//                mediaValue += "\n";
//            }
//        }

//        _mediaResult.text = mediaName;
//        _resultValue.text = mediaValue;
//    }

//    public override void ShowContent(UIEmailContent baseContent, params object[] argument)
//    {
//        base.ShowContent(baseContent, argument);

//        _data = argument[0] as EmailData;
//        _publicityData = _data.data as EmailData.PublicityData;
//        _content.text = Language.Instance.GetText(_data.content);

//        _mediaEffect = LuaManager.Instance.GetMediaEffect(GameManager.Instance._game._facilityLevel);
//        _mediaID = new List<int>();
//        foreach (var item in _mediaEffect)
//        {
//            _mediaID.Add(item.Key);
//        }

//        ShowValue();
//        ShowSelectMedia();

//        if (_data.Responed)
//        {
//            _btnOK.interactable = false;
//            _mediaName.interactable = false;
//            _mediaContent.interactable = false;

//            _mediaName.value = _publicityData.mediaId - 1;
//            _mediaContent.value = _publicityData.mediaContentIndex;
//        }
//        else
//        {
//            _btnOK.interactable = true;
//            _mediaName.interactable = true;
//            _mediaContent.interactable = true;
//        }
//    }

//    void ShowValue()
//    {
//        for (int i = 0; i < _value.Length; i++)
//        {
//            _valueName[i].text = Language.Instance.GetText("word." + ((EMMediaAudience)(i + 1)).ToString().ToLower());

//            int v = _publicityData._mediaImpression[i];
//            _value[i].GetComponent<RectTransform>().localScale = new Vector3(1, (float)v / 125, 1);

//            LuaManager.CfgImpressionLevel level = LuaManager.Instance.GetImpressionLevelByValue(v);


//            float x = _value[i].GetComponent<RectTransform>().localPosition.x + _value[i].GetComponent<RectTransform>().sizeDelta.x / 2;
//            float y = _value[i].GetComponent<RectTransform>().localPosition.y + _value[i].GetComponent<RectTransform>().sizeDelta.y * _value[i].GetComponent<RectTransform>().localScale.y;
//            _face[i].GetComponent<RectTransform>().localPosition = new Vector3(x, y, 0);

//            if (level.impressionLevel < 3)
//            {
//                _face[i].sprite = ResourceManager.FindSprite("UI/Common", "face_3");
//                _value[i].sprite = ResourceManager.FindSprite("UI/Common", "bg_title12");
//                _valueName[i].GetComponent<RectTransform>().pivot = new Vector2(0.5f, 0);
//                _valueName[i].GetComponent<RectTransform>().localPosition = Vector3.zero;
//            }
//            else if (level.impressionLevel < 6)
//            {
//                _face[i].sprite = ResourceManager.FindSprite("UI/Common", "face_2");
//                _value[i].sprite = ResourceManager.FindSprite("UI/Common", "bg_title13");
//                _valueName[i].GetComponent<RectTransform>().pivot = new Vector2(0.5f, 1);
//                _valueName[i].GetComponent<RectTransform>().localPosition = Vector3.zero;
//            }
//            else
//            {
//                _face[i].sprite = ResourceManager.FindSprite("UI/Common", "face_1");
//                _value[i].sprite = ResourceManager.FindSprite("UI/Common", "bg_title13");
//                _valueName[i].GetComponent<RectTransform>().pivot = new Vector2(0.5f, 1);
//                _valueName[i].GetComponent<RectTransform>().localPosition = Vector3.zero;
//            }
//            if (_tags[i] != null)
//            {
//                string desc = "";
//                desc = Language.Instance.GetText(level.name) + "\n" + Language.Instance.GetText(LuaManager.Instance.GetCurrentLevelDescripetion(level.impressionLevel)[i]);
//                _tags[i].hint[0] = desc;
//            }

//            if (_faceTags[i] != null)
//            {
//                string desc = "";
//                desc = Language.Instance.GetText(level.name) + "\n" + Language.Instance.GetText(LuaManager.Instance.GetCurrentLevelDescripetion(level.impressionLevel)[i]);
//                _faceTags[i].hint[0] = desc;
//            }
//        }
//    }

//    void ShowSelectMedia()
//    {

//        List<Dropdown.OptionData> options = new List<Dropdown.OptionData>();
//        for (int i = 0; i < _mediaID.Count; i++)
//        {
//            string nameLac = Language.Instance.GetText(LuaManager.Instance._mediaPublicity[_mediaID[i]].name);
//            options.Add(new Dropdown.OptionData(nameLac));
//        }

//        _mediaName.ClearOptions();
//        _mediaName.AddOptions(options);
//        _mediaName.value = 0;
//        OnMediaValueChanged(0);
//    }
//}
