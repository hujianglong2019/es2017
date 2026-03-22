using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using System.Collections;
using XL.Game.Language;
using TMPro;

public class UIFPSTacticItem : UIScrollViewLayoutGroupItem
{
    public Text _tacitcName;
    public RectTransform _totalPower;
    public RectTransform _currentPower;

    private Color _currentPowerColor_CT = new Color(82f / 255f, 125f / 255f,202f/255f);
    private Color _currentPowerColor_T = new Color(214f / 255f, 83f / 255f, 71f / 255f);

    public Text _curentPowerValue;
    public UnityAction<int> OnSelect;
    public GameObject _selectedObject;
    public Button _levelUp;
    public Text _nextPointNeedExp;
    public UnityAction<int, int, int> OnLevelUp;

    protected int _mapID;
    protected int _tacticID;
    protected float _tacticPower;
    protected float _tacticCurrentPower;

    protected UIFpsMapEditorSelect.CfgFpsMap _mapData;
    protected CSTeamTactic _tacticData;
    protected bool _showCurrentPower;

    private void Awake()
    {
        if(_levelUp!=null)
         _levelUp.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, LevelUp);
    }

    void LevelUp()
    {
        if(OnLevelUp!=null)
        {
            OnLevelUp(_mapID, _tacticID, (int)(_tacticPower * 100) + 1);
        }
    }

    public void Show(FpsTacticDataPower data,bool showCurrentPower = true)
    {
        _showCurrentPower = showCurrentPower;
        _mapID = data.mapID;
        _tacticID = data.tacticID;
        _mapData = GameManager.Instance._game.GetFpsMap(_mapID);
        _tacticData = _mapData.mapData.GetTactic(_tacticID);
        _tacticPower = data.power;
        _tacticCurrentPower = data.currentPower;
        ShowInfo();
    }

    public void Show(int mapID,int tacticID, bool showCurrentPower = true)
    {
        _showCurrentPower = showCurrentPower;
        _mapID = mapID;
        _tacticID = tacticID;
        _mapData = GameManager.Instance._game.GetFpsMap(_mapID);
        _tacticData = _mapData.mapData.GetTactic(_tacticID);
        ShowInfo();
    }

    void ShowInfo()
    {
        if(_nextPointNeedExp!=null)
        {
            _nextPointNeedExp.text = GameManager.Instance._game.FpsTacticDevelopManager.GetMapTacticExpNeed(_mapID, _tacticID, ((int)(_tacticPower * 100)) + 1).ToString() + "EXP";
        }

        if(_levelUp!=null)
        {
            int needExp = GameManager.Instance._game.FpsTacticDevelopManager.GetMapTacticExpNeed(_mapID, _tacticID, ((int)(_tacticPower * 100)) +1);

            int haveExp= GameManager.Instance._game.FpsTacticDevelopManager.GetMapTacticExp(_mapID);

            if (haveExp < needExp)
                _levelUp.interactable = false;
            else _levelUp.interactable = true;
        }

        if (_tacitcName != null)
        {
            _tacitcName.text = _tacticData._name;
        }

        if(_selectedObject!=null)
        {
            Utility.SetActive(_selectedObject, _selected);
        }

        if(_curentPowerValue!=null)
        {
            if(_showCurrentPower)
                _curentPowerValue.text = (_tacticCurrentPower * 100).ToString("F0");
            else
                _curentPowerValue.text = (_tacticPower * 100).ToString("F0");
        }

        if(_currentPower!=null)
        {
            if (_showCurrentPower)
                _currentPower.localScale = new Vector3(_tacticCurrentPower, 1, 1);
            else
                _currentPower.localScale = new Vector3(_tacticPower, 1, 1);

            if(_tacticID>=10000)
                _currentPower.GetComponent<Image>().color = _currentPowerColor_CT;
            else _currentPower.GetComponent<Image>().color = _currentPowerColor_T;

        }

        if(_totalPower != null)
        {
            _totalPower.localScale = new Vector3(_tacticPower, 1, 1);
        }
    }

    public override void Selected(bool value)
    {
        base.Selected(value);

        if (value)
        {
            if (OnSelect != null)
                OnSelect(_tacticID);
        }

        if (_selectedObject != null)
        {
            Utility.SetActive(_selectedObject, _selected);
        }
    }
}
