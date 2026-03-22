using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

public class UITeamTacticFPSManager : UIBase
{
    public Button _btnClose;
    public Toggle[] _ctt;

    public UIScrollView2 _tacticScrollView;
    public UITeamTacticFPSMap _map;
    public Text _tacticIntrodution;
    public Text _tacticFamiliarity;
    public Text _tacticTempo;
    public Button _btnActived;

    protected EMTeam _team;
    protected List<int> _tacticKey;
    protected int _currentTacticIndex;

    public class OnClickClose : UnityEvent { }
    public OnClickClose onClickClose = new OnClickClose();

    [HideInInspector]
    public bool _canEditTactic;

    protected override void Awake()
    {
        base.Awake();

        for (int i = 0; i < _ctt.Length; i++)
        {
            _ctt[i].onValueChanged.AddListener(OnCTTToggleChanged);
        }

        _btnClose.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnBtnClose);
        _btnActived.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnBtnActived);
        _tacticScrollView.Init(new UIScrollView2.ItemUpdateDeleget(OnTacticItemUpdate));
    }

    protected override void Update()
    {
        base.Update();
        if(EventModifiers.Shift != 0)
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                _canEditTactic = true;
                OnCTTToggleChanged(true);
            }
        }

    }

    bool OnTacticItemUpdate(bool init, int index, GameObject item)
    {
        if (init)
            return false;

        if (index >= _tacticKey.Count)
            return false;

        int tacticId = _tacticKey[index];
        FpsTacticData tacticData = _team._data.fpsLineupData._fpsTactics[tacticId];

        //if(_currentTacticIndex == index)
        //{
        //    item.GetComponent<UITeamTacticFPSManagerItem>().Show(index, tacticData, true, _canEditTactic);
        //    if (tacticData._used)
        //        _btnActived.transform.GetChild(0).GetComponent<Text>().ShowText("word.inactive");
        //    else _btnActived.transform.GetChild(0).GetComponent<Text>().ShowText("word.active");
        //}
        //else item.GetComponent<UITeamTacticFPSManagerItem>().Show(index, tacticData, false, _canEditTactic);

        item.GetComponent<UITeamTacticFPSManagerItem>().onClickTacticItem.RemoveAllListeners();
        item.GetComponent<UITeamTacticFPSManagerItem>().onClickTacticItem.AddListener(OnClickTacticItem);

        return true;
    }

    void OnClickTacticItem(int tacticId)
    {
        for(int i=0;i< _tacticKey.Count;i++)
        {
            if (_tacticKey[i] == tacticId)
            {
                _currentTacticIndex = i;
                break;
            }
                
        }

        FpsTacticData tacticData = _team._data.fpsLineupData._fpsTactics[tacticId];
        _tacticFamiliarity.text = (tacticData._tacticExperience*100).ToString("F2") +"%";

        LuaManager.CfgFPSTactic cfg = LuaManager.Instance.GetFPSTactic(tacticData._id);
        _tacticIntrodution.ShowText(cfg.description);
        _tacticTempo.ShowText(UITeamTacticFPSManagerItem.tempoText[cfg.tempo]);

        if (tacticData._used)
            _btnActived.transform.GetChild(0).GetComponent<Text>().ShowText("word.inactive");
        else _btnActived.transform.GetChild(0).GetComponent<Text>().ShowText("word.active");

        _map.Show(tacticId);

        //_tacticScrollView.Reload(_tacticKey.Count);
        _tacticScrollView.ReloadView();
    }

    void OnBtnActived()
    {
        int tacticId = _tacticKey[_currentTacticIndex];
        FpsTacticData tacticData = _team._data.fpsLineupData._fpsTactics[tacticId];
        tacticData._used = !tacticData._used;
        //_tacticScrollView.Reload(_tacticKey.Count);
        _tacticScrollView.ReloadView();
    }

    void OnBtnClose()
    {
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.TeamTacticFPSManager, UIManager.CanvasType.top);
        onClickClose.Invoke();
    }

    void OnCTTToggleChanged(bool value)
    {
        for (int i = 0; i < _ctt.Length; i++)
        {
            if (_ctt[i].isOn)
            {
                if (i == 0)//t
                {
                    ShowTactic(_team, true);
                }
                else if (i == 1)//ct
                {
                    ShowTactic(_team, false);
                }
            }
        }
    }

    void ShowTactic(EMTeam team, bool isT)
    {
        _team = team;
        _tacticKey = new List<int>();

        if (isT)
        {
            var tatics = _team._data.fpsLineupData._fpsTactics.Where(n => n.Key < 10000);
            foreach (var t in tatics)
            {
                _tacticKey.Add(t.Key);
            }
        }
        else
        {
            var tatics = _team._data.fpsLineupData._fpsTactics.Where(n => n.Key > 10000);
            foreach (var t in tatics)
            {
                _tacticKey.Add(t.Key);
            }
        }

        _tacticKey.Sort();
        _currentTacticIndex = 0;
        _tacticScrollView.Reload(_tacticKey.Count);
        OnClickTacticItem(_tacticKey[0]);
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        _canEditTactic = false;

        if (argument.Length <= 0)
            return;

        if(argument[0] is EMTeam)
        {
            _team = argument[0] as EMTeam;

            for (int i = 0; i < _ctt.Length; i++)
            {
                _ctt[i].isOn = false;
            }
            _ctt[0].isOn = true;
        }
    }

}
