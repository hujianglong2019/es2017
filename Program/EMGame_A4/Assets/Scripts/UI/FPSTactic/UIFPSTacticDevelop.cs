using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;
using TMPro;
using XL.Game.Language;

public class UIFPSTacticDevelop : UIBase
{
    public Button _btnClose;
    public Button _btnStartDevelop;

    public UIScrollViewLayoutGroup _tactic;
    public GameObject[] _tacticPlayerRequire;
    public RectTransform _time;
    public RectTransform _power;
    public RectTransform _cost;

    public Text _timeValue;
    public Text _powerValue;
    public Text _costValue;

    protected UIFpsMapEditorSelect.CfgFpsMap _mapData;
    protected List<CSTeamTactic> _tacticsData;
    protected CSTeamTactic _currentTacticData;
    protected CSTeamSide _side;
    protected Dictionary<EMGamePositionFPS, float> _allPositionOverAll;
    protected bool _inDeveloping;
    protected EMFPSTacticDevelopManager.TacticDevelop _developingTactic;

    protected override void Awake()
    {
        base.Awake();
        _btnClose.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, BtnClose);
        _btnStartDevelop.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, DevelopTactic);
    }
 
    void BtnClose()
    {
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.FPSTacticDevelop, UIManager.CanvasType.top);
        UIManager.Instance.RefreshActiveUI();
    }

    void DevelopTactic()
    {
        GameManager.Instance._game.FpsTacticDevelopManager.StartDevelop(_mapData.mapID, _currentTacticData._id, _currentTacticData._daysToDevelop);
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.FPSTacticDevelop, UIManager.CanvasType.top);
        UIManager.Instance.RefreshActiveUI();
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        _mapData =  argument[0] as UIFpsMapEditorSelect.CfgFpsMap;
        _side = (CSTeamSide)Enum.Parse( typeof(CSTeamSide), argument[1].ToString());
        _tacticsData = _mapData.mapData._tTactics;
        if(_side == CSTeamSide.CT)
            _tacticsData = _mapData.mapData._ctTactics;

        _allPositionOverAll = new Dictionary<EMGamePositionFPS, float>();

        EMTeam team = GameManager.Instance._game.GetPlayerTeam();
        List<EMTeamMember> allMember = team.GetAllTeamMember();
        foreach (var p in allMember)
        {
            EMGamePositionFPS position = p.FpsPositon[0];
            if (!_allPositionOverAll.ContainsKey(position))
            {
                _allPositionOverAll.Add(position, p.Overall);
            }
            
            if(_allPositionOverAll[position] < p.Overall)
            {
                _allPositionOverAll[position] = p.Overall;
            }
        }

        _inDeveloping = false;
        foreach (var developItem in GameManager.Instance._game.FpsTacticDevelopManager.Develops)
        {
            if(developItem.mapID == _mapData.mapID )
            {
                foreach(var tacticItem in  _tacticsData)
                {
                    if(tacticItem._id == developItem.tacticID)
                    {
                        _inDeveloping = true;
                        _developingTactic = developItem;
                        break;
                    }
                }
            }
        }

        _btnStartDevelop.interactable = !_inDeveloping;

        _tactic.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnTacticItemUpdate), _tacticsData.Count);
        _tactic.SelectedIndex = 0;
    }

    #region MAP Tactic
    bool OnTacticItemUpdate(int index, GameObject item)
    {
        if (index >= _tacticsData.Count)
            return false;

        item.name = index.ToString();
        item.GetComponent<Button>().onClick.RemoveAllListeners();
        item.GetComponent<Button>().OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, delegate { OnClickTacticItem(item); });
        item.GetComponent<UIFPSTacticItem>().OnSelect = OnTacticSelect;
        item.GetComponent<UIFPSTacticItem>().Show(_mapData.mapID,_tacticsData[index]._id);

        if(_inDeveloping && _tacticsData[index]._id == _developingTactic.tacticID)
        {
            if (_developingTactic.time == 0)
                _developingTactic.time = 1;

            item.transform.Find("developing").localScale = new Vector3((float)_developingTactic.currentTime / _developingTactic.time, 1, 1);
            item.transform.Find("lock").gameObject.SetActive(false);

            string leftDays = Language.Instance.GetText("STRINGS.UI.FPS_TACTICDEVELOP.LEFTDAYS");
            leftDays = string.Format(leftDays, _developingTactic.currentTime.ToString());
            item.transform.Find("tacticName").GetComponent<Text>().text += "  " + leftDays;
        }
        else
        {
            item.transform.Find("developing").localScale = new Vector3(0, 1, 1);
            item.transform.Find("lock").gameObject.SetActive(false);
        }

        bool canDevelop = true;
        foreach (var p in Enum.GetValues(typeof(EMGamePositionFPS)))
        {
            EMGamePositionFPS positonType = (EMGamePositionFPS)p;

            CSTeamTactic tactic =  _tacticsData[index];

            if (tactic.PlayerStarRequire.ContainsKey(positonType))
            {
                _tacticPlayerRequire[(int)positonType].SetActive(true);
                _tacticPlayerRequire[(int)positonType].transform.Find("Overall").GetComponent<UIOverallStar>().Show(1, (float)tactic.PlayerStarRequire[positonType] / 100);

                if (_allPositionOverAll.ContainsKey(positonType) && _allPositionOverAll[positonType] > (float)tactic.PlayerStarRequire[positonType])
                {
                    _tacticPlayerRequire[(int)positonType].transform.Find("bg_normal").gameObject.SetActive(true);
                    _tacticPlayerRequire[(int)positonType].transform.Find("bg_lock").gameObject.SetActive(false);
                }
                else
                {
                    _tacticPlayerRequire[(int)positonType].transform.Find("bg_normal").gameObject.SetActive(false);
                    _tacticPlayerRequire[(int)positonType].transform.Find("bg_lock").gameObject.SetActive(true);
                    canDevelop = false;
                }
            }
        }

        item.transform.Find("lock").gameObject.SetActive(!canDevelop);

        return false;
    }

    void OnClickTacticItem(GameObject item)
    {
        _tactic.SelectedIndex = int.Parse(item.name);
    }

    void OnTacticSelect(int tacticID)
    {
        _currentTacticData = _mapData.mapData.GetTactic(tacticID);
        ShowTacticDetail(_currentTacticData);
    }

    void ShowTacticDetail(CSTeamTactic tactic)
    {
        _time.localScale  = new Vector3((float)tactic._daysToDevelop/30, 1,1);
        _power.localScale = new Vector3((float)tactic._power / 100, 1, 1);
        _cost.localScale = new Vector3((float)tactic._cost / 100, 1, 1);

        _timeValue.text = tactic._daysToDevelop.ToString();
        _powerValue.text = tactic._power.ToString();
        _costValue.text = tactic._cost.ToString() + "%";

        foreach(var item in _tacticPlayerRequire)
        {
            item.SetActive(false);
        }

        bool canDevelop = true;
        foreach(var p in Enum.GetValues(typeof(EMGamePositionFPS)))
        {
            EMGamePositionFPS positonType = (EMGamePositionFPS)p;

            if (tactic.PlayerStarRequire.ContainsKey(positonType))
            {
                _tacticPlayerRequire[(int)positonType].SetActive(true);
                _tacticPlayerRequire[(int)positonType].transform.Find("Overall").GetComponent<UIOverallStar>().Show(1, (float)tactic.PlayerStarRequire[positonType] / 100);

                if (_allPositionOverAll.ContainsKey(positonType) && _allPositionOverAll[positonType] > (float)tactic.PlayerStarRequire[positonType])
                {
                    _tacticPlayerRequire[(int)positonType].transform.Find("bg_normal").gameObject.SetActive(true);
                    _tacticPlayerRequire[(int)positonType].transform.Find("bg_lock").gameObject.SetActive(false);
                }
                else
                {
                    _tacticPlayerRequire[(int)positonType].transform.Find("bg_normal").gameObject.SetActive(false);
                    _tacticPlayerRequire[(int)positonType].transform.Find("bg_lock").gameObject.SetActive(true);
                    canDevelop = false;
                }
            }
        }

        if(!_inDeveloping)
            _btnStartDevelop.interactable = canDevelop;


      
    }

    #endregion
}
