using System;
using System.Collections.Generic;


 
public partial class EMTeamMember
{
    //选手有用的效果（Buff） 当前只有 性格 提供
    private Dictionary<EMTeamMemberEffect, List<object[]>> _characterEffectDics;

    public void InitCharacterEffect()
    {
        _characterEffectDics = new Dictionary<EMTeamMemberEffect, List<object[]>>();
        _characterEffectDics = GetCharcterEffectDic();
    }

    public Dictionary<EMTeamMemberEffect, List<object[]>> GetCharcterEffectDic()
    {
        Dictionary<EMTeamMemberEffect, List<object[]>> dic = new Dictionary<EMTeamMemberEffect, List<object[]>>();
        for (int i = 0; i < _data.characteristic.Length; i++)
        {
            LuaManager.CfgTeamMemberCharacteristic character = LuaManager.Instance.GetTeamMemberCharacteristic(_data.characteristic[i]);
            if(null != character && null != character.effect)
            {
                for (int j = 0; j < character.effect.Length; j++)
                {
                    LuaManager.CfgTeamMemberEffect characterEffect = LuaManager.Instance.GetCharacterEffect(character.effect[j]);
                    if (!dic.ContainsKey(characterEffect.type))
                    {
                        List<object[]> list = new List<object[]>();
                        list.Add(characterEffect.param);
                        dic.Add(characterEffect.type, list);
                    }
                    else
                    {
                        dic[characterEffect.type].Add(characterEffect.param);
                    }
                }
            }
        }
        return dic;
    }

    public List<object[]> GetTeamMemberEffect(EMTeamMemberEffect effectType)
    {
        List<object[]> result = new List<object[]>();

        if (null != _characterEffectDics)
        {
            if (_characterEffectDics.ContainsKey(effectType))
            {
                result = _characterEffectDics[effectType];
            }
        }

        return result;
    }

    public bool IsHaveTargetCharacteristic(int characteristic)
    {
        foreach (var item in _data.characteristic)
        {
            if (item == characteristic)
                return true;
        }

        return false;
    }
}