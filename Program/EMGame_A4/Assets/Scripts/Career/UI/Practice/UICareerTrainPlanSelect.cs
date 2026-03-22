using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UICareerTrainPlanSelect : UICareerBase
{
    public GameObject _btnConfirm;
    public Text _stressText, _staminaText;
    public Text _staminaCurrent, _staminaLimit, _stressCurrent, _stressLimit;
    public UIDropdownImage _dropdownSort;
    public UIScrollViewLayoutGroup _trainPlans;
    public Text _trainExp, _trainHeroAmount, _trainHeroType, _trainUnderstand, _trainStamina, _trainFans, _trainCharacter, _trainCharacterText, _trainCharacterWarning, _trainStress;
    public GameObject _staminaWarning, _fansWarning, _characterWarning, _stressWarning;
    public GameObject _stanima, _fans, _character, _stress;

    protected List<uint> _trainPlanIDs;
    protected UICareerHeroSelect.HeroSelectDeleget _callback;

    protected override void Awake()
    {
        base.Awake();

        _dropdownSort._onShown += OnSortShown;
        _dropdownSort.onValueChanged.AddListener(OnSortChanged);

        Dropdown.OptionDataList dropData = new Dropdown.OptionDataList();
        dropData.options = new List<Dropdown.OptionData>();
        dropData.options.Add(new Dropdown.OptionData(XL.Game.Language.Language.Instance.GetText("STRINGS.UI.CAREERUI.TRAIN.LEVEL_DESCENDING_ORDER")));  //等级降序
        dropData.options.Add(new Dropdown.OptionData(XL.Game.Language.Language.Instance.GetText("STRINGS.UI.CAREERUI.TRAIN.LEVEL_ASCENDING_ORDER")));   //等级升序 
        _dropdownSort.ClearOptions();
        _dropdownSort.AddOptions(dropData.options);
    }

    void OnSortShown(RectTransform template)
    {
        RectTransform drop = _dropdownSort.transform.Find("Dropdown List").GetComponent<RectTransform>();
        drop.sizeDelta = new Vector2(drop.sizeDelta.x, drop.sizeDelta.y + 10);
    }

    void OnSortChanged(int index)
    {
        _trainPlanIDs = new List<uint>();
        _trainPlanIDs.AddRange(GameManager.Instance._careerGame.GetAvaliableTrainPlans());

        if (index == 0) //等级降序
        {
            _trainPlanIDs.Sort((y, x) =>
            {
                CfgCareerTrainPlan cfgX = GameManager.Instance._careerGame._trainPlanManager.GetTrainPlan(x);
                CfgCareerTrainPlan cfgY = GameManager.Instance._careerGame._trainPlanManager.GetTrainPlan(y);
                if (cfgX._level != cfgY._level)
                    return cfgX._level.CompareTo(cfgY._level);
                else
                    return x.CompareTo(y);
            });
        }
        else if(index == 1) //等级升序
        {
            _trainPlanIDs.Sort((x, y) =>
            {
                CfgCareerTrainPlan cfgX = GameManager.Instance._careerGame._trainPlanManager.GetTrainPlan(x);
                CfgCareerTrainPlan cfgY = GameManager.Instance._careerGame._trainPlanManager.GetTrainPlan(y);
                if (cfgX._level != cfgY._level)
                    return cfgX._level.CompareTo(cfgY._level);
                else
                    return x.CompareTo(y);
            });
        }

        _trainPlans.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnTrainPlanItemUpdate), _trainPlanIDs.Count);
        if (_trainPlanIDs.Count > 0)
        {
            _trainPlans.SelectedIndex = 0;
            ShowTrainPlan(0);
        }

        Utility.SetActive(_btnConfirm, _trainPlanIDs.Count > 0);
    }

    bool OnTrainPlanItemUpdate(int index, GameObject item)
    {
        if (index >= _trainPlanIDs.Count)
            return false;

        item.name = index.ToString();
        item.GetComponent<UICareerTrainPlanSelectItem>().Show(_trainPlanIDs[index]);

        return true;
    }

    bool OnTrainPlanDetailUpdate(int index, GameObject item)
    {

        return true;
    }

    void ShowTrainPlan(int index)
    {
        CfgCareerTrainPlan cfgTrainPlan = GameManager.Instance._careerGame._trainPlanManager.GetTrainPlan(_trainPlanIDs[index]);
        if (null != cfgTrainPlan)
        {
            _trainExp.text = "+ " + cfgTrainPlan._exp;
            _trainHeroAmount.text = cfgTrainPlan._heroCount.ToString();
            if (cfgTrainPlan._isAll)
            {
                _trainHeroType.text = string.Format(XL.Game.Language.Language.Instance.GetText("STRINGS.UI.CAREERUI.TRAIN.TRAIN_UNDERSTAND"),
                    XL.Game.Language.Language.Instance.GetText(cfgTrainPlan._isCommon ? "STRINGS.UI.CAREERUI.TRAIN.UNDERSTAND_COMMON" : "STRINGS.UI.CAREERUI.TRAIN.UNDERSTAND_SPECIFIC"), "");
            }
            else
            {
                _trainHeroType.text = string.Format(XL.Game.Language.Language.Instance.GetText("STRINGS.UI.CAREERUI.TRAIN.TRAIN_UNDERSTAND"),
                    XL.Game.Language.Language.Instance.GetText(cfgTrainPlan._isCommon ? "STRINGS.UI.CAREERUI.TRAIN.UNDERSTAND_COMMON" : "STRINGS.UI.CAREERUI.TRAIN.UNDERSTAND_SPECIFIC"),
                    XL.Game.Language.Language.Instance.GetText("STRINGS.UI.MOBA_BP.MCM_" + cfgTrainPlan._character));
            }
            _trainUnderstand.text = "+ " + cfgTrainPlan._understand;

            if(cfgTrainPlan._stamina > 0)
            {
                _trainStamina.text = "- " + cfgTrainPlan._stamina;
                Utility.SetActive(_staminaWarning, GameManager.Instance._careerGame._player._staminaCurrent < cfgTrainPlan._stamina);
                Utility.SetActive(_stanima, true);
            }
            else
            {
                Utility.SetActive(_stanima, false);
            }

            if(cfgTrainPlan._stress > 0)
            {
                _trainStress.text = "+ " + cfgTrainPlan._stress;
                Utility.SetActive(_stressWarning, GameManager.Instance._careerGame._player._stressLimit <= cfgTrainPlan._stress + GameManager.Instance._careerGame._player._stressCurrent);
                Utility.SetActive(_stress, true);
            }
            else
            {
                Utility.SetActive(_stress, false);
            }

            if(cfgTrainPlan._fans > 0)
            {
                _trainFans.text = "- " + cfgTrainPlan._fans;
                Utility.SetActive(_fansWarning, GameManager.Instance._careerGame._player.Fans < cfgTrainPlan._fans);
                Utility.SetActive(_fans, true);
            }
            else
            {
                Utility.SetActive(_fans, false);
            }

            if (cfgTrainPlan._roleCharacterAbility > 0)
            {
                _trainCharacter.text = "- " + cfgTrainPlan._roleCharacterAbility;
                _trainCharacterText.text = XL.Game.Language.Language.Instance.GetText("STRINGS.CONFIG.CAREER_ABILITY." + cfgTrainPlan._roleCharacter);
                _trainCharacterWarning.text = string.Format(XL.Game.Language.Language.Instance.GetText("STRINGS.UI.CAREERUI.TRAIN.TRAIN_WARNING_CHARACTER"), _trainCharacterText.text);
                Utility.SetActive(_characterWarning, GameManager.Instance._careerGame._player.GetAvaliableCharacterAbility(cfgTrainPlan._roleCharacter) < cfgTrainPlan._roleCharacterAbility);
                Utility.SetActive(_character, true);
            }
            else
            {
                Utility.SetActive(_character, false);
            }
            
        }

        _trainPlans.SelectedIndex = index;

        Utility.SetActive(_btnConfirm, (!_staminaWarning.activeInHierarchy && !_stressWarning.activeInHierarchy && !_fansWarning.activeInHierarchy && !_characterWarning.activeInHierarchy));
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        _callback = (UICareerHeroSelect.HeroSelectDeleget)argument[0];

        _stressText.text = LanguageManager.Instance.GetText("STRINGS.UI.CAREERUI.TEAMMEMBER.CURRENT") + "/" + LanguageManager.Instance.GetText("STRINGS.UI.CAREERUI.TEAMMEMBER.STRESSUPPERLIMIT");
        _staminaText.text = LanguageManager.Instance.GetText("STRINGS.UI.CAREERUI.TEAMMEMBER.CURRENT") + "/" + LanguageManager.Instance.GetText("STRINGS.UI.CAREERUI.TEAMMEMBER.STAMINAUPPERLIMIT");
        _staminaCurrent.text = GameManager.Instance._careerGame._player._staminaCurrent.ToString() + "/";
        _staminaLimit.text = GameManager.Instance._careerGame._player._staminaLimit.ToString();
        _stressCurrent.text = GameManager.Instance._careerGame._player._stressCurrent.ToString() + "/";
        _stressLimit.text = GameManager.Instance._careerGame._player._stressLimit.ToString();

        OnSortChanged(_dropdownSort.value);
    }

    public void OnTrainPlanSelected(GameObject item)
    {
        int index = int.Parse(item.name);
        ShowTrainPlan(index);
    }

    //public void OnBackClick()
    //{
    //    UIManager.Instance.Command(UIOperation.Hide, UIModelName.CareerTrainPlanSelect, UIManager.CanvasType.top);
    //    UICareerDialogueCustom dialogueCustom = (UICareerDialogueCustom)UIManager.Instance.GetUI(UIModelName.CareerDialogueCustom);
    //    for(int i = dialogueCustom._activcedDialogues.Count - 1; i >= 0 ; i --)
    //    {
    //        if(dialogueCustom._activcedDialogues[i].IsTrainDialog)
    //        {
    //            dialogueCustom._activcedDialogues[i].Stop();
    //        }
    //    }
    //}

    public void OnContinueClick()
    {
        if (_trainPlanIDs.Count > _trainPlans.SelectedIndex)
            GameManager.Instance._careerGame._currentTrainPlan = _trainPlanIDs[_trainPlans.SelectedIndex];
        else
            GameManager.Instance._careerGame._currentTrainPlan = 0;
        UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerHeroSelect, UIManager.CanvasType.top, GameManager.Instance._careerGame._player, UICareerHeroSelectPanel.SelectType.Train, _callback);
    }

    protected override void ShowBottomBar()
    {
    }

    protected override void ShowExtroBottomButtons()
    {
    }

    protected override bool UpdateHotKey()
    {
        if (!base.UpdateHotKey())
            return false;

        //if (Input.GetKeyDown(KeyCode.Escape))
        //{
        //    OnBackClick();
        //}

        if(Input.GetKeyDown(KeyCode.Return) && _btnConfirm.gameObject.activeSelf)
        {
            OnContinueClick();
        }

        return true;
    }
}
