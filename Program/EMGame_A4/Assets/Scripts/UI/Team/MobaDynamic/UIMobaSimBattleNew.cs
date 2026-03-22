using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XL.Game.Language;

public class UIMobaSimBattleNew : MonoBehaviour
{
    public Text _title;
    public UIScrollViewLayoutGroup _self, _op;
    public Button _btnConfirm, _btnAttack, _btnBack;

    public bool IsPlayerAttack
    {
        get
        {
            return _mobaEvent._team == _game._myTeamIndex;
        }
    }

    protected MobaCoreGame _game;
    protected MobaEvent _mobaEvent;
    protected List<MobaCorePlayer> _selfPlayers, _opPlayers;

    protected bool _simBattle; //直接模拟完成战棋战斗

    void Awake()
    {
        _btnConfirm.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, StartBattle);
        _btnAttack.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, StartBattle);
        _btnBack.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, ExitBattle);
    }

    public void Show(MobaCoreGame game, MobaEvent mobaEvent)
    {
        _game = game;
        _mobaEvent = mobaEvent;

        _selfPlayers = new List<MobaCorePlayer>();
        _opPlayers = new List<MobaCorePlayer>();

        if (IsPlayerAttack)
        {
            foreach (var member in mobaEvent._membersAttack)
            {
                _selfPlayers.Add(game._teams[0]._players[(int)member]);
            }
            foreach (var member in mobaEvent._membersDefence)
            {
                _opPlayers.Add(game._teams[1]._players[(int)member]);
            }
        }
        else
        {
            foreach (var member in mobaEvent._membersDefence)
            {
                _selfPlayers.Add(game._teams[0]._players[(int)member]);
            }
            foreach (var member in mobaEvent._membersAttack)
            {
                _opPlayers.Add(game._teams[1]._players[(int)member]);
            }
        }

        _title.text = string.Format((IsPlayerAttack ? Language.Instance.GetText("STRINGS.UI.SIM_MOBA.SIMBATTLE.BATTLETITLE_SELF") : Language.Instance.GetText("STRINGS.UI.SIM_MOBA.SIMBATTLE.BATTLETITLE_OP")),
            Language.Instance.GetText("STRINGS.UI.SIM_MOBA.SIMBATTLE." + mobaEvent._lane.ToString()), Language.Instance.GetText("STRINGS.UI.SIM_MOBA.SIMBATTLE." + mobaEvent._type.ToString()));

        _self.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnSelfPlayerItemUpdate), _selfPlayers.Count);
        _op.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnOpPlayerItemUpdate), _opPlayers.Count);

        _simBattle = true;

        //大后期战斗不能模拟跳过
        if (MobaGame.Instance.EventController.DeepLate)
        {
            _simBattle = false;
        }
        else
        {
            //根据战略重点选择性play战棋战斗
            switch (game._teams[0]._team._data.Key_Period)
            {
                case 0: //重点是前期，只打前期和大后期玩家选手参战的战斗
                    if (MobaGame.Instance.EventController.period == MobaEventController.Period.Early)
                    {
                        foreach (var member in _selfPlayers)
                        {
                            if (member._teamMember._data.id == 0)
                            {
                                _simBattle = false;
                                break;
                            }
                        }
                    }
                    break;
                case 1: //重点是中期， 只打中期和大后期玩家选手参战的战斗
                    if (MobaGame.Instance.EventController.period != MobaEventController.Period.Early)
                    {
                        foreach (var member in _selfPlayers)
                        {
                            if (member._teamMember._data.id == 0)
                            {
                                _simBattle = false;
                                break;
                            }
                        }
                    }
                    break;
            }
        }

        if(mobaEvent._type == MobaEventController.EventType.Combat)
        {
            Utility.SetActive(_btnConfirm.gameObject, true);
            Utility.SetActive(_btnAttack.gameObject, false);
            Utility.SetActive(_btnBack.gameObject, false);
        }
        else
        {
            if(IsPlayerAttack)
            {
                _btnAttack.GetComponentInChildren<Text>().ShowText(_simBattle ? "STRINGS.UI.CAREERUI.BATTLE.ATTACK_RESULT" : "STRINGS.UI.CAREERUI.BATTLE.ATTACK");

                Utility.SetActive(_btnConfirm.gameObject, false);
                Utility.SetActive(_btnAttack.gameObject, true);
                Utility.SetActive(_btnBack.gameObject, true);
            }
            else
            {
                Utility.SetActive(_btnConfirm.gameObject, true);
                Utility.SetActive(_btnAttack.gameObject, false);
                Utility.SetActive(_btnBack.gameObject, false);
            }
        }

        MobaGame.Instance.ShowBlurEffect(true);
    }

    bool OnSelfPlayerItemUpdate(int index, GameObject item)
    {
        if (index >= _selfPlayers.Count)
            return false;

        item.name = index.ToString();
        item.GetComponent<MobaUIPlayerInfo>().GameInit(_selfPlayers[index], true);

        return true;
    }

    bool OnOpPlayerItemUpdate(int index, GameObject item)
    {
        if (index >= _opPlayers.Count)
            return false;

        item.name = index.ToString();
        item.GetComponent<MobaUIPlayerInfo>().GameInit(_opPlayers[index], true);

        return true;
    }

    void StartBattle()
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.Career_UI_BattleAttack, false, 0);
        AudioManager.Instance.PlayMusic(AudioNameEnum.mobaBg,true,0,0);
        AudioManager.Instance.PlayMusic(AudioNameEnum.Career_UI_BattleBg, true,0,1);
        UITeamDetailsDynamicManager.Instance.HideBattle();

        //Debug.Log("TODO 进入战棋模式...");
        MobaUIMain.Instance.gameObject.SetActive(false);
        //MobaGame.Instance._gameRender.gameObject.SetActive(false);
        EMMobaWarChessManager.Instance.Show(true);
        EMMobaWarChessManager.Instance._teamControll = _game._teams[0]._team._data.Control_Setting == 1;
        EMMobaWarChessManager.Instance.Init(_game._random, _selfPlayers, _opPlayers, _mobaEvent, _simBattle);
    }

    void ExitBattle()
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.Career_UI_BattleAttack, false, 0);
        _mobaEvent._state = MobaEvent.State.Finish;

        UITeamDetailsDynamicManager.Instance.HideBattle();

        MobaUIController.Instance.gameObject.SetActive(true);

        if (MobaGame.Exists)
        {
            MobaGame.Instance._bPlay = true;
            MobaGame.Instance.ShowBlurEffect(false);
        }
    }

    public void OnSelfPlayerClick(GameObject item)
    {
        int index = int.Parse(item.name);

        List<int> ids = new List<int>();
        List<int> idsOppent = new List<int>();
        for (int i = 0; i < _selfPlayers.Count; i++)
        {
            ids.Add(_selfPlayers[i]._teamMember._data.id);
        }
        for (int i = 0; i < _opPlayers.Count; i++)
        {
            idsOppent.Add(_opPlayers[i]._teamMember._data.id);
        }

        UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerTeamMember, UIManager.CanvasType.moba_top, _selfPlayers[index]._teamMember._data.id, ids, idsOppent, true, null);
        (UIManager.Instance.GetUI(UIModelName.CareerTeamMember, UIManager.CanvasType.moba_top) as UICareerTeamMember).OnChangeToHeroClick();
    }

    public void OnOpPlayerClick(GameObject item)
    {
        int index = int.Parse(item.name);

        List<int> ids = new List<int>();
        List<int> idsOppent = new List<int>();
        for (int i = 0; i < _selfPlayers.Count; i++)
        {
            idsOppent.Add(_selfPlayers[i]._teamMember._data.id);
        }
        for (int i = 0; i < _opPlayers.Count; i++)
        {
            ids.Add(_opPlayers[i]._teamMember._data.id);
        }

        UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerTeamMember, UIManager.CanvasType.moba_top, _opPlayers[index]._teamMember._data.id, ids, idsOppent, true, null);
        (UIManager.Instance.GetUI(UIModelName.CareerTeamMember, UIManager.CanvasType.moba_top) as UICareerTeamMember).OnChangeToHeroClick();
    }
}
