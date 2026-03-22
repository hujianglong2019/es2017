using UnityEngine;
using System;
using UnityEngine.Events;
using UnityEngine.UI;
using XL.Game.Language;

public class UIFacilityInfoBase : MonoBehaviour
{
    [HideInInspector]
    public UIFacility _facility;

    public EMRoomType _type;

    public bool _defaultCenterTab = false;
    public bool _defaultMaxLevelStyle = false;

    public RectTransform _info, _next, _current;

    public Image _icon;
    public TextScript _desc;
    public TMPro.TextMeshProUGUI _descPro;

    public Text _curLevel, _curFee;
    public Text _nextLevel, _nextFee, _costTime, _costMoney;

    public Text _func, _funcNext;

    public TextScript _disableText;

    public Button _levelUp, _build;
    public UIFacilityProgress _progress;

    public int _id { get; private set; }
    public int _level { get; private set; }

    protected int _maxLevel;
    protected bool _init = false;

    protected LuaManager.CfgRoomData _data;
    protected LuaManager.CfgRoomData _dataNext;

    protected virtual void Awake()
    {
        _levelUp.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, UpLevel);
        if (null != _build)
            _build.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, Build);
    }

    protected virtual void Init()
    {
        _maxLevel = UIFacility.MaxLevel;
    }

    protected virtual void UpLevel()
    {
        if (GameManager.Instance._game._roomBuilding > 0)
        {
            UIManager.Instance.Command(UIOperation.Show,UIModelName.Dialog,UIManager.CanvasType.top,"", "STRINGS.UI.FACILITY.UPGRADEERROR", UIDialogBtnStat.ok, null);
            return;
        }

        TransactionItem item = new TransactionItem();
        item.title = Language.Instance.GetText("STRINGS.UI.FACILITY.UPGRADE") + " " + Language.Instance.GetText(_data.name);
        item.cost = -Convert.ToInt64(_dataNext.cost2);
        UIManager.Instance.Command(UIOperation.Show, UIModelName.FinanceExpense,UIManager.CanvasType.top, item, new UIFinanceExpense.UIFinanceExpenseCallBack(LevelUp));
    }

    protected virtual void LevelUp(UIDialogBtnStat stat)
    {
        if (stat == UIDialogBtnStat.ok)
        {
            GameManager.Instance._game.BuildRoom((int)_type);
            GameManager.Instance._game._finance.Expense(GameManager.Instance._game.CurrentDate, Language.Instance.GetText("STRINGS.UI.FACILITY.UPGRADE") + " " + Language.Instance.GetText(_data.name), -Convert.ToInt64(_dataNext.cost2), TransactionItem.ExpensesType.BuildCosts);
            UIManager.Instance.RefreshActiveUI();
        }
    }

    protected virtual void Build()
    {
        if(!GameManager.Instance._debugMode && !LuaManager.Instance.GetRoomIsAvailable(_id))
        {
            UIManager.Instance.Command(UIOperation.Show,UIModelName.Dialog,UIManager.CanvasType.top,"", string.Format(Language.Instance.GetText("STRINGS.UI.FACILITY.BUILDERROR"), LuaManager.Instance.GetLevelWhereRoomAvailable(_id).ToString()), UIDialogBtnStat.ok, null);
            return;
        }

        if (GameManager.Instance._game._roomBuilding > 0)
        {
            UIManager.Instance.Command(UIOperation.Show,UIModelName.Dialog,UIManager.CanvasType.top,"", "STRINGS.UI.FACILITY.UPGRADE", UIDialogBtnStat.ok, null);
            return;
        }

        TransactionItem item = new TransactionItem();
        item.title = Language.Instance.GetText("STRINGS.UI.FACILITY.BUILD") + " " + Language.Instance.GetText(_dataNext.name);
        item.cost = -Convert.ToInt64(_dataNext.cost2);
        UIManager.Instance.Command(UIOperation.Show, UIModelName.FinanceExpense, UIManager.CanvasType.top, item, new UIFinanceExpense.UIFinanceExpenseCallBack(LevelUp));
    }

    protected virtual void BuildOk(UIDialogBtnStat stat)
    {
        if (stat == UIDialogBtnStat.ok)
        {
            GameManager.Instance._game.BuildRoom((int)_type);
            GameManager.Instance._game._finance.Expense(GameManager.Instance._game.CurrentDate, Language.Instance.GetText("STRINGS.UI.FACILITY.BUILD") + " " + Language.Instance.GetText(_data.name), -Convert.ToInt64(_dataNext.cost2), TransactionItem.ExpensesType.BuildCosts);
            UIManager.Instance.RefreshActiveUI();
        }
    }

    public virtual void Close()
    {

    }

    public virtual void Show()
    {
        if (!_init)
        {
            Init();
            _init = true;
        }

        if(null == _facility)
        {
            _facility = GetComponentInParent<UIFacility>();
        }

        Refresh();

        if (_defaultCenterTab)
        {
            _facility.ResetCenter(_data.name, new string[0], new RectTransform[0], new UnityAction[0]);
        }

        gameObject.SetActive(true);
    }

    public virtual void Refresh()
    {
        _id = (int)_type;
        _level = GameManager.Instance._game.GetRoomLevel(_id);

        _data = LuaManager.Instance.GetFacilityRoomData(_id, _level == 0 ? 1 : _level);
        _dataNext = LuaManager.Instance.GetFacilityRoomData(_id, _level >= _maxLevel ? _maxLevel : _level + 1);

        if (_id == (int)EMRoomType.Home)
            _icon.sprite = ResourceManager.FindSprite("Build/Facility/Icon", _data.icon);
        else
        {
            int level = GameManager.Instance._game._facilityLevel;
            Sprite sp = ResourceManager.FindSprite("Build/Facility/Icon/" + _data.icon + "/Level" + level, _data.icon + (_level == 0 ? 1 : _level).ToString());
            if(null == sp)
            {
                level++;
                while(sp == null && level <= 3) //基地最大三级
                {
                    sp = ResourceManager.FindSprite("Build/Facility/Icon/" + _data.icon + "/Level" + level, _data.icon + (_level == 0 ? 1 : _level).ToString());
                    level++;
                }
            }
            _icon.sprite = sp;
        }
        _desc.ShowText(_data.description);
        //_descPro.ShowTextMesh(_data.description);

        if (null != _curLevel) _curLevel.text = _level == 0 ? Language.Instance.GetText("STRINGS.UI.FACILITY.NOBUILD") : _level.ToString();
        if (null != _curFee) _curFee.text = Utility.GetMoneyWithSymbol(Convert.ToInt64(_level == 0 ? 0 : _data.cost3), GameConst.CurrencyType(), false);
        if (null != _func)
        {
            if(_level == 0)
            {
                _func.text = "-";
            }
            else
            {
                LuaManager.CfgRoomFuncData _funcData = LuaManager.Instance.GetFacilityRoomFuncData(_id, _level);
                string _funcStr = Language.Instance.GetText("STRINGS.UI.FACILITY." + _funcData.func.ToString().ToUpper());
                _funcStr = string.Format(_funcStr, _funcData.value, _funcData.chance);
                _func.text = _funcStr;
            }
        }

        
        if (_level == 0)
        {
            _levelUp.gameObject.SetActive(false);
            if (null != _build)
            {
                _build.gameObject.SetActive(true);

                if (GameManager.Instance._game._roomBuilding > 0)
                {
                    _build.interactable = false;
                    _disableText.ShowText("STRINGS.UI.FACILITY.UPGRADEERROR");
                }
                else if(!GameManager.Instance._debugMode && !LuaManager.Instance.GetRoomIsAvailable(_id))
                {
                    _build.interactable = false;
                    _disableText.ShowText(string.Format(Language.Instance.GetText("STRINGS.UI.FACILITY.BUILDERROR"), LuaManager.Instance.GetLevelWhereRoomAvailable(_id).ToString()) );
                }
                else
                {
                    _build.interactable = true;
                    _disableText.ShowText("");
                }
            }
        }
        else
        {
            _levelUp.gameObject.SetActive(true);
            if (null != _build)
            {
                _build.gameObject.SetActive(false);
            }

            if(_id == (int)EMRoomType.Home)
            {
                if (!LuaManager.Instance.CanHomeLevelUp())
                {
                    _levelUp.interactable = false;
                    _disableText.ShowText("STRINGS.UI.FACILITY.UPGRADEHOMEERROR");
                }
                else if (GameManager.Instance._game._roomBuilding > 0)
                {
                    _levelUp.interactable = false;
                    _disableText.ShowText("STRINGS.UI.FACILITY.UPGRADEERROR");
                }
                else
                {
                    _levelUp.interactable = true;
                    _disableText.ShowText("");
                }
            }
            else
            {
                if (GameManager.Instance._game._roomBuilding > 0)
                {
                    _levelUp.interactable = false;
                    _disableText.ShowText("STRINGS.UI.FACILITY.UPGRADEERROR");
                }
                else
                {
                    _levelUp.interactable = true;
                    _disableText.ShowText("");
                }
            }
        }

        if (_level < _maxLevel)
        {
            _nextLevel.text = Language.Instance.GetText("STRINGS.UI.FACILITY.UPGRADETO") + " " + (_level + 1).ToString();
            _costTime.text = _dataNext.cost1 + Language.Instance.GetText("STRINGS.UI.BUSINESS.DAYS");
            _costMoney.text = Utility.GetMoneyWithSymbol(Convert.ToInt64(_dataNext.cost2), GameConst.CurrencyType(), false);

            if (null != _nextFee)
            {
                _nextFee.text = Utility.GetMoneyWithSymbol(Convert.ToInt64(_dataNext.cost3), GameConst.CurrencyType(), false);
            }
            if(null != _funcNext)
            {
                LuaManager.CfgRoomFuncData _funcData = LuaManager.Instance.GetFacilityRoomFuncData(_id, _level + 1);
                string _funcStr = Language.Instance.GetText("STRINGS.UI.FACILITY." + _funcData.func.ToString().ToUpper());
                _funcStr = string.Format(_funcStr, _funcData.value, _funcData.chance);
                _funcNext.text = _funcStr;
            }

            if (GameManager.Instance._game._roomBuilding == (int)_type)
            {
                if (null != _build) _build.gameObject.SetActive(false);
                _levelUp.gameObject.SetActive(false);
                _progress.Show(_dataNext.cost1);
                _disableText.ShowText("");
            }
            else
            {
                //_levelUp.gameObject.SetActive(true);
                _progress.Hide();
            }

            if (_defaultMaxLevelStyle)
            {
                _next.gameObject.SetActive(true);
                _current.anchoredPosition = new Vector2(246.2f, 250);
                _current.sizeDelta = new Vector2(556, 280);
            }

        }
        else
        {
            if (_defaultMaxLevelStyle)
            {
                _next.gameObject.SetActive(false);
                _current.anchoredPosition = new Vector2(246.2f, 1);
                _current.sizeDelta = new Vector2(556, 763.79f);
            }
        }
    }
}
