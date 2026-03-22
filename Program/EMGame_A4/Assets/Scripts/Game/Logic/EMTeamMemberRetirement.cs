using System;
using System.Collections.Generic;

 
/// <summary>
/// 选手退役
/// </summary>
public partial class EMTeamMember
{

    protected int _retirementAge;
    
    /// <summary>
    /// 是否退役
    /// </summary>
    /// <returns></returns>
    public bool HasRetired()
    {
        return _retirementAge > 0;
    }

    /// <summary>
    /// 退役
    /// </summary>
    /// <returns>基于退役选手新生成选手</returns>
    public EMTeamMember Retire(bool createNew = true, bool freeRefresh = false)
    {
        if (!HasRetired())
        {
            if (this.IsPlayerMember())
                GameManager.Instance._game._emailManager.SendMemberRetired(this);

            EMTeam team =  this.GetTeam();
            if(team!=null)
                team.RemoveTeamMember(this._data.id);

            _retirementAge = Age;

            _contractStatus = ContractStatus.Retired;
            _contracts = new List<ContractPlayerData>();
            //_data.teamId = 0;

            GameManager.Instance._game._trainingManager.RemoveTrainingDataByRetire(this); //退役影响训练计�?
            GameManager.Instance._game._transferManager.InflunceFromRetire(this); //退役影响交易市�?
            //TODO 退役影响其他地�?

            //GameManager.Instance._game._teamMember.Remove(this._data.id); //zjq�? 有没有必要把选手从选手库中删掉？？�? 删掉的话很多需要查选手数据的地方可能会报错...
            if (!freeRefresh) //正常退役
            {
                GameManager.Instance._game._retiredMember.Add(_data.id, this);
            }
            else //来自于自由市场轮换的“退役”
            {
                //GameManager.Instance._game._teamMember.Remove(_data.id); //zjq : 移除的话会导致转会记录报错 不移除的话会导致存档无限增大
            }

            //有选手退役时立刻补充进新选手
            if (createNew)
            {
                EMTeamMember newMember = GameManager.Instance._game._regenManager.CreateTeamMember(this);
                newMember._contractStatus = ContractStatus.FreeAgent;
                return newMember;
            }
        }
        else
        {
            Utility.LogError("Repeated recycling : " + _data.id);

            //有选手退役时立刻补充进新选手
            if (createNew)
            {
                EMTeamMember newMember = GameManager.Instance._game._regenManager.CreateTeamMember(this);
                newMember._contractStatus = ContractStatus.FreeAgent;
                return newMember;
            }

        }

        return null;
    }
 
}