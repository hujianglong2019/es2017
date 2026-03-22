using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class UICareerHeroSelect : UICareerBase
{
    public GameObject _btnConfirm;
    public GameObject _btnBackToTrainPlan;
    public GameObject _btnDetail;

    protected UICareerHeroSelectPanel _heroSelectPanel;
    public delegate void HeroSelectDeleget(string hero);
    protected HeroSelectDeleget _onSelected;

    protected EMCareerRole _role;
    protected bool _backToTrainPlan;

    [HideInInspector]
    public UICareerHeroSelectPanel.SelectType _selectType;

    protected override void Awake()
    {
        base.Awake();

        _heroSelectPanel = (UICareerHeroSelectPanel)Instantiate(Resources.Load<UICareerHeroSelectPanel>("UIPrefabs/Career/Champion/UICareerHeroSelectPanel"));
        foreach (var slot in _heroSelectPanel._slots)
        {
            slot._uiSelect = this;
        }
        Utility.SetParent(_heroSelectPanel.transform, transform);
    }

    protected override void Update()
    {
        base.Update();

        if(_heroSelectPanel._selectType == UICareerHeroSelectPanel.SelectType.Train || _heroSelectPanel._selectType == UICareerHeroSelectPanel.SelectType.Ladder)
        {
            Utility.SetActive(_btnConfirm, _heroSelectPanel._selects.Count > 0);
        }

        Utility.SetActive(_btnDetail, _heroSelectPanel._heroes.PointerIndex >= _heroSelectPanel._heroes._characterData.Count && _heroSelectPanel._heroes._currentHeroData.Count > 0 && _heroSelectPanel._heroes._currentHeroData[_heroSelectPanel._heroes.PointerIndex - _heroSelectPanel._heroes._characterData.Count].id > 0);
    }

    public void OnSelectConfirm()
    {
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.CareerHeroSelect, UIManager.CanvasType.top);

        if(_selectType == UICareerHeroSelectPanel.SelectType.Train)
            UIManager.Instance.Command(UIOperation.Hide, UIModelName.CareerTrainPlanSelect, UIManager.CanvasType.top);
    }

    public override void Open(params object[] argument)
    {
        _role = null;
        _selectType = UICareerHeroSelectPanel.SelectType.Ban;
        _backToTrainPlan = false;

        if (argument.Length > 0)
            _role = (EMCareerRole)argument[0];

        if (null == _role)
            return;

        if (argument.Length > 1)
            _selectType = (UICareerHeroSelectPanel.SelectType)argument[1];

        _onSelected = null;
        if (argument.Length > 2)
            _onSelected = (HeroSelectDeleget)argument[2];

        base.Open(argument);

        _heroSelectPanel.Show(_role, _selectType, GameManager.Instance._careerGame._currentTrainPlan);

        if(_selectType == UICareerHeroSelectPanel.SelectType.Ban || _selectType == UICareerHeroSelectPanel.SelectType.Pick)
            Utility.SetActive(_btnConfirm, true);
        else
            Utility.SetActive(_btnConfirm, false);

        this.GetComponent<CanvasGroup>().alpha = 0F;
        this.GetComponent<CanvasGroup>().DOFade(1, 0.5F);
    }

    public override void Close(params object[] argument)
    {
        base.Close(argument);

        if (!_backToTrainPlan)
        {
            string heroSelected = "1";
            if (_heroSelectPanel._selects.Count > 0)
                heroSelected = _heroSelectPanel._selects[0];

            switch (_heroSelectPanel._selectType)
            {
                case UICareerHeroSelectPanel.SelectType.Ban:
                    _role._banList = new List<uint>();
                    foreach(var item in _heroSelectPanel._selects)
                    {
                        uint hero = 0;
                        if (uint.TryParse(item, out hero))
                            _role._banList.Add(hero);
                    }
                    break;
                case UICareerHeroSelectPanel.SelectType.Pick:
                    _role._pickList = new List<uint>();
                    foreach (var item in _heroSelectPanel._selects)
                    {
                        uint hero = 0;
                        if (uint.TryParse(item, out hero))
                            _role._pickList.Add(hero);
                    }
                    break;
                case UICareerHeroSelectPanel.SelectType.Train:
                    _role._currentTrainHeroes = _heroSelectPanel._selects;
                    break;
                case UICareerHeroSelectPanel.SelectType.Ladder:
                    _role._mobaGameUseHero = heroSelected;
                    break;
            }

            if (null != _onSelected)
            {
                _onSelected(heroSelected);
            }
        }
    }

    public void Remove(uint hero)
    {
        _heroSelectPanel.Remove(hero);
    }

    protected override void ShowBottomBar()
    {
        //if(_selectType == UICareerHeroSelectPanel.SelectType.Train || _selectType == UICareerHeroSelectPanel.SelectType.Ladder)
        {
            UIManager.Instance.ShowCareerBottomBar(this, false);
            ShowExtroBottomButtons();
        }
        //else
        //    base.ShowBottomBar();

        Utility.SetActive(_btnBackToTrainPlan, _selectType == UICareerHeroSelectPanel.SelectType.Train);
    }

    public void BackToTrainPlan()
    {
        _backToTrainPlan = true;
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.CareerHeroSelect, UIManager.CanvasType.top);
    }

    protected override bool UpdateHotKey()
    {
        ChampionDetailCheck();

        if(!base.UpdateHotKey())
        {
            return false;
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (_btnBackToTrainPlan.gameObject.activeSelf)
            {
                BackToTrainPlan();
            }
        }
        else if (Input.GetMouseButtonDown(1))
        {
            if (_btnDetail.activeSelf)
            {
                int index = _heroSelectPanel._heroes.PointerIndex - _heroSelectPanel._heroes._characterData.Count;
                if(index >= 0 && index < _heroSelectPanel._heroes._currentHeroData.Count)
                {
                    uint id = (uint)_heroSelectPanel._heroes._currentHeroData[index].id;
                    UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerChampion, UIManager.CanvasType.top, id);
                }
            }
        }
        else if (Input.GetKeyDown(KeyCode.Return))
        {
            if (_btnConfirm.gameObject.activeSelf)
            {
                OnSelectConfirm();
            }
        }

        return true;
    }

    void ChampionDetailCheck()
    {
        if (UIManager.Instance._UIListTop.Count > 0)
        {
            if (!(UIManager.Instance._UIListTop[UIManager.Instance._UIListTop.Count - 1] is UICareerChampion))
            {
                return;
            }
        }

        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            uint hero = (UIManager.Instance._UIListTop[UIManager.Instance._UIListTop.Count - 1] as UICareerChampion)._cfg.ID;
            int index = -1;
            for (int i = 0; i < _heroSelectPanel._heroes._currentHeroData.Count; i++)
            {
                if(_heroSelectPanel._heroes._currentHeroData[i].id == hero)
                {
                    index = i;
                    break;
                }
            }

            if (index > 0)
            {
                index--;
                uint id = (uint)_heroSelectPanel._heroes._currentHeroData[index].id;
                UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerChampion, UIManager.CanvasType.top, id);
            }
        }
        else if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            uint hero = (UIManager.Instance._UIListTop[UIManager.Instance._UIListTop.Count - 1] as UICareerChampion)._cfg.ID;
            int index = -1;
            for (int i = 0; i < _heroSelectPanel._heroes._currentHeroData.Count; i++)
            {
                if (_heroSelectPanel._heroes._currentHeroData[i].id == hero)
                {
                    index = i;
                    break;
                }
            }

            if (index < _heroSelectPanel._heroes._currentHeroData.Count - 1)
            {
                index++;
                uint id = (uint)_heroSelectPanel._heroes._currentHeroData[index].id;
                UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerChampion, UIManager.CanvasType.top, id);
            }
        }
    }
}
