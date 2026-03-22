using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using XL.Game.Language;

public class UICupSchedule : MonoBehaviour
{
    public static float RoundRectWidth = 256, RoundRectHeight = 160;

    public UICup _uiCup;
    public Dropdown _phase, _group;
    public UICupRoundRobin _roundRobin;
    public UICupKnockOut _knockOut, _DETWinner;
    public UICupKnockOutDETLoser _DETLoser;
    public UITipsElement _tips;

    private bool _init;
    private EMCup _cup;
    private LuaManager.CfgCup _cfgCup;

    private int _phaseIndex, _groupIndex;

    void Init()
    {
        if(!_init)
        {
            _phase.onValueChanged.AddListener(OnPhaseChanged);
            _group.onValueChanged.AddListener(OnGroupChanged);
            _init = false;
        }
    }

    public void Show()
    {
        Init();

        _cup = EMCup.GetCup(_uiCup.id);
        _cfgCup = _cup.Const;

        _tips._tip.content = _cfgCup.descriptionRule;

        Dropdown.OptionDataList dropData = new Dropdown.OptionDataList();
        dropData.options = new List<Dropdown.OptionData>();
        for (int i = 0; i < _cfgCup.phaseName.Length; i++)
        {
            dropData.options.Add(new Dropdown.OptionData(Language.Instance.GetText(_cfgCup.phaseName[i])));
        }
        _phase.ClearOptions();
        _phase.AddOptions(dropData.options);

        _phase.value = _cup.phases.Count > 0 ? _cup.phases.Count - 1 : 0;
        OnPhaseChanged(_phase.value);
    }

    void Refresh()
    {
        LuaManager.CfgCupPhase cfgPhase = _cup.PhaseConst(_cfgCup.phase[_phaseIndex][_groupIndex]);
        if(cfgPhase.type == EMCupCompetitionType.KnockOut)
        {
            _roundRobin.gameObject.SetActive(false);
            _DETWinner.gameObject.SetActive(false);
            _DETLoser.gameObject.SetActive(false);
            _knockOut.Show(_cup, _phaseIndex, _groupIndex);
            _knockOut.gameObject.SetActive(true);
        }
        else if(cfgPhase.type == EMCupCompetitionType.DET || cfgPhase.type == EMCupCompetitionType.TIDET)
        {
            _roundRobin.gameObject.SetActive(false);
            _knockOut.gameObject.SetActive(false);
            _DETWinner.Show(_cup, _phaseIndex, _groupIndex);
            _DETLoser.Show(_cup, _phaseIndex, _groupIndex);
            _DETWinner.gameObject.SetActive(true);
            _DETLoser.gameObject.SetActive(true);
        }
        else
        {
            _DETWinner.gameObject.SetActive(false);
            _DETLoser.gameObject.SetActive(false);
            _knockOut.gameObject.SetActive(false);
            _roundRobin.Show(_cup, _phaseIndex, _groupIndex);
            _roundRobin.gameObject.SetActive(true);
        }
    }

    void OnPhaseChanged(int value)
    {
        _phaseIndex = value;

        if (_cfgCup.phase[value].Length > 1)
        {
            Dropdown.OptionDataList dropData = new Dropdown.OptionDataList();
            dropData.options = new List<Dropdown.OptionData>();

            for (int i = 0; i < _cfgCup.phase[value].Length; i++)
            {
                LuaManager.CfgCupPhase cfgPhase = _cup.PhaseConst(_cfgCup.phase[value][i]);
                if(string.IsNullOrEmpty(cfgPhase.groupName))
                    dropData.options.Add(new Dropdown.OptionData(Language.Instance.GetText("STRINGS.UI.CHAMPION.GROUP"+i)));
                else
                    dropData.options.Add(new Dropdown.OptionData(Language.Instance.GetText(cfgPhase.groupName)));
            }

            _group.ClearOptions();
            _group.AddOptions(dropData.options);
            _group.gameObject.SetActive(true);
            if (_group.value == _cfgCup.phase[value].Length -1)
                OnGroupChanged(_cfgCup.phase[value].Length - 1);
            _group.value = _cfgCup.phase[value].Length - 1;
        }
        else
        {
            _group.gameObject.SetActive(false);
            _groupIndex = 0;
            Refresh();
        }
    }

    void OnGroupChanged(int value)
    {
        _groupIndex = value;
        Refresh();
    }
}
