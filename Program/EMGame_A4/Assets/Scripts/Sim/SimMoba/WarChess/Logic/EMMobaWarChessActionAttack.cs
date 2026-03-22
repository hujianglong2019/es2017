using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class EMMobaWarChessSkillLogData
{
    public EMMobaWarChessRole target;
    public List<string> textHints = new List<string>();
    public List<string> bufferHints = new List<string>();

    public override string ToString()
    {
        string text = "";
        for(int i=0;i< bufferHints.Count;i++)
        {
            text += bufferHints[i];
        }

        for (int i = 0; i < textHints.Count; i++)
        {
            text += textHints[i];
        }

        return text;
    }
}

public class EMMobaWarChessActionAttack : EMMobaWarChessAction
{
    public enum State
    {
        Start,
        Preparing,
        Acting,
        Success,
    }

    public Position2Int _target;
    public uint _skill;

    private CfgCareerTalent _cfgTalent;
    private State _state;

    private float _prepareTime;
    private float _waitTime;

    public EMMobaWarChessActionAttack(EMMobaWarChessRole role) : base(role)
    {
        _role = role;
    }

    public override void OnStart()
    {
        base.OnStart();

        if (_skill == 0)
            _skill = _role._player._mobaPlayerChampionNew._skillAttack;

        _cfgTalent = EMMobaWarChessManager.Instance.GetCfgTalent(_skill);

        //计算技能成功率
        if(null != _cfgTalent)
        {
            _state = State.Start;
        }
        else
        {
            Debug.LogError("Cannot find talent : " + _skill);
        }

        _waitTime = 1;

        //if (_role.IsAuto)
        //{
        //    _waitTime = 0.5f;

        //    return;

        //    List<EMMobaWarChessRole> EnemyInRange = EMMobaWarChessManager.Instance.GetEnemyInMoveRange(_role._player._sideD, _role._x, _role._y, _cfgTalent._range);
        //    EMMobaWarChessManager.Instance._render._mapRender.ShowSkillRange(_role.position, _cfgTalent._range, EnemyInRange);
        //}
    }

    public override bool OnExecute()
    {
        if (null == _cfgTalent)
            return true;

        //if(_state == State.Fail)
        //{
        //    Debug.Log("TODO play fail animation. Fail to launch skill.");
        //    return true;
        //}

        //if(_role.IsAuto && _waitTime>0)
        //{
        //    _waitTime -= Time.deltaTime;
        //    return false;
        //}

        if(_state == State.Start)
        {
            _prepareTime = 0;

            EMMobaWarChessRoleRender render = EMMobaWarChessManager.Instance._render.GetRoleByData(_role);
            if (null != render)
            {
                if (GameManager.Exists && GameManager.Instance._careerGame != null)
                {
                    bool isSkill = GameManager.Instance._careerGame._talentManager.GetTalent(_skill) != null;
                    _prepareTime = render.PlayAttack(_target, isSkill);
                }
                else
                    _prepareTime = render.PlayAttack(_target);
            }

            _state = State.Preparing;
            return false;
        }

        if(_state == State.Preparing)
        {
            _prepareTime -= Time.deltaTime;
            if(_prepareTime > 0)
            {
                return false;
            }
            else
            {
                _state = State.Acting;
            }
        }

        if(_state == State.Acting)
        {
            _state = State.Success;

            EMMobaWarChessRole targetRole = EMMobaWarChessManager.Instance.GetTargetRoleByMapPosition(_target.x, _target.y);
            _role._player._mobaPlayerChampionNew._skillEffect.CheckBattlePreAttack(_role, targetRole, _skill);

            List <EMMobaWarChessSkillLogData> logData = new List<EMMobaWarChessSkillLogData>();
            _role.LaunchSkill(_skill, _target,ref logData);
            _role._player._mobaPlayerChampionNew._skillEffect.CheckBattleAfterAttack(_role, targetRole, _skill);

            EMMobaWarChessRoleRender render = EMMobaWarChessManager.Instance._render.GetRoleByData(_role);
            if (null != render)
            {
                if (logData.Count > 0)
                {
                    foreach (var log in logData)
                    {
                        if (log.bufferHints.Count == 0 && log.textHints.Count == 0)
                            continue;

                        Vector3 position = render.transform.position;
                        if (null != log.target)
                        {
                            position = EMMobaWarChessManager.Instance._render._mapRender.GetPosition(log.target._x, log.target._y);
                        }
                        EMMobaWarChessManager.Instance._render._ui.PopText(log.ToString(), 1, position);
                    }
                }
            }

            _role._player.ChangeSpirit(-_cfgTalent._cost);
        }

        if (_waitTime > 0)
        {
            _waitTime -= Time.deltaTime;
            return false;
        }

        return true;
    }

    public override void OnEnd()
    {
        if(_role.Burst)
        {
            if (_skill == _role._player._mobaPlayerChampionNew._skillAttack && _role.BurstCD <= 0) _role.BurstCD = _role.BurstTime;
        }

        _role.FinishAction();
    }
}
