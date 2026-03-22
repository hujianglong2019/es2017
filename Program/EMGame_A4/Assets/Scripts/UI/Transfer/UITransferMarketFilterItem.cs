using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using System.Collections;
using XL.Game.Language;
using System.Collections.Generic;
using System;
using System.Linq;

public enum FilterType
{
    Attribute,
    Age,//年龄
    Nationality,//国籍
    Position,//位置
    PlayerValue,//身价
    League,//联赛
    ContractStatus, //合同状态
#if UNITY_EDITOR
    PlayerName,
    PlayerId
#endif
}

public enum FilterAttributeType
{
    IsAtLeast,
    IsAtMost,
    IsBetween,
    IsNotBetween,
}

public enum FilterNumberType
{
    IsAtLeast,
    IsAtMost,
    IsBetween,
    IsNotBetween,
    Is,
    IsNot,
}

public enum FilteIsNotType
{
    Is,
    IsNot
}

public enum FilterStringType
{
    Is,
    Contains,
    StartsWith,
    EndsWith,
}

[Serializable]
public class MarketFilterData
{
    public int index;
    public bool bSelected;
    public int operationAndOr;//0and 1or
    public FilterType filterType;
    public int attribute;
    public int filterOperateType;
    public List<string> parameterList;
 

    public MarketFilterData(FilterType type)
    {
        filterType = type;
        bSelected = true;
        parameterList = new List<string>();
    }
}

public class UITransferMarketFilterItem : MonoBehaviour
{
    public Toggle _bSelect;
    public UnityAction OnSelect;

    public Dropdown _andOr;
    public Button _bMoveUp;
    public Button _bMoveDown;
    public UnityAction<int, int> OnMoveDownUp;

    public Dropdown _filterType;
    public Dropdown _filterOperate;
    public Button _delete;
    public UnityAction OnDelete;

    public Dropdown _stringDropdown1;
    public Dropdown _stringDropdown2;

    public InputField _contentInputField;
    public InputField _contentInputField2;

    protected MarketFilterData _data;
    protected int _index;

    void Awake()
    {
        _bSelect.onValueChanged.AddListener(OnSelectChanged);
        _delete.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickDelete);
        _bMoveUp.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickMoveUp);
        _bMoveDown.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickMoveDown);
        _filterType.onValueChanged.AddListener(OnFilterTypeChanged);
        _filterOperate.onValueChanged.AddListener(OnFilterOperateChanged);

        List<Dropdown.OptionData> options = new List<Dropdown.OptionData>();
        Dropdown.OptionData and = new Dropdown.OptionData(Language.Instance.GetText("STRINGS.UI.TRANSFER.TRANSFER_MARKET.OPERATE_AND"));
        options.Add(and);
        Dropdown.OptionData or = new Dropdown.OptionData(Language.Instance.GetText("STRINGS.UI.TRANSFER.TRANSFER_MARKET.OPERATE_OR"));
        options.Add(or);
        _andOr.ClearOptions();
        _andOr.AddOptions(options);
        _andOr.onValueChanged.AddListener(OnAndOrChanged);

        _contentInputField.onValueChanged.AddListener(OnInputField1ValueChanged);
        _contentInputField2.onValueChanged.AddListener(OnInputField2ValueChanged);

    }

    void OnInputField1ValueChanged(string text)
    {
        if (_data.filterType == FilterType.Attribute || _data.filterType == FilterType.Age)
        {
            int v;
            if(int.TryParse(text, out v))
            {
                if(v>100)
                {
                    v = 100;
                }
                else if(v < 1)
                {
                    v = 1;
                }

                if(_data.filterOperateType == (int)FilterAttributeType.IsAtMost)
                {
                    _data.parameterList[1] = v.ToString();
                    _contentInputField.text = _data.parameterList[1].ToString();
                }
                else
                {
                    _data.parameterList[0] = v.ToString();
                    _contentInputField.text = _data.parameterList[0].ToString();
                }
               
            }
            else
            {
                if (_data.filterOperateType == (int)FilterAttributeType.IsAtMost)
                {
                    _contentInputField.text = _data.parameterList[1].ToString();
                }
                else
                {
                    _contentInputField.text = _data.parameterList[0].ToString();
                }
                
            }
        }
        else if (_data.filterType == FilterType.PlayerValue )
        {
            long v;
            //text = text.Substring(1);
            //text = text.Replace(",","");
            if (long.TryParse(text, out v))
            {
                if (v < 0)
                {
                    v = 0;
                }

                if (_data.filterOperateType == (int)FilterAttributeType.IsAtMost)
                {
                    _data.parameterList[1] = v.ToString();
                    //_contentInputField.text = Utility.GetMoneyWithSymbol(v, GameConst.CurrencyType(), false);
                }
                else
                {
                    _data.parameterList[0] = v.ToString();
                    //_contentInputField.text = Utility.GetMoneyWithSymbol(v, GameConst.CurrencyType(), false);
                }

            }
            else
            {
                _contentInputField.text = "0";
                Debug.LogError("Invalid input. Number required.");
            }
        }
#if UNITY_EDITOR
        else if (_data.filterType == FilterType.PlayerName || _data.filterType == FilterType.PlayerId)
        {
            _data.parameterList[0] = text;
            _contentInputField.text = text;
        }
#endif
    }

    void OnInputField2ValueChanged(string text)
    {
        if (_data.filterType == FilterType.Attribute || _data.filterType == FilterType.Age)
        {
            int v;
            if (int.TryParse(text, out v))
            {
                if (v > 100)
                {
                    v = 100;
                }
                else if (v < 1)
                {
                    v = 1;
                }
                _data.parameterList[1] = v.ToString();
                _contentInputField2.text = _data.parameterList[1].ToString();
            }
            else
            {
                _contentInputField2.text = _data.parameterList[1].ToString();
            }
        }
        else if(_data.filterType == FilterType.PlayerValue)
        {
            long v;
            if (long.TryParse(text, out v))
            {
                if (v < 0)
                {
                    v = 0;
                }

                _data.parameterList[1] = v.ToString();
                //_contentInputField.text = Utility.GetMoneyWithSymbol(v, GameConst.CurrencyType(), false);
            }
            else
            {
                _contentInputField.text = "0";
                Debug.LogError("Invalid input. Number required.");
            }
        }
    }

    void OnAndOrChanged(int value)
    {
        _data.operationAndOr = value;
    }

    void OnSelectChanged(bool value)
    {
        _data.bSelected = value;

        if (value)
        {
            _andOr.interactable = true;
            _filterType.interactable = true;
            _filterOperate.interactable = true;
            _stringDropdown1.interactable = true;
            _stringDropdown2.interactable = true;
            _contentInputField.interactable = true;
            _contentInputField2.interactable = true;
        }
        else
        {
            _andOr.interactable = false;
            _filterType.interactable = false;
            _filterOperate.interactable = false;
            _stringDropdown1.interactable = false;
            _stringDropdown2.interactable = false;
            _contentInputField.interactable = false;
            _contentInputField2.interactable = false;
        }

        if (OnSelect != null)
            OnSelect();
    }

    void OnFilterTypeChanged(int index)
    {
        if(_data.filterType== FilterType.Attribute)
        {
            _data.attribute = index + 1;
         
            List<Dropdown.OptionData> options = new List<Dropdown.OptionData>();
            foreach (string s in Enum.GetNames(typeof(FilterAttributeType)))
            {
                options.Add(new Dropdown.OptionData(Language.Instance.GetText("STRINGS.UI.TRANSFER.TRANSFER_MARKET.FILTERATTRIBUTETYPE_" + s.ToUpper())));
            }
            _filterOperate.ClearOptions();
            _filterOperate.AddOptions(options);
            _filterOperate.value = _data.filterOperateType;
            OnFilterOperateChanged(_filterOperate.value);
        }
        else
        {
            FilterType type = (FilterType)(index+1);

            if (_data.filterType != type)
            {
                _data.filterOperateType = 0;
                _data.parameterList = new List<string>();
            }

            _data.filterType = type;

            if (type == FilterType.Age)
            {
                List<Dropdown.OptionData> options = new List<Dropdown.OptionData>();
                foreach (string s in Enum.GetNames(typeof(FilterNumberType)))
                {
                    options.Add(new Dropdown.OptionData(Language.Instance.GetText("STRINGS.UI.TRANSFER.TRANSFER_MARKET.FILTERNUMBERTYPE_" + s.ToUpper())));
                }
                _filterOperate.ClearOptions();
                _filterOperate.AddOptions(options);
                _filterOperate.value = _data.filterOperateType;
                OnFilterOperateChanged(_filterOperate.value);

            }
            else if(type == FilterType.PlayerValue)
            {
                List<Dropdown.OptionData> options = new List<Dropdown.OptionData>();
                foreach (string s in Enum.GetNames(typeof(FilterAttributeType)))
                {
                    options.Add(new Dropdown.OptionData(Language.Instance.GetText("STRINGS.UI.TRANSFER.TRANSFER_MARKET.FILTERATTRIBUTETYPE_" + s.ToUpper())));
                }
                _filterOperate.ClearOptions();
                _filterOperate.AddOptions(options);
                _filterOperate.value = _data.filterOperateType;
                OnFilterOperateChanged(_filterOperate.value);
            }
            else if (type == FilterType.Nationality || type == FilterType.Position || type == FilterType.League || type == FilterType.ContractStatus)
            {
                List<Dropdown.OptionData> options = new List<Dropdown.OptionData>();

                foreach (string s in Enum.GetNames(typeof(FilteIsNotType)))
                {
                    options.Add(new Dropdown.OptionData(Language.Instance.GetText("STRINGS.UI.TRANSFER.TRANSFER_MARKET.FILTEISNOTTYPE_" + s.ToUpper())));
                }
                _filterOperate.ClearOptions();
                _filterOperate.AddOptions(options);
                _filterOperate.value = _data.filterOperateType;
                OnFilterOperateChanged(_filterOperate.value);
            }

#if UNITY_EDITOR
            else if ( type == FilterType.PlayerName || type == FilterType.PlayerId)
            {
                List<Dropdown.OptionData> options = new List<Dropdown.OptionData>();

                foreach (string s in Enum.GetNames(typeof(FilteIsNotType)))
                {
                    options.Add(new Dropdown.OptionData(Language.Instance.GetText("STRINGS.UI.TRANSFER.TRANSFER_MARKET.FILTEISNOTTYPE_" + s.ToUpper())));
                }
                _filterOperate.ClearOptions();
                _filterOperate.AddOptions(options);
                _filterOperate.value = _data.filterOperateType;
                OnFilterOperateChanged(_filterOperate.value);
            }
#endif
        }

    }

    void OnFilterOperateChanged(int index)
    {
        _data.filterOperateType = index;

#region Age
        if (_data.filterType == FilterType.Age)
        {
            FilterNumberType operateType = (FilterNumberType)index;
 
            if (operateType == FilterNumberType.Is || operateType == FilterNumberType.IsNot || operateType == FilterNumberType.IsAtMost || operateType == FilterNumberType.IsAtLeast)
            {
                _contentInputField.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 0);

                if (_data.parameterList.Count == 0)
                {
                    _data.parameterList.Add("20");
                    _data.parameterList.Add("30");
                }
 
                if (operateType == FilterNumberType.IsAtMost)
                    _contentInputField.text = _data.parameterList[1].ToString();
                else _contentInputField.text = _data.parameterList[0].ToString();

                float w = _contentInputField.transform.parent.GetComponent<RectTransform>().rect.width;
                _contentInputField.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 0);
                _contentInputField.GetComponent<RectTransform>().sizeDelta = new Vector2(w, 28);

                _stringDropdown1.gameObject.SetActive(false);
                _stringDropdown2.gameObject.SetActive(false);
                _contentInputField2.gameObject.SetActive(false);
                _contentInputField.gameObject.SetActive(true);
            }
            else if (operateType == FilterNumberType.IsBetween || operateType == FilterNumberType.IsNotBetween)
            {
                if (_data.parameterList.Count == 0)
                {
                    _data.parameterList.Add("20");
                    _data.parameterList.Add("30");
                }

                float w =  _contentInputField.transform.parent.GetComponent<RectTransform>().rect.width;
                _contentInputField.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 0);
                _contentInputField.GetComponent<RectTransform>().sizeDelta = new Vector2(w / 2 - 10, 28);
                _contentInputField.text = _data.parameterList[0].ToString();

                _contentInputField2.GetComponent<RectTransform>().anchoredPosition = new Vector2(w / 2 + 10, 0);
                _contentInputField2.GetComponent<RectTransform>().sizeDelta = new Vector2(w / 2 - 10, 28);
                _contentInputField2.text = _data.parameterList[1].ToString();

                _stringDropdown1.gameObject.SetActive(false);
                _stringDropdown2.gameObject.SetActive(false);
                _contentInputField.gameObject.SetActive(true);
                _contentInputField2.gameObject.SetActive(true);
            }
        }
#endregion

#region Nationality
        else if (_data.filterType == FilterType.Nationality)
        {
            List<Dropdown.OptionData> options = new List<Dropdown.OptionData>();
            List<EMNation> nations = LuaManager.Instance._nations;
            for (int i=0;i< nations.Count; i++)
            {
                LuaManager.CfgNationData nation = LuaManager.Instance.GetNationData(nations[i]);
                options.Add(new Dropdown.OptionData(nation.name));
            }

            _stringDropdown1.ClearOptions();
            _stringDropdown1.AddOptions(options);

            if (_data.parameterList.Count == 0)
            {
                _data.parameterList.Add("0");
                _data.parameterList.Add("0");
            }

            int nationIndex = int.Parse(_data.parameterList[0]);
            int regionIndex = int.Parse(_data.parameterList[1]);

            float w = _contentInputField.transform.parent.GetComponent<RectTransform>().rect.width;
            _stringDropdown1.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 0);
            _stringDropdown1.GetComponent<RectTransform>().sizeDelta = new Vector2(w, 28);
            _stringDropdown1.gameObject.SetActive(true);
            _stringDropdown1.onValueChanged.RemoveAllListeners();
            _stringDropdown1.onValueChanged.AddListener(OnStringDropdown1Changed);
            _stringDropdown1.value = nationIndex;
            OnStringDropdown1Changed(_stringDropdown1.value);

            _stringDropdown2.gameObject.SetActive(false);
            //_stringDropdown2.GetComponent<RectTransform>().anchoredPosition = new Vector2(w / 2 + 10, 0);
            //_stringDropdown2.GetComponent<RectTransform>().sizeDelta = new Vector2(w / 2-10, 28);
            //_stringDropdown2.gameObject.SetActive(true);
            //_stringDropdown2.onValueChanged.RemoveAllListeners();
            //_stringDropdown2.onValueChanged.AddListener(OnStringDropdown2Changed);

            _contentInputField.gameObject.SetActive(false);
            _contentInputField2.gameObject.SetActive(false);
        }
#endregion

#region Position
        else if (_data.filterType == FilterType.Position)
        {
            List<Dropdown.OptionData> options = new List<Dropdown.OptionData>();

            if(GameManager.Instance._game.GetPlayerTeam()._data.game == EMGameType.FPS)
            {
                foreach (string s in Enum.GetNames(typeof(EMGamePositionFPS)))
                {
                    string name = Language.Instance.GetText("STRINGS.CONFIG.POSITION_FPS." + s.ToUpper());
                    options.Add(new Dropdown.OptionData(name));
                }
            }
            else
            {
                foreach (string s in Enum.GetNames(typeof(EMGamePositionMoba)))
                {
                    string name = Language.Instance.GetText("STRINGS.CONFIG.POSITION_MOBA." + s.ToUpper());
                    options.Add(new Dropdown.OptionData(name));
                }
            }

            if (_data.parameterList.Count == 0)
            {
                _data.parameterList.Add("0");
            }

            int positionIndex = int.Parse(_data.parameterList[0]);

            _stringDropdown1.ClearOptions();
            _stringDropdown1.AddOptions(options);
            _stringDropdown1.value = positionIndex;


            float w = _contentInputField.transform.parent.GetComponent<RectTransform>().rect.width;
            _stringDropdown1.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 0);
            _stringDropdown1.GetComponent<RectTransform>().sizeDelta = new Vector2(w, 28);
            _stringDropdown1.gameObject.SetActive(true);
            _stringDropdown1.onValueChanged.RemoveAllListeners();
            _stringDropdown1.onValueChanged.AddListener(OnStringDropdown1Changed);

            _stringDropdown2.gameObject.SetActive(false);
            _contentInputField.gameObject.SetActive(false);
            _contentInputField2.gameObject.SetActive(false);
        }
#endregion

#region League
        else if (_data.filterType == FilterType.League)
        {
            List<Dropdown.OptionData> options = new List<Dropdown.OptionData>();

            if (GameManager.Instance._game.GetPlayerTeam()._data.game == EMGameType.FPS)
            {
                var cps =  GameManager.Instance._game._competition.Where(n => n.Value.Const.type == EMCompetitionType.FPSLEAGUE);
                foreach(var p in cps)
                {
                    options.Add(new Dropdown.OptionData(Language.Instance.GetText( p.Value.Const.name)));
                }
            }
            else
            {
                var cps = GameManager.Instance._game._competition.Where(n => n.Value.Const.type == EMCompetitionType.MOBALEAGUE);
                foreach (var p in cps)
                {
                    options.Add(new Dropdown.OptionData(Language.Instance.GetText(p.Value.Const.name)));
                }
            }

            if (_data.parameterList.Count == 0)
            {
                _data.parameterList.Add(options[0].text);
            }

            string name = _data.parameterList[0];
            int nameIndex = 0;
            for (int i=0; i< options.Count;i++)
            {
                if (options[i].text == name)
                {
                    nameIndex = i;
                    break;
                }
            }

            _stringDropdown1.ClearOptions();
            _stringDropdown1.AddOptions(options);
            _stringDropdown1.value = nameIndex;

            float w = _contentInputField.transform.parent.GetComponent<RectTransform>().rect.width;
            _stringDropdown1.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 0);
            _stringDropdown1.GetComponent<RectTransform>().sizeDelta = new Vector2(w , 28);
            _stringDropdown1.gameObject.SetActive(true);
            _stringDropdown1.onValueChanged.RemoveAllListeners();
            _stringDropdown1.onValueChanged.AddListener(OnStringDropdown1Changed);

            _stringDropdown2.gameObject.SetActive(false);
            _contentInputField.gameObject.SetActive(false);
            _contentInputField2.gameObject.SetActive(false);
        }
#endregion

#region Value
        else if (_data.filterType == FilterType.PlayerValue)
        {
            FilterAttributeType operateType = (FilterAttributeType)index;

            if (operateType == FilterAttributeType.IsAtMost || operateType == FilterAttributeType.IsAtLeast)
            {
                _contentInputField.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 0);

                if (_data.parameterList.Count == 0)
                {
                    _data.parameterList.Add("1000");
                    _data.parameterList.Add("10000");
                }

                if (operateType == FilterAttributeType.IsAtMost)
                    _contentInputField.text = _data.parameterList[1];
                else _contentInputField.text = _data.parameterList[0];

                float w = _contentInputField.transform.parent.GetComponent<RectTransform>().rect.width;
                _contentInputField.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 0);
                _contentInputField.GetComponent<RectTransform>().sizeDelta = new Vector2(w, 28);

                _stringDropdown1.gameObject.SetActive(false);
                _stringDropdown2.gameObject.SetActive(false);
                _contentInputField2.gameObject.SetActive(false);
                _contentInputField.gameObject.SetActive(true);
            }
            else if (operateType == FilterAttributeType.IsBetween || operateType == FilterAttributeType.IsNotBetween)
            {
                if (_data.parameterList.Count == 0)
                {
                    _data.parameterList.Add("1000");
                    _data.parameterList.Add("10000");
                }

                float w = _contentInputField.transform.parent.GetComponent<RectTransform>().rect.width;
                _contentInputField.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 0);
                _contentInputField.GetComponent<RectTransform>().sizeDelta = new Vector2(w / 2- 10, 28);
                _contentInputField.text = _data.parameterList[0];

                _contentInputField2.GetComponent<RectTransform>().anchoredPosition = new Vector2(w / 2 + 10, 0);
                _contentInputField2.GetComponent<RectTransform>().sizeDelta = new Vector2(w / 2- 10, 28);
                _contentInputField2.text = _data.parameterList[1];

                _stringDropdown1.gameObject.SetActive(false);
                _stringDropdown2.gameObject.SetActive(false);
                _contentInputField.gameObject.SetActive(true);
                _contentInputField2.gameObject.SetActive(true);
            }
        }
#endregion

#region Contract Status
        else if (_data.filterType == FilterType.ContractStatus)
        {
            List<Dropdown.OptionData> options = new List<Dropdown.OptionData>();

            foreach (string s in Enum.GetNames(typeof(ContractStatus)))
            {
                if(!s.Equals("Traded") && !s.Equals("Retired") && !s.Equals("WillRetire"))
                    options.Add(new Dropdown.OptionData(Language.Instance.GetText("STRINGS.UI.TRANSFER.CONTRACTSTATUS." + s.ToUpper())));
            }

            if (_data.parameterList.Count == 0)
            {
                _data.parameterList.Add("0");
            }

            int statusIndex = int.Parse(_data.parameterList[0]);

            _stringDropdown1.ClearOptions();
            _stringDropdown1.AddOptions(options);
            _stringDropdown1.value = statusIndex;


            float w = _contentInputField.transform.parent.GetComponent<RectTransform>().rect.width;
            _stringDropdown1.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 0);
            _stringDropdown1.GetComponent<RectTransform>().sizeDelta = new Vector2(w, 28);
            _stringDropdown1.gameObject.SetActive(true);
            _stringDropdown1.onValueChanged.RemoveAllListeners();
            _stringDropdown1.onValueChanged.AddListener(OnStringDropdown1Changed);

            _stringDropdown2.gameObject.SetActive(false);
            _contentInputField.gameObject.SetActive(false);
            _contentInputField2.gameObject.SetActive(false);
        }
#endregion

#region Attribute
        else if (_data.filterType == FilterType.Attribute)
        {
            FilterAttributeType operateType = (FilterAttributeType)index;

            if (operateType == FilterAttributeType.IsAtMost || operateType == FilterAttributeType.IsAtLeast)
            {
                _contentInputField.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 0);

                if (_data.parameterList.Count == 0)
                {
                    _data.parameterList.Add("20");
                    _data.parameterList.Add("30");
                }
 
                if(operateType == FilterAttributeType.IsAtMost)
                    _contentInputField.text = _data.parameterList[1].ToString();
                else _contentInputField.text = _data.parameterList[0].ToString();

                float w = _contentInputField.transform.parent.GetComponent<RectTransform>().rect.width;
                _contentInputField.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 0);
                _contentInputField.GetComponent<RectTransform>().sizeDelta = new Vector2(w, 28);

                _stringDropdown1.gameObject.SetActive(false);
                _stringDropdown2.gameObject.SetActive(false);
                _contentInputField2.gameObject.SetActive(false);
                _contentInputField.gameObject.SetActive(true);
            }
            else if (operateType == FilterAttributeType.IsBetween || operateType == FilterAttributeType.IsNotBetween)
            {
                if (_data.parameterList.Count == 0)
                {
                    _data.parameterList.Add("20");
                    _data.parameterList.Add("30");
                }

                float w = _contentInputField.transform.parent.GetComponent<RectTransform>().rect.width;
                _contentInputField.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 0);
                _contentInputField.GetComponent<RectTransform>().sizeDelta = new Vector2(w / 2-10, 28);
                _contentInputField.text = _data.parameterList[0].ToString();

                _contentInputField2.GetComponent<RectTransform>().anchoredPosition = new Vector2(w / 2 + 10, 0);
                _contentInputField2.GetComponent<RectTransform>().sizeDelta = new Vector2(w / 2-10, 28);
                _contentInputField2.text = _data.parameterList[1].ToString();

                _stringDropdown1.gameObject.SetActive(false);
                _stringDropdown2.gameObject.SetActive(false);
                _contentInputField.gameObject.SetActive(true);
                _contentInputField2.gameObject.SetActive(true);
            }
        }
        #endregion

        #region PlayerName PlayerID

#if UNITY_EDITOR
        else if (_data.filterType == FilterType.PlayerName || _data.filterType == FilterType.PlayerId)
        {
            FilteIsNotType operateType = (FilteIsNotType)index;

            if (_data.parameterList.Count == 0)
            {
                _data.parameterList.Add("");
            }

            if (operateType == FilteIsNotType.Is || operateType == FilteIsNotType.IsNot)
            {
                float w = _contentInputField.transform.parent.GetComponent<RectTransform>().rect.width;
                _contentInputField.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 0);
                _contentInputField.GetComponent<RectTransform>().sizeDelta = new Vector2(w, 28);

                _stringDropdown1.gameObject.SetActive(false);
                _stringDropdown2.gameObject.SetActive(false);
                _contentInputField2.gameObject.SetActive(false);
                _contentInputField.gameObject.SetActive(true);
            }
        }
#endif
    #endregion
    }

    void OnStringDropdown1Changed(int value)
    {
        if (_data.filterType == FilterType.Nationality)
        {
            _data.parameterList[0] = value.ToString();

            int regionIndex = int.Parse(_data.parameterList[1]);

            List<Dropdown.OptionData> options = new List<Dropdown.OptionData>();

            EMNation na = LuaManager.Instance._nations[value];
            LuaManager.CfgNationData data = LuaManager.Instance.GetNationData(na);
            string[] regions = data.region.Split(',');

            options.Add(new Dropdown.OptionData(Language.Instance.GetText("STRINGS.UI.TRANSFER.TRANSFER_MARKET.UNLIMITED")));
            for (int i = 0; i < regions.Length; i++)
            {
                options.Add(new Dropdown.OptionData(regions[i]));
            }
            _stringDropdown2.ClearOptions();
            _stringDropdown2.AddOptions(options);
            _stringDropdown2.value = regionIndex;
            OnStringDropdown2Changed(_stringDropdown2.value);
        }
        else if(_data.filterType == FilterType.Position)
        {
            _data.parameterList[0] = value.ToString();
        }
        else if(_data.filterType == FilterType.League)
        {
            _data.parameterList[0] = _stringDropdown1.options[value].text;
        }
        else if (_data.filterType == FilterType.League)
        {
            _data.parameterList[0] = value.ToString();
        }
        else if(_data.filterType == FilterType.ContractStatus)
        {
            _data.parameterList[0] = value.ToString();
        }
    }

    void OnStringDropdown2Changed(int value)
    {
        if(_data.filterType == FilterType.Nationality)
        {
            _data.parameterList[1] = value.ToString();
        }
    }

    void OnClickMoveUp()
    {
        if (OnMoveDownUp != null)
            OnMoveDownUp(_index, _index-1);
    }

    void OnClickMoveDown()
    {
        if (OnMoveDownUp != null)
            OnMoveDownUp(_index, _index+1);
    }

    void OnClickDelete()
    {
        GameManager.Instance._game._transferManager._filterDataList.Remove(_data);

        if (OnDelete!=null)
            OnDelete();
    }

    public void Show(int index,MarketFilterData filterData)
    {
        _index = index;
        _data = filterData;
        OnSelect = null;

        //select
        _bSelect.isOn = _data.bSelected;
        OnSelectChanged(_bSelect.isOn);

#region And Or MoveDown MoveUp

        _andOr.value = _data.operationAndOr;

        _andOr.gameObject.SetActive(true);

        //前面的都为 bSelected == false，则当前canAndOr = false;
        bool canAndOr = false;
        if (_data.bSelected)
        {
            for (int i = 0; i < _index; i++)
            {
                if (GameManager.Instance._game._transferManager._filterDataList[i].bSelected)
                {
                    canAndOr = true;
                    break;
                }
            }
        }

        if (_index == 0)
        {
            _bMoveUp.interactable = false;
            _bMoveDown.interactable = true;

            _andOr.gameObject.SetActive(false);
        }
        else
        {
            _bMoveUp.interactable = true;
            _bMoveDown.interactable = true;

            if (canAndOr)
                _andOr.interactable = true;
            else _andOr.interactable = false;
        }


        if (_index == GameManager.Instance._game._transferManager._filterDataList.Count - 1)
            _bMoveDown.interactable = false;

#endregion

#region Filter  Type
        List<Dropdown.OptionData> options = new List<Dropdown.OptionData>();

        if (_data.filterType== FilterType.Attribute)
        {
            if (GameManager.Instance._game.GetPlayerTeam()._data.game == EMGameType.FPS)
            {
                foreach (string s in Enum.GetNames(typeof(EMGameAblilityFps)))
                {
                    if (s != EMGameAblilityFps.NONE.ToString() && s != EMGameAblilityFps.other.ToString())
                        options.Add(new Dropdown.OptionData(Language.Instance.GetText("STRINGS.CONFIG.FPS_ABILITY." + s.ToUpper())));
                }
            }
            else if (GameManager.Instance._game.GetPlayerTeam()._data.game == EMGameType.MOBA)
            {
                foreach (string s in Enum.GetNames(typeof(EMGameAblilityMoba)))
                {
                    if (s != EMGameAblilityMoba.NONE.ToString() && s != EMGameAblilityMoba.other.ToString())
                        options.Add(new Dropdown.OptionData(Language.Instance.GetText("STRINGS.CONFIG.MOBA_ABILITY." + s.ToUpper())));
                }
            }

            _filterType.ClearOptions();
            _filterType.AddOptions(options);
            _filterType.value = (int)_data.attribute -1;
            OnFilterTypeChanged(_filterType.value);
        }
        else
        {
            foreach (string s in Enum.GetNames(typeof(FilterType)))
            {
                if (s != FilterType.Attribute.ToString())
                    options.Add(new Dropdown.OptionData(Language.Instance.GetText("STRINGS.UI.TRANSFER.TRANSFER_MARKET.FILTERTYPE_" + s.ToUpper())));
            }

            _filterType.ClearOptions();
            _filterType.AddOptions(options);
            _filterType.value = (int)_data.filterType-1;
            OnFilterTypeChanged(_filterType.value);
        }
 
#endregion
    }


}
