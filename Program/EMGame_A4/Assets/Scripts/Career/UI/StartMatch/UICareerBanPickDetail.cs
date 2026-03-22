using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UICareerBanPickDetail : UICareerBase
{
    public GameObject _titleBan, _titlePick, _titleSkill;
    public List<HeroIcon> _banHeroBlue, _banHeroRed;
    public UIClubIcon _clubBlue, _clubRed;
    public UICareerStartMatchBPPlayer _currentPlayerBlue, _currentPlayerRed;
    public List<UICareerStartMatchBPPlayer> _allPlayerBlue, _allPlayerRed;
    public GameObject _allPlayerBluePanel, _allPlayerRedPanel;
    public UICareerChampionScroll _heroBlue, _heroRed;

    public GameObject _btnConfirm, _btnSelect, _btnSkill, _btnDetail;

    protected UICareerStartMatchBP _bp;
    protected UICareerStartMatchBP.BPState _state;

    protected uint _chooseHero = 0;
    protected bool _selectBlue = true;
    protected int _selectIndex = -1;
    protected int _bluePlayerIndex, _redPlayerIndex;
    protected List<int> _disableHeroes;

    protected override void Awake()
    {
        base.Awake();
    }

    protected override void Update()
    {
        base.Update();

        if (_state != UICareerStartMatchBP.BPState.Finish)
        {
            bool enable = false;
            if (_selectIndex >= 0)
            {
                if (_selectBlue && _selectIndex < _heroBlue._currentHeroData.Count && !_disableHeroes.Contains(_heroBlue._currentHeroData[_selectIndex].id))
                    enable = true;
                if (!_selectBlue && _selectIndex < _heroRed._currentHeroData.Count && !_disableHeroes.Contains(_heroRed._currentHeroData[_selectIndex].id))
                    enable = true;

                Utility.SetActive(_btnSelect, enable);
            }

            Utility.SetActive(_btnConfirm, _chooseHero > 0);
        }

        Utility.SetActive(_btnDetail, (_selectBlue && _selectIndex >= 0) || (!_selectBlue && _selectIndex >= 0));
    }

    protected override void ShowBottomBar()
    {
    }

    protected override void HideBottomBar()
    {
    }

    void ShowBan()
    {
        for (int i = 0; i < _banHeroBlue.Count; i++)
        {
            if (i >= _bp.BanCount)
            {
                Utility.SetActive(_banHeroBlue[i].gameObject, false);
            }
            else
            {
                Utility.SetActive(_banHeroBlue[i].gameObject, true);
            }

            if (i < _bp._banBlue.Count)
            {
                Utility.SetActive(_banHeroBlue[i].Icon.gameObject, true);
                _banHeroBlue[i].Show((uint)_bp._banBlue[i]);
                Utility.SetActive(_banHeroBlue[i].transform.Find("select").gameObject, false);
                // _banHeroBlue[i].GetComponent<Button>().interactable = false;
            }
            else if (_state == UICareerStartMatchBP.BPState.Ban)
            {
                Utility.SetActive(_banHeroBlue[i].Icon.gameObject, false);
                Utility.SetActive(_banHeroBlue[i].transform.Find("select").gameObject, i == _bp._banBlue.Count && _bp._currentBanIndex == 0);
                //_banHeroBlue[i].GetComponent<Button>().interactable = true;
            }
        }

        for (int i = 0; i < _banHeroRed.Count; i++)
        {
            if (i >= _bp.BanCount)
            {
                Utility.SetActive(_banHeroRed[i].gameObject, false);
            }
            else
            {
                Utility.SetActive(_banHeroRed[i].gameObject, true);
            }

            if (i < _bp._banRed.Count)
            {
                Utility.SetActive(_banHeroRed[i].Icon.gameObject, true);
                _banHeroRed[i].Show((uint)_bp._banRed[i]);
                Utility.SetActive(_banHeroRed[i].transform.Find("select").gameObject, false);
            }
            else
            {
                Utility.SetActive(_banHeroRed[i].Icon.gameObject, false);
                Utility.SetActive(_banHeroRed[i].transform.Find("select").gameObject, i == _bp._banRed.Count && _bp._currentBanIndex == 1);
            }
        }
    }

    void ShowCurrent()
    {
        switch(_state)
        {
            case UICareerStartMatchBP.BPState.Ban:
                Transform champion = _titleBan.transform.Find("Champion");
                if (_chooseHero > 0)
                {
                    Utility.SetActive(champion.gameObject, true);
                    champion.GetComponent<Image>().sprite = GameManager.Instance._careerGame._championManager.GetChampion(_chooseHero)._image;
                }
                else
                {
                    Utility.SetActive(champion.gameObject, false);
                }
                break;

            case UICareerStartMatchBP.BPState.Pick:
                _titlePick.GetComponentInChildren<UICareerStartMatchBPPlayer>().Show(_bp._bpDataBlue[_bp.currentMemberIndex], _bp.currentMemberIndex, true);
                _titlePick.GetComponentInChildren<UICareerStartMatchBPPlayer>()._exchange.gameObject.SetActive(false);
                break;
        }
    }

    void ShowClub()
    {
        _clubBlue.ShowIcon(GameManager.Instance.GetCurrentMatch().Team1.GetClub());
        _clubRed.ShowIcon(GameManager.Instance.GetCurrentMatch().Team2.GetClub());
    }

    void Show()
    {
        ShowBan();
        ShowCurrent();

        _currentPlayerBlue.Show(_bp._bpDataBlue[_bluePlayerIndex], _bluePlayerIndex, true);
        _currentPlayerBlue._exchange.gameObject.SetActive(false);
        _currentPlayerRed.Show(_bp._bpDataRed[_redPlayerIndex], _redPlayerIndex, false);
        _currentPlayerRed._exchange.gameObject.SetActive(false);
        for (int i = 0; i < 5; i++)
        {
            _allPlayerBlue[i].Show(_bp._bpDataBlue[i], i, true);
            _allPlayerRed[i].Show(_bp._bpDataRed[i], i, false);
            _allPlayerBlue[i]._exchange.gameObject.SetActive(false);
            _allPlayerRed[i]._exchange.gameObject.SetActive(false);
        }
    }

    void OnSkillSelected()
    {
        EMTeamMember.MemberSkill skill = (UIManager.Instance.GetUI(UIModelName.CareerSkillManage, UIManager.CanvasType.top) as UICareerSkillManage).GetSelectedSkill();
        if (skill == null)
            return;

        _bp._bpDataBlue[_bluePlayerIndex].skill = skill.index;

        Show();
    }

    void OnBlueHeroPoolChange(int value)
    {
        if(_selectBlue)
        {
            _selectIndex = -1;
            _heroBlue._heroes.SelectedIndex = -1;
        }
    }

    void OnRedHeroPoolChange(int value)
    {
        if(!_selectBlue)
        {
            _selectIndex = -1;
            _heroRed._heroes.SelectedIndex = -1;
        }
    }

    public void ChangeBluePlayerIndex(GameObject player)
    {
        int index = int.Parse(player.name);

        if(_bluePlayerIndex != index)
        {
            _bluePlayerIndex = index;

            Show();
            _heroBlue.Show(_bp._bpDataBlue[_bluePlayerIndex].member._role, false);
            _heroBlue.SetDisableHero(_disableHeroes);
        }
    }

    public void ChangeRedPlayerIndex(GameObject player)
    {
        int index = int.Parse(player.name);
        if(_redPlayerIndex != index)
        {
            _redPlayerIndex = index;

            Show();
            _heroRed.Show(_bp._bpDataRed[_redPlayerIndex].member._role, false);
            _heroRed.SetDisableHero(_disableHeroes);
        }
    }

    public void OnHeroSelect(UICareerBanPickDetailHeroSelect hero)
    {
        _selectBlue = hero._isBlue;
        _selectIndex = int.Parse(hero._heroItem.name);

        if(_selectBlue)
        {
            _heroBlue._heroes.SelectedIndex = _selectIndex;
            _heroRed._heroes.SelectedIndex = -1;
        }
        else
        {
            _heroBlue._heroes.SelectedIndex = -1;
            _heroRed._heroes.SelectedIndex = _selectIndex;
        }
    }

    public void OnChooseHero()
    {
        int target = 0;

        if (_selectBlue)
        {
            if (_selectIndex >= _heroBlue._currentHeroData.Count)
                return;

            target = _heroBlue._currentHeroData[_selectIndex].id;
        }
        else
        {
            if (_selectIndex >= _heroRed._currentHeroData.Count)
                return;

            target = _heroRed._currentHeroData[_selectIndex].id;
        }

        if (_disableHeroes.Contains(target))
            return;

        _chooseHero = (uint)target;

        if (_state == UICareerStartMatchBP.BPState.Pick)
        {
            _bp._bpDataBlue[_bp.currentMemberIndex].hero = target;
        }

        Show();
    }

    public void OnChooseSkill()
    {
        UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerSkillManage, UIManager.CanvasType.top, UICareerSkillManage.ManageType.Select, new Action(OnSkillSelected), _bp._bpDataBlue[_bluePlayerIndex].member._role, _bp._bpDataBlue[_bluePlayerIndex].hero);
    }

    public void OnShowHeroWindow()
    {
        uint hero = 0;
        if(_selectBlue)
        {
            if (_selectIndex >= _heroBlue._currentHeroData.Count)
                return;

            hero = (uint)_heroBlue._currentHeroData[_selectIndex].id;
        }
        else
        {
            if (_selectIndex >= _heroRed._currentHeroData.Count)
                return;

            hero = (uint)_heroRed._currentHeroData[_selectIndex].id;
        }

        UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerChampion, UIManager.CanvasType.top, hero);
    }

    public void OnBackClick()
    {
        _bp._suggestion.Show();
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.CareerBanPickDetail, UIManager.CanvasType.top);
    }

    public void OnConfirmClick()
    {
        if (_chooseHero <= 0)
            return;

        switch(_state)
        {
            case UICareerStartMatchBP.BPState.Ban:
                _bp.BanMemberHero((int)_chooseHero);
                break;
            case UICareerStartMatchBP.BPState.Pick:
                _bp.PickMemberHero((int)_chooseHero);
                break;
        }

        UIManager.Instance.Command(UIOperation.Hide, UIModelName.CareerBanPickDetail, UIManager.CanvasType.top);
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        _bluePlayerIndex = _redPlayerIndex = 0;

        _bp = (UICareerStartMatchBP)argument[0];
        _state = _bp.state;

        switch (_state)
        {
            case UICareerStartMatchBP.BPState.Ban:
                Utility.SetActive(_titleBan, true);
                Utility.SetActive(_titlePick, false);
                Utility.SetActive(_titleSkill, false);
                Utility.SetActive(_btnConfirm, true);
                Utility.SetActive(_btnSelect, true);
                Utility.SetActive(_btnSkill, false);
                break;
            case UICareerStartMatchBP.BPState.Pick:
                Utility.SetActive(_titleBan, false);
                Utility.SetActive(_titlePick, true);
                Utility.SetActive(_titleSkill, false);
                Utility.SetActive(_btnConfirm, true);
                Utility.SetActive(_btnSelect, true);
                Utility.SetActive(_btnSkill, false);
                _bluePlayerIndex = _redPlayerIndex = _bp.currentMemberIndex;
                _titlePick.GetComponentInChildren<UICareerStartMatchBPPlayer>()._bp = _bp;
                break;
            case UICareerStartMatchBP.BPState.Finish:
                Utility.SetActive(_titleBan, false);
                Utility.SetActive(_titlePick, false);
                Utility.SetActive(_titleSkill, true);
                Utility.SetActive(_btnConfirm, false);
                Utility.SetActive(_btnSelect, false);
                Utility.SetActive(_btnSkill, !_bp._ready);
                _bluePlayerIndex = _redPlayerIndex = _bp.TeamBlueIndex;
                break;
        }

        _selectBlue = true;
        _selectIndex = -1;
        _chooseHero = 0;

        ShowClub();

        _currentPlayerBlue._bp = _currentPlayerRed._bp = _bp;
        foreach (var player in _allPlayerBlue)
        {
            player._bp = _bp;
        }
        foreach (var player in _allPlayerRed)
        {
            player._bp = _bp;
        }

        _heroBlue.Show(_bp._bpDataBlue[_bluePlayerIndex].member._role, false);
        _heroRed.Show(_bp._bpDataRed[_redPlayerIndex].member._role, false);

        _disableHeroes = new List<int>();
        _disableHeroes.AddRange(_bp._banBlue);
        _disableHeroes.AddRange(_bp._banRed);
        foreach (var item in _bp._bpDataBlue)
        {
            if (item.hero > 0)
                _disableHeroes.Add(item.hero);
        }
        foreach (var item in _bp._bpDataRed)
        {
            if (item.hero > 0)
                _disableHeroes.Add(item.hero);
        }

        _heroBlue.SetDisableHero(_disableHeroes);
        _heroRed.SetDisableHero(_disableHeroes);

        _heroBlue._dropdownFilter.onValueChanged.RemoveListener(OnBlueHeroPoolChange);
        _heroBlue._dropdownCharacter.onValueChanged.RemoveListener(OnBlueHeroPoolChange);
        _heroBlue._dropdownFilter.onValueChanged.AddListener(OnBlueHeroPoolChange);
        _heroBlue._dropdownCharacter.onValueChanged.AddListener(OnBlueHeroPoolChange);
        _heroRed._dropdownFilter.onValueChanged.RemoveListener(OnBlueHeroPoolChange);
        _heroRed._dropdownCharacter.onValueChanged.RemoveListener(OnBlueHeroPoolChange);
        _heroRed._dropdownFilter.onValueChanged.AddListener(OnBlueHeroPoolChange);
        _heroRed._dropdownCharacter.onValueChanged.AddListener(OnBlueHeroPoolChange);

        Show();

        Utility.SetActive(_allPlayerBluePanel, false);
        Utility.SetActive(_allPlayerRedPanel, false);
    }

    protected override bool UpdateHotKey()
    {
        ChampionDetailCheck();

        if (!base.UpdateHotKey())
        {
            return false;
        }

        if(Input.GetKeyDown(KeyCode.Space))
        {
            if (_btnConfirm.activeSelf)
                OnConfirmClick();
            else if (_btnSkill.activeSelf)
                OnChooseSkill();
        }

        else if(Input.GetMouseButtonDown(0))
        {
            Ray ray = UIManager.Instance._uiCamera.ScreenPointToRay(Input.mousePosition);
            RaycastHit hitInfo;
            if (Physics.Raycast(ray, out hitInfo))
            {
                UICareerBanPickDetailHeroSelect target = hitInfo.collider.GetComponent<UICareerBanPickDetailHeroSelect>();
                if(null != target && target._isBlue == _selectBlue)
                {
                    int index = int.Parse(target._heroItem.name);
                    if(index == _selectIndex)
                    {
                        OnChooseHero();
                    }
                }
            }
        }

        else if(Input.GetMouseButtonDown(1))
        {
            Ray ray = UIManager.Instance._uiCamera.ScreenPointToRay(Input.mousePosition);
            RaycastHit hitInfo;
            if (Physics.Raycast(ray, out hitInfo))
            {
                UICareerBanPickDetailHeroSelect target = hitInfo.collider.GetComponent<UICareerBanPickDetailHeroSelect>();
                if (null != target && target._isBlue == _selectBlue)
                {
                    int index = int.Parse(target._heroItem.name);
                    if (index == _selectIndex)
                    {
                        OnShowHeroWindow();
                    }
                }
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
            List<EMTeamMember.MemberSkillData> data = _selectBlue ? _heroBlue._currentHeroData : _heroRed._currentHeroData;
            uint hero = (UIManager.Instance._UIListTop[UIManager.Instance._UIListTop.Count - 1] as UICareerChampion)._cfg.ID;
            int index = -1;
            for (int i = 0; i < data.Count; i++)
            {
                if (data[i].id == hero)
                {
                    index = i;
                    break;
                }
            }

            if (index > 0)
            {
                index--;
                uint id = (uint)data[index].id;
                UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerChampion, UIManager.CanvasType.top, id);
            }
        }
        else if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            List<EMTeamMember.MemberSkillData> data = _selectBlue ? _heroBlue._currentHeroData : _heroRed._currentHeroData;
            uint hero = (UIManager.Instance._UIListTop[UIManager.Instance._UIListTop.Count - 1] as UICareerChampion)._cfg.ID;
            int index = -1;
            for (int i = 0; i < data.Count; i++)
            {
                if (data[i].id == hero)
                {
                    index = i;
                    break;
                }
            }

            if (index < data.Count - 1)
            {
                index++;
                uint id = (uint)data[index].id;
                UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerChampion, UIManager.CanvasType.top, id);
            }
        }
    }
}
