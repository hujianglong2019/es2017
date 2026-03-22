using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UICareerHeroSelectPanel : MonoBehaviour
{
    public enum SelectType
    {
        Ban,
        Pick,
        Train,
        Research,
        Ladder,
    }

    public Text _title;
    public List<UICareerHeroSelectSlot> _slots;
    public UICareerChampionScroll _heroes;

    public SelectType _selectType
    {
        private set;
        get;
    }
    protected EMCareerRole _role;
    protected int _slotCount;

    [HideInInspector]
    public List<string> _selects;

    void Awake()
    {
        _heroes.Init();
        _heroes._onHeroSelect = Add;
        _heroes._dropdownFilter.onValueChanged.AddListener(OnDropdownChange);
        _heroes._dropdownSort.onValueChanged.AddListener(OnDropdownChange);
    }

    void ShowSlots()
    {
        {
            for (int i = 0; i < _slotCount; i++)
            {
                if (i >= _slots.Count)
                {
                    UICareerHeroSelectSlot slot = Instantiate(_slots[0]);
                    Utility.SetParent(slot.transform, _slots[0].transform.parent);
                    _slots.Add(slot);
                }

                if (i < _selects.Count)
                {
                    _slots[i].Show(_selects[i].ToString(), _role.GetHeroSkillLevel(_selects[i]));
                }
                else
                    _slots[i].Show("");

                _slots[i].gameObject.SetActive(true);
            }

            for (int i = _slotCount; i < _slots.Count; i++)
            {
                _slots[i].gameObject.SetActive(false);
            }
        }
    }

    void OnDropdownChange(int index)
    {
        RefreshLock();
    }

    public void RefreshLock()
    {
        foreach (var item in _heroes._heroes.GetComponentsInChildren<UICareerChampionItem>())
        {
            item.transform.Find("Lock").gameObject.SetActive(_selects.Contains(item.heroStr));
        }
    }

    public void OnSelectConfirm()
    {
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.CareerHeroSelect, UIManager.CanvasType.top);
    }

    public void Show(EMCareerRole role, SelectType type, uint trainPlan = 0)
    {
        _role = null;
        _selects = new List<string>();

        bool showCommon = false;
        _role = role;
        _selectType = type;
        switch(_selectType)
        {
            case SelectType.Ban:
                _title.text = XL.Game.Language.Language.Instance.GetText( "STRINGS.UI.CAREERUI.CHAMPION.SELECTCHAMPION_BAN");
                foreach(var item in _role._banList)
                {
                    _selects.Add(item.ToString());
                }
                _slotCount = 6;
                break;
            case SelectType.Pick:
                _title.text = XL.Game.Language.Language.Instance.GetText("STRINGS.UI.CAREERUI.CHAMPION.SELECTCHAMPION_PICK");
                foreach(var item in _role._pickList)
                {
                    _selects.Add(item.ToString());
                }
                _slotCount = 6;
                break;
            case SelectType.Train:
                _title.text = XL.Game.Language.Language.Instance.GetText("STRINGS.UI.CAREERUI.CHAMPION.SELECTCHAMPION_TRAINING");
                CfgCareerTrainPlan cfgTrainPlan = GameManager.Instance._careerGame._trainPlanManager.GetTrainPlan(trainPlan);
                _slotCount = cfgTrainPlan._heroCount;
                showCommon = cfgTrainPlan._isCommon;

                _heroes.Show(_role, showCommon);
                if(showCommon)
                {
                    List<string> characters = new List<string>() { EMCharacter.Assassin.ToString(), EMCharacter.Fighters.ToString(), EMCharacter.Master.ToString(), EMCharacter.Shooter.ToString(), EMCharacter.Support.ToString(), EMCharacter.Tank.ToString() };
                    characters.Remove(cfgTrainPlan._character.ToString());
                    if (cfgTrainPlan._isAll)
                        characters.Clear();

                    List<int> heroes = new List<int>();
                    foreach (var item in GameManager.Instance._careerGame._championManager.Champions)
                    {
                        heroes.Add((int)item.ID);
                    }
                    _heroes.SetDontShowHero(characters, heroes);
                }
                else
                {
                    if (!cfgTrainPlan._isAll)
                    {
                        List<int> heroes = new List<int>();
                        foreach (var item in GameManager.Instance._careerGame._championManager.Champions)
                        {
                            if (null == item._role.Find((n) => (n._role == cfgTrainPlan._character)))
                                heroes.Add((int)item.ID);
                        }
                        _heroes.SetDontShowHero(new List<string>(), heroes);
                    }
                }
                break;
            case SelectType.Research:
                _title.text = XL.Game.Language.Language.Instance.GetText("STRINGS.UI.CAREERUI.CHAMPION.SELECTCHAMPION_RESEARCH");
                _slotCount = 1;
                showCommon = true;
                break;
            case SelectType.Ladder:
                _title.text = XL.Game.Language.Language.Instance.GetText("STRINGS.UI.CAREERUI.CHAMPION.SELECTCHAMPION_LADDER");
                _slotCount = 1;
                break;
        }

        if(_selectType != SelectType.Train)
            _heroes.Show(_role, showCommon);

        ShowSlots();
        RefreshLock();

        _slots[0].transform.parent.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;

        switch (_selectType)
        {
            case SelectType.Ban:
                foreach(var banSlot in _slots)
                {
                    banSlot.transform.Find("Lock").GetComponent<Image>().sprite = ResourceManager.FindSprite("UI/CareerUI", "icon_ban1");
                }
                foreach (var banItem in _heroes._heroes._items)
                {
                    banItem.transform.Find("Lock").GetChild(0).GetComponent<Image>().sprite = ResourceManager.FindSprite("UI/CareerUI", "icon_ban2");
                }
                break;
            case SelectType.Train:
            case SelectType.Research:
            case SelectType.Ladder:
                foreach (var trainSlot in _slots)
                {
                    trainSlot.transform.Find("Lock").GetComponent<Image>().sprite = ResourceManager.FindSprite("UI/CareerUI", "icon_hero");
                }
                foreach (var trainItem in _heroes._heroes._items)
                {
                    trainItem.transform.Find("Lock").GetChild(0).GetComponent<Image>().sprite = ResourceManager.FindSprite("UI/CareerUI", "icon_pick2");
                }
                break;
            default:
                foreach (var slot in _slots)
                {
                    slot.transform.Find("Lock").GetComponent<Image>().sprite = ResourceManager.FindSprite("UI/CareerUI", "icon_hero");
                }
                foreach (var item in _heroes._heroes._items)
                {
                    item.transform.Find("Lock").GetChild(0).GetComponent<Image>().sprite = ResourceManager.FindSprite("UI/CareerUI", "icon_pick2");
                }
                break;
        }
    }

    public void Remove(uint hero)
    {
        _selects.Remove(hero.ToString());

        ShowSlots();
        RefreshLock();
    }

    public void Add(string heroStr)
    {
        {
            if (_slotCount <= _selects.Count)
                return;

            _selects.Add(heroStr);
        }
        ShowSlots();
        RefreshLock();
    }
}
