using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;

public class CSUITacticSetting : SingletonMonoBehaviour<CSUITacticSetting>
{
    public class UITactic
    {
        public int id;
        public bool used;

        public UITactic(int id, bool used)
        {
            this.id = id;
            this.used = used;
        }

        public UITactic(UITactic other)
        {
            this.id = other.id;
            this.used = other.used;
        }
    }

    public class BuyWeapon
    {
        public EMWeapon weapon;
        public int target;
        public BuyWeapon(EMWeapon weapon, int target)
        {
            this.weapon = weapon;
            this.target = target;
        }
    }

    public UIScrollView3 _tacticScroll;
    public Text _tacticTitle;

    public Button[] _ecoBtns;
    public GameObject _ecoCustomBtn;

    public List<List<BuyWeapon>> _ownWeaponList;
    public List<List<BuyWeapon>> _buyWeaponList;

    public List<UITeamMemberHead> _players;

    public CSUITacticPlayerSetting _playerSetting;

    private List<List<UITactic>> _tactics;
    private List<UITactic> _curTactics;

    private List<UITeamTacticFPSManagerItem> _tacticItem;


    private List<EMTeamMember> _members;

    protected int _side;

    private bool _init = false;

    protected override void Awake()
    {
        base.Awake();

        _tacticItem = new List<UITeamTacticFPSManagerItem>();
        _tacticScroll.Init(OnScrollUpdate);

        gameObject.SetActive(false);
    }

    void Init()
    {
        if (!_init)
        {
            _tactics = new List<List<UITactic>>();
            _tactics.Add(new List<UITactic>());
            _tactics.Add(new List<UITactic>());

            List<FpsTacticsData> ct_tactics = CSGameManager.Instance._teamData1.GetAllFpsMapTacticData(CSGameManager.Instance._map._id, CSTeamSide.CT);

            for (int i = 0; i < ct_tactics.Count; i++)
            {
               _tactics[0].Add(new UITactic(ct_tactics[i].tactic._id, ct_tactics[i].GetSetting(FpsTacticSeting.Active))); 
            }

            List<FpsTacticsData> t_tactics = CSGameManager.Instance._teamData1.GetAllFpsMapTacticData(CSGameManager.Instance._map._id, CSTeamSide.T);

            for (int i = 0; i < t_tactics.Count; i++)
            {
                _tactics[1].Add(new UITactic(t_tactics[i].tactic._id, t_tactics[i].GetSetting(FpsTacticSeting.Active)));
            }


            _init = true;
        }
    }

    public void Show()
    {
        Init();

        _side = (int) CSGameManager.Instance._teams[0]._side;

        //战术选择
        RefreshTactics();
        _tacticScroll.Reload(_curTactics.Count);
        _tacticTitle.text = Language.Instance.GetText("STRINGS.UI.SIM_FPS.ROUNDEND.TACTICSETTING") + "(" + Language.Instance.GetText(_side == 0 ? "STRINGS.UI.SIM_FPS.COMMON.ct" : "STRINGS.UI.SIM_FPS.COMMON.t") + ")";

        //购买武器
        OnECOBtnClick(_ecoBtns[0]);
        CSUIBuyWeapon.Instance._init = false;

        //选手
        if (! CSGameManager.Instance._inGameMode)
        {
            if (_members == null)
            {
                _members = new List<EMTeamMember>();
                for (int i = 0; i < 5; i++)
                {
                    _members.Add(GameManager.Instance._game.GetTeamMember( CSGameManager.Instance._teamData1._data.members[i]));
                    _players[i].Show(_members[i]);
                }
            }
        }

        gameObject.SetActive(true);

        CSUIFpsSimMain.Instance.UpdateCameraState();
    }

    public void Confirm()
    {
        if (!ApplyTactics())
        {
            if (GameManager.Exists)
                UIManager.Instance.Command(UIOperation.Show, UIModelName.Dialog, UIManager.CanvasType.fps_top, "", "STRINGS.UI.SIM_FPS.TACTICSETTING.NOTSELECTTACTIC", UIDialogBtnStat.ok, null);
            else
                Debug.LogError(Language.Instance.GetText("word.notselecttactic"));
            return;
        }

        for (int i = 0; i < _ecoBtns.Length; i++)
        {
            if(!_ecoBtns[i].interactable)
            {
                switch (i)
                {
                    case 0:         //默认自动
                        CSGameManager.Instance._teams[0]._playerEcoTypeSetting = CSRoundEcoType.auto;
                        break;
                    case 1:         //ECO
                        CSGameManager.Instance._teams[0]._playerEcoTypeSetting = CSRoundEcoType.eco;
                        break;
                    case 2:         //HalfForceBuy
                        CSGameManager.Instance._teams[0]._playerEcoTypeSetting = CSRoundEcoType.halfForceBuy;
                        break;
                    case 3:         //ForceBuy
                        CSGameManager.Instance._teams[0]._playerEcoTypeSetting = CSRoundEcoType.forceBuy;
                        break;
                    case 4:         //FullBuy
                        CSGameManager.Instance._teams[0]._playerEcoTypeSetting = CSRoundEcoType.fullBuy;
                        break;
                    case 5:         //Custom
                        CSGameManager.Instance._teams[0]._playerEcoTypeSetting = CSRoundEcoType.custom;
                        CSUIBuyWeapon.Instance.Apply(ref _ownWeaponList, ref _buyWeaponList);
                        break;
                }
                break;
            }
        }

        Close();
    }

    public void Close()
    {
        gameObject.SetActive(false);
        CSGameManager.Instance._preMatchSetting = false;
        CSUIFpsSimMain.Instance.UpdateCameraState();
    }

    #region Tactic
    void RefreshTactics()
    {
        _curTactics = new List<UITactic>();
        
        for (int i = 0; i < _tactics[_side].Count; i++)
        {
            _curTactics.Add(new UITactic(_tactics[_side][i]));
        }
    }

    bool ApplyTactics()
    {
        //CSGameManager.Instance._teams[0]._tempTactics = new List<CSTeamTactic>();
        //for (int i = 0; i < _curTactics.Count; i++)
        //{
        //    if (_curTactics[i].used)
        //    {

        //        FpsTacticsData tacticData= CSGameManager.Instance._teamData1.GetFpsMapTacticData(CSGameManager.Instance._map._id, _curTactics[i].id);

        //        if(null != tacticData)
        //            CSGameManager.Instance._teams[0]._tempTactics.Add(tacticData.tactic);
        //        else
        //            Utility.LogError("Connot find tactic id : " + _curTactics[i]);
        //    }
        //}

        //return CSGameManager.Instance._teams[0]._tempTactics.Count > 0;
        return false;
    }

    bool OnScrollUpdate(bool init, int index , GameObject item)
    {
        if(init)
        {
            _tacticItem.Add(item.GetComponent<UITeamTacticFPSManagerItem>());
            return false;
        }

        if (index >= _curTactics.Count)
            return false;

        item.name = index.ToString();

        FpsTacticsData tacticData = CSGameManager.Instance._teamData1.GetFpsMapTacticData(CSGameManager.Instance._map._id, _curTactics[index].id);

        //if (_tacticData.TryGetValue(_curTactics[index], out data))
        {
            bool used = _curTactics[index].used;
            _tacticItem[index].Show(index, tacticData, _curTactics[index].used, false);
            item.transform.Find("inactive").gameObject.SetActive(_curTactics[index].used);
            if (!used)
            {
                item.GetComponent<Image>().color = _tacticItem[index]._normalColor;
            }
            else
            {
                item.GetComponent<Image>().color = _tacticItem[index]._selectColor;
            }
            item.gameObject.SetActive(true);
        }
        //else
        //{
        //    Utility.LogError("Connot find tactic " + _curTactics[index] + " in team's fpsLineupData");
        //}

        return true;
    }

    public void ClearAllTactics()
    {
        for (int i = 0; i < _curTactics.Count; i++)
        {
            _curTactics[i].used = false;
        }
        _tacticScroll.ReloadView();
    }

    public void SelectTacitc(GameObject g)
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);

        int index = int.Parse(g.name);
        _curTactics[index].used = !_curTactics[index].used;
        _tacticScroll.ReloadView();
    }
    #endregion

    #region Eco
    public void OnECOBtnClick(Button b)
    {
        foreach (var btn in _ecoBtns)
        {
            btn.interactable = true;
        }

        b.interactable = false;

        if(b == _ecoBtns[_ecoBtns.Length - 1]) //Select Custom
        {
            _ecoCustomBtn.SetActive(true);
            OnECOCustomClick();
        }
        else
        {
            _ecoCustomBtn.SetActive(false);
        }
    }

    public void OnECOCustomClick()
    {
        CSUIBuyWeapon.Instance.Show();
    }
    #endregion

    #region Player

    public Button _leftPlayer, _rightPlayer;
    int _currentPlayerIndex;

    public void SelectPlayer(int index)
    {
        _leftPlayer.interactable = !(index == 0);
        _rightPlayer.interactable = !(index == 4);

        _currentPlayerIndex = index;
        _playerSetting.Show(index, _members[index]);
    }

    public void LeftPlayer()
    {
        if (_currentPlayerIndex > 0)
        {
            SelectPlayer(--_currentPlayerIndex);
        }
    }

    public void RightPlayer()
    {
        if (_currentPlayerIndex < 4)
        {
            SelectPlayer(++_currentPlayerIndex);
        }
    }

    #endregion

    public void PlayAudioEffect()
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);
    }
}
