using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;

public class CSWeapon {

    [Serializable]
    public class CSWeaponData : EMData
    {
        public EMWeapon name;
        public EMWeaponType type;
        public float damage;
        public float FireRate;
        public float HitModifier;
        public float ArmorRadio;
        public float RangeModifier;
        public int Bullets;
        public int KillAward;
        public int Price;
        public CSTeamSide Side;
        public int AI;
        public int AttackTicks;

        public string nameStr { get { return name.ToString(); } }        

        //距离：3格以内近战，4 - 7格中距离，8格以上远距离，斜线需要计算实际长度
        public float GetDps(float dis)
        {
            return damage * Mathf.Pow(RangeModifier , (dis / 12.7f));
        }

        public float GetAP()
        {
            return ArmorRadio;
        }

        public float GetHeadshot()
        {
            return 0;
        }

    }
 
    public static int GetWeaponCost(EMWeapon name, CSTeamSide side)
    {
        int cost = 0;

        if(LuaManager.Instance._weaponDic.ContainsKey(name))
        {
            cost = LuaManager.Instance._weaponDic[name].Price;
        }

        return cost;
    }

    public static Dictionary<EMWeapon, CSWeapon.CSWeaponData> GetAllWeaponData()
    {
        return LuaManager.Instance._weaponDic;
    }

    public static CSWeaponData GetWeaponData(EMWeapon name)
    {
        CSWeaponData data = null;

        if (LuaManager.Instance._weaponDic.ContainsKey(name))
        {
            data = LuaManager.Instance._weaponDic[name];
        }

        return data;
    }

    public static CSWeaponData GetWeaponDataById(int id)
    {
        CSWeaponData data = null;

        foreach(var weapon in LuaManager.Instance._weaponDic)
        {
            if((int)weapon.Key == id)
            {
                return weapon.Value;
            }
        }

        return data;
    }

    public static bool IsPrimary(EMWeapon weapon)
    {
        return IsPrimary((int)weapon);
    }

    public static bool IsPrimary(int weapon)
    {
        return (weapon > 0 && weapon <= 400) || (weapon > 500 && weapon < 1000);
    }

    public static bool IsPositol(EMWeapon weapon)
    {
        return IsPositol((int)weapon);
    }

    public static bool IsPositol(int weapon)
    {
        return weapon > 400 && weapon <= 500;
    }

    public static bool IsItem(EMWeapon weapon)
    {
        return IsItem((int)weapon);
    }

    public static bool IsItem(int weapon)
    {
        return weapon > 1000;
    }
}
