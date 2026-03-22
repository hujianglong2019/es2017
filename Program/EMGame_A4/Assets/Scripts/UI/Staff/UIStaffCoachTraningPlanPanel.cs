using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;
using XL.Game.Language;

public class UIStaffCoachTraningPlanPanel : MonoBehaviour
{
    public bool _resetPosition = true;
    public RectTransform _rectTransform, _parent;

    public Text _name;
    public Image _icon;
    public UIMultilayerTag _position;
    public Text _age;
    public Image _gameType;

    public List<GameObject> _endurance;
    public List<GameObject> _exp;

    public Text _days;

    public List<Text> _abilityText;
    public List<UICustomProgressBarSplit> _abilityValue;

    public GameObject _select, _enduranceWarning, _expWarning, _coachBasic;
    public UIStaffHead _coach;

    public GameObject _selectBg;

    private int _trainingDataID;
    public int trainingDataID { get { return _trainingDataID; } }

    public void Show(EMStaff staff, RectTransform target, LuaManager.CfgTrainingData MyTrainingData)
    {
        EMGameType game = staff._data.game;

        Show(game, target, MyTrainingData);
    }

    public void Show(EMGameType type, LuaManager.CfgTrainingData MyTrainingData)
    {
        Show(type, transform.parent.GetComponent<RectTransform>(), MyTrainingData);
    }

    public void Show(EMGameType type, RectTransform target, LuaManager.CfgTrainingData MyTrainingData)
    {
        EMGameType game = type;
        _trainingDataID = MyTrainingData.id;

        _icon.sprite = ResourceManager.FindSprite("UI/UITrainingLogo/TrainingLogo", MyTrainingData.icon);
        _name.ShowText(MyTrainingData.GetName());

        if (_position != null)
        {
            string gameType = "STRINGS.CONFIG.POSITION_" + game.ToString().ToUpper() + ".";
            string[] ps = new string[MyTrainingData.position.Length];
            for (int i = 0; i < MyTrainingData.position.Length; i++)
            {
                ps[i] = gameType + MyTrainingData.position[i].ToUpper();
            }
            _position.text = ps;


            string[] hint = new string[MyTrainingData.position.Length];
            for (int i = 0; i < MyTrainingData.position.Length; i++)
            {
                hint[i] = gameType + MyTrainingData.position[i].ToUpper() + "DES";
            }

            _position._bShowHint = true;
            _position.hint = hint;
        }

        _age.text = MyTrainingData.age[0].ToString() + "-" + MyTrainingData.age[1].ToString();
        if (_gameType != null)
            _gameType.sprite = ResourceManager.FindSprite("UI/common", game.ToString());

        for (int i = 0; i < MyTrainingData.enduranceCost; i++)
        {
            if (i < _endurance.Count)
                _endurance[i].gameObject.SetActive(true);
            else
            {
                GameObject e = Instantiate(_endurance[0]);
                e.transform.SetParent(_endurance[0].transform.parent);
                e.transform.localScale = Vector3.one;
                e.transform.localPosition = Vector3.zero;
                _endurance.Add(e);
                e.SetActive(true);
            }
        }
        for (int i = MyTrainingData.expCost; i < _exp.Count; i++)
        {
            _exp[i].SetActive(false);
        }

        for (int i = 0; i < MyTrainingData.expCost; i++)
        {
            if (i < _exp.Count)
                _exp[i].gameObject.SetActive(true);
            else
            {
                GameObject e = Instantiate(_exp[0]);
                e.transform.SetParent(_exp[0].transform.parent);
                e.transform.localScale = Vector3.one;
                e.transform.localPosition = Vector3.zero;
                _exp.Add(e);
                e.SetActive(true);
            }
        }
        for (int i = MyTrainingData.expCost; i < _exp.Count; i++)
        {
            _exp[i].SetActive(false);
        }

        if (null != _days)
            _days.ShowText(MyTrainingData.days + " " + Language.Instance.GetText("STRINGS.UI.BUSINESS.DAYS"));

        List<int> mainFocus = new List<int>(MyTrainingData.mainFocus);

        for (int i = 0; i < _abilityText.Count; i++)
        {
            _abilityText[i].gameObject.SetActive(i < mainFocus.Count);
            _abilityValue[i].gameObject.SetActive(i < mainFocus.Count);
        }

        if (game == EMGameType.FPS)
        {
            int i = 0;
            foreach (EMGameAblilityFps ablility in Enum.GetValues(typeof(EMGameAblilityFps)))
            {
                if (ablility != EMGameAblilityFps.NONE)
                {
                    if (mainFocus.Contains((int)ablility))
                    {
                        _abilityText[i].ShowText("STRINGS.CONFIG.FPS_ABILITY." + ablility.ToString().ToUpper());
                        _abilityValue[i].Show(MyTrainingData.effects[i]/5);
                        i++;
                    }
                }
            }
        }
        else if (game == EMGameType.MOBA)
        {
            int i = 0;
            foreach (EMGameAblilityMoba ablility in Enum.GetValues(typeof(EMGameAblilityMoba)))
            {
                if (ablility != EMGameAblilityMoba.NONE)
                {
                    if (mainFocus.Contains((int)ablility))
                    {
                        _abilityText[i].ShowText("STRINGS.CONFIG.MOBA_ABILITY." + ablility.ToString().ToUpper());
                        _abilityValue[i].Show(MyTrainingData.effects[i]/5);
                        i++;
                    }
                }
            }
        }

        if (null != _enduranceWarning)
            _enduranceWarning.SetActive(false);

        if (null != _expWarning)
            _expWarning.SetActive(false);

        if (LuaManager.Instance.GetInitialTrainingPlan(game).Contains(MyTrainingData.id))
        {
            if (null != _coachBasic)
            {
                _coachBasic.SetActive(true);
            }
            if(null != _coach)
            {
                _coach.gameObject.SetActive(false);
            }
        }
        else
        {
            if (null != _coachBasic)
            {
                _coachBasic.SetActive(false);
            }
            if (null != _coach)
            {
                EMStaff coach = null;
                foreach (var item in GameManager.Instance._game._staffManager.coaches)
                {
                    coach = GameManager.Instance._game.GetStaff(item);
                    bool haveSkill = false;
                    foreach( var skill in coach._data.skillPool)
                    {
                        if(skill == MyTrainingData.id)
                        {
                            haveSkill = true;
                            break;
                        }
                    }
                    if (haveSkill)
                        break;
                }

                if (null != coach)
                {
                    _coach.gameObject.SetActive(true);
                    _coach.Show(coach);
                }
                else
                {
                    _coach.gameObject.SetActive(false);
                }
            }
        }

        if (_resetPosition)
        {
            _rectTransform.SetParent(target);
            if (UIManager.Instance._uiCamera.WorldToScreenPoint(transform.position).y > Screen.height / 2)
            {
                _rectTransform.anchorMin = Vector2.one;
                _rectTransform.anchorMax = Vector2.one;
                _rectTransform.pivot = Vector2.one;
                _rectTransform.anchoredPosition = Vector2.zero;
            }
            else
            {
                _rectTransform.anchorMin = Vector2.right;
                _rectTransform.anchorMax = Vector2.right;
                _rectTransform.pivot = Vector2.right;
                _rectTransform.anchoredPosition = Vector2.zero;
            }
        }

        if (null != _parent)
            _rectTransform.SetParent(_parent);

        gameObject.SetActive(true);
    }

    public void Hide()
    {
        if(null != _parent)
            _rectTransform.SetParent(_parent);
        gameObject.SetActive(false);
    }

    public void Select(bool select)
    {
        if (null != _select)
        {
            _select.SetActive(select);
        }

        if (null != _selectBg)
        {
            _selectBg.SetActive(select);
        }
    }

    public void SetExpWaringEnable(bool enable)
    {
        if(null != _expWarning)
        {
            _expWarning.SetActive(enable);
        }
    }

    public void SetEnduranceWaringEnable(bool enable)
    {
        if (null != _enduranceWarning)
        {
            _enduranceWarning.SetActive(enable);
        }
    }
}
