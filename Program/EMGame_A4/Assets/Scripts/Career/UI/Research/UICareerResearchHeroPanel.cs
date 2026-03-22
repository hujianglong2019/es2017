using System;
using System.Collections.Generic;
using UnityEngine;

public class UICareerResearchHeroPanel : MonoBehaviour
{
    public UICareerResearch _research;
    public RectTransform _btnDetail;
    public UICareerChampionItem _selected;
    public GameObject _empty;
    public UICareerChampionScroll _pool;

    public string _hero
    {
        private set;
        get;
    }

    void Awake()
    {
        _pool._onHeroClick = OnHeroSelect;
    }

    public void OnHeroSelect(string hero)
    {
        _hero = hero;
        ShowSlot();
    }

    void ShowSlot()
    {
        if(string.IsNullOrEmpty(_hero))
        {
            _selected.gameObject.SetActive(false);
            _empty.SetActive(true);
        }
        else
        {
            _selected.Show(_hero, GameManager.Instance._careerGame._player.GetHeroSkillLevel(_hero));
            _selected.gameObject.SetActive(true);
            _empty.SetActive(false);
        }
    }

    public void Show(string hero)
    {
        _btnDetail.gameObject.SetActive(false);

        _hero = hero;

        _pool.Show(GameManager.Instance._careerGame._player, true);
        if (string.IsNullOrEmpty(hero))
            _pool._heroes.SelectedIndex = -1;
        else
        {
            _pool.RefreshSelectIndex(hero);
        }

        ShowSlot();

        Utility.SetActive(gameObject, true);
    }

    public void Hide()
    {
        Utility.SetActive(gameObject, false);
    }

    public void Diselect()
    {
        if(!string.IsNullOrEmpty(_hero))
        {
            _hero = "";

            _pool._heroes.SelectedIndex = -1;

            ShowSlot();
        }
    }

    void Update()
    {
        if(_pool.PointerIndex >= _pool._characterData.Count && _pool._currentHeroData.Count > 0 && _pool._currentHeroData[_pool.PointerIndex - _pool._characterData.Count].id > 0)
        {
            Utility.SetActive(_btnDetail.gameObject, true);
            if(_research._btnNext.activeSelf)
            {
                _btnDetail.anchoredPosition = new Vector2(-510, 51);
            }
            else
            {
                _btnDetail.anchoredPosition = new Vector2(-255, 51);
            }
        }
        else
        {
            Utility.SetActive(_btnDetail.gameObject, false);
        }

        if (Input.GetMouseButtonDown(1) && _pool._currentHeroData.Count > 0 && UIManager.Instance._UIListTop[UIManager.Instance._UIListTop.Count - 1] is UICareerResearch)
        {
            if (_btnDetail.gameObject.activeSelf)
            {
                int index = _pool.PointerIndex - _pool._characterData.Count;
                if (index >= 0 && index < _pool._currentHeroData.Count)
                {
                    uint id = (uint)_pool._currentHeroData[index].id;
                    UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerChampion, UIManager.CanvasType.top, id);
                }
            }
        }

        ChampionDetailCheck();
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
            for (int i = 0; i < _pool._currentHeroData.Count; i++)
            {
                if (_pool._currentHeroData[i].id == hero)
                {
                    index = i;
                    break;
                }
            }

            if (index > 0)
            {
                index--;
                uint id = (uint)_pool._currentHeroData[index].id;
                UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerChampion, UIManager.CanvasType.top, id);
            }
        }
        else if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            uint hero = (UIManager.Instance._UIListTop[UIManager.Instance._UIListTop.Count - 1] as UICareerChampion)._cfg.ID;
            int index = -1;
            for (int i = 0; i < _pool._currentHeroData.Count; i++)
            {
                if (_pool._currentHeroData[i].id == hero)
                {
                    index = i;
                    break;
                }
            }

            if (index < _pool._currentHeroData.Count - 1)
            {
                index++;
                uint id = (uint)_pool._currentHeroData[index].id;
                UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerChampion, UIManager.CanvasType.top, id);
            }
        }
    }
}
