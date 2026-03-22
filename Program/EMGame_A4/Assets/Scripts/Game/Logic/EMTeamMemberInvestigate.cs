using System;
using System.Collections.Generic;


 
public partial class EMTeamMember
{
    private float _knowledgeCurrent, _knowledgePotential;

    public float knowledgeCurrent { get { return _knowledgeCurrent; } }
    public float knowledgePotential { get { return _knowledgePotential; } }
    public float Knowledge
    {
        get
        {
            if (_data.teamId > 0)
            {
                if (GameManager.Instance._game.IsPlayerTeam(_data.teamId))
                {
                    _knowledgeCurrent = 1;
                    _knowledgePotential = 1;
                }
                else if (_knowledgeCurrent + _knowledgePotential == 0)
                {
                    AddKnowledge(LuaManager.Instance.GetAIPlayerCurrentUnderstanting(), LuaManager.Instance.GetAIPlayerPotentialUnderstanting());
                }
            }

            return (_knowledgeCurrent + _knowledgePotential) / 2;
        }
    }

    public float[] AbilityRandomMin
    {
        get
        {
            System.Random random = new System.Random(_data.id);
            float[] abilityRandomMin = new float[_data.abilityNew.Length];
            for (int i = 0; i < _data.abilityNew.Length; i++)
            {
                abilityRandomMin[i] = (int)(_data.abilityNew[i] * Utility.Random(random, 0.9f, 1.1f) + Utility.Random(random, -25, -10));
                if (abilityRandomMin[i] < 1)
                    abilityRandomMin[i] = 1;
            }
            return abilityRandomMin;
        }
    }
    public float[] AbilityRandomMax
    {
        get
        {
            System.Random random = new System.Random(_data.id);
            float[] abilityRandomMax = new float[_data.abilityNew.Length];
            for (int i = 0; i < _data.abilityNew.Length; i++)
            {
                abilityRandomMax[i] = (int)(_data.abilityNew[i] * Utility.Random(random, 0.9f, 1.1f) + Utility.Random(random, 5, 15));
                if (abilityRandomMax[i] > 100)
                    abilityRandomMax[i] = 100;
            }
            return abilityRandomMax;
        }
    }
    public List<int> AbilityClearIndex //决定有几条是确定的:了解条数=当前了解百分比 * 总条数
    {
        get
        {
            System.Random random = new System.Random(_data.id);
            List<int> abilityClearIndex = new List<int>();
            int clearNum = (int)(_knowledgeCurrent * _data.abilityNew.Length);
            while (abilityClearIndex.Count < clearNum)
            {
                int index = Utility.Random(random, 0, _data.abilityNew.Length);
                if (!abilityClearIndex.Contains(index))
                {
                    abilityClearIndex.Add(index);
                }
            }
            return abilityClearIndex;
        }
    }
    public bool PersonalityClear { get { return Knowledge >= 0.7f; } }//相性:总了解程度达到70%
    public bool EnduranceClear { get { return Knowledge >= 0.3f; } }//耐力:总了解程度30%
    public bool CharacteristicClear { get { return Knowledge >= 0.5f; } }//特性:总了解程度50%
    public bool UpgradeClaimClear { get { return _knowledgePotential >= 0.1f; } }//潜力突破:潜力了解达到10%
    public List<int> UpgradeClearIndex //潜力突破条件 决定有几条是确定的:了解条数=潜力了解百分比 * 总条数
    {
        get
        {
            List<int> upgradeClearIndex = new List<int>();
            int clearNum = (int)(_knowledgePotential * _data.upgradeClaim.Length);
            for (int i = 0; i < clearNum; i++)
            {
                upgradeClearIndex.Add(i);
            }
            return upgradeClearIndex;
        }
    }
    public bool ContractClaimClear { get { return Knowledge >= 0.1f || _attitudeValue[0].Count > 0; } } //对合同的要求:总了解程度10%或谈判过一次之后 

    public void AddKnowledge(float current, float potential)
    {
        if (_knowledgeCurrent >= 1 && _knowledgePotential >= 1)
            return;

        _knowledgeCurrent += current;
        _knowledgePotential += potential;

        if (_knowledgeCurrent > 1) _knowledgeCurrent = 1;
        if (_knowledgePotential > 1) _knowledgePotential = 1;
    }
}