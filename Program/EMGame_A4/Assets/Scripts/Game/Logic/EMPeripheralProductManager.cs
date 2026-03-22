using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using XL.Game.Language;

[Serializable]
public class PeripheralProductData : ICloneable
{
    [Serializable]
    public class Result
    {
        public float addFans;
        public long addMoney;
        public float addPsychological;
    }

    public int peripheralProductId;
    public int seed;
    public bool selected;
    public int teamMemberId;
    public DateTime startPeripheralTime;
    public DateTime lastSettleTime;
    public List<Result> results = new List<Result>();
    public long expectedIncome;

    public PeripheralProductData(DateTime time, int id, int memberId)
    {
        startPeripheralTime = time;
        lastSettleTime = time;
        peripheralProductId = id;
        teamMemberId = memberId;
        seed = GameManager.Instance._game.CurrentDate.DayOfYear;

        if (teamMemberId != 0)
            expectedIncome = EMPeripheralProductManager.GetIncome(GameManager.Instance._game.GetTeamMember(teamMemberId), peripheralProductId);
    }

    public void Init(DateTime time, int id, int memberId)
    {
        startPeripheralTime = time;
        lastSettleTime = time;
        peripheralProductId = id;
        teamMemberId = memberId;
        seed = GameManager.Instance._game.CurrentDate.DayOfYear;

        if (teamMemberId != 0)
            expectedIncome = EMPeripheralProductManager.GetIncome(GameManager.Instance._game.GetTeamMember(teamMemberId), peripheralProductId);
    }

    public object Clone()
    {
        MemoryStream ms = new MemoryStream();
        BinaryFormatter bf = new BinaryFormatter();
        bf.Serialize(ms, this);
        ms.Seek(0, 0);
        object value = bf.Deserialize(ms);
        ms.Close();
        return value;//this.MemberwiseClone();
    }

    public int GetPayback()
    {
        LuaManager.CfgPeripheralProduct product1 = LuaManager.Instance.GetPeripheralProduct(peripheralProductId);
        int id = product1.paybackId;

        LuaManager.CfgPayback payback = LuaManager.Instance.GetPayback(id);

        System.Random random = new System.Random(seed);
        int index = random.Next(0, payback.value.Length);
        return payback.value[index];
    }

    public int GetPaybackTimes()
    {
        LuaManager.CfgPeripheralProduct product1 = LuaManager.Instance.GetPeripheralProduct(peripheralProductId);
        return product1.paybackTimes;
    }

    public LuaManager.CfgPeripheralProduct GetCfg()
    {
        LuaManager.CfgPeripheralProduct productCfg = LuaManager.Instance.GetPeripheralProduct(peripheralProductId);
        return productCfg;
    }
}

[Serializable]
public class EMPeripheralProductManager
{
    //正在代言
    private List<PeripheralProductData> _peripheralProduct = new List<PeripheralProductData>();

    public List<PeripheralProductData> PeripheralProduct
    {
        get
        {
            int count = UnlockedPeripheralProductSlot.Count;
            while (_peripheralProduct.Count < count)
            {
                _peripheralProduct.Add(new PeripheralProductData(GameManager.Instance._game.CurrentDate, 0, 0));
            }
            return _peripheralProduct;
        }
    }


    //解锁的代言糙位
    private List<int> _unlockedPeripheralProductSlot = new List<int>();
    public List<int> UnlockedPeripheralProductSlot
    {
        get
        {
            if (_unlockedPeripheralProductSlot == null)
                _unlockedPeripheralProductSlot = new List<int>();


            int roomLevel = 0;
            int maxCount = 0;

            while (true)
            {
                LuaManager.CfgRoomFuncData data = LuaManager.Instance.GetFacilityRoomFuncData((int)EMRoomType.PeripheralProducts, roomLevel);

                if (data != null)
                {
                    maxCount = (int)data.value;

                    while (_unlockedPeripheralProductSlot.Count < maxCount)
                    {
                        _unlockedPeripheralProductSlot.Add(roomLevel);
                    }

                    roomLevel++;
                }
                else
                {
                    break;
                }
            }

            return _unlockedPeripheralProductSlot;
        }
    }


    //解锁的代言
    private List<int> _unlockedPeripheralProductID = new List<int>();
    public List<int> UnlockedPeripheralProductID
    {
        get
        {
            if (_unlockedPeripheralProductID == null)
                _unlockedPeripheralProductID = new List<int>();
            return _unlockedPeripheralProductID;
        }
    }


    public void NewGame()
    {

    }

    public void Continue()
    {
        /*
        代言活动的最终总收入 = A * 选手粉丝数 ^ B, 向下取整，最小值1
        A = 0.02,B = 0.6
        每周的收入会根据回报周期分批次通过邮件给玩家
        使用后粉丝 = 使用前粉丝 * （1 - Random（粉丝反感程度范围））
        选手心理消耗根据对应的范围随机立即消耗
        */

        DateTime currentDate = GameManager.Instance._game.CurrentDate;

        List<PeripheralProductData> resultProduct = new List<PeripheralProductData>();

        foreach (var productData in PeripheralProduct)
        {
            if (productData.peripheralProductId == 0 && productData.teamMemberId == 0)
                continue;

            LuaManager.CfgPeripheralProduct productCfg = productData.GetCfg();

            int gaps = productCfg.paybackDay / productCfg.paybackTimes;
            int[] allGaps = new int[productCfg.paybackTimes];
            for (int j = 0; j < allGaps.Length; j++)
            {
                allGaps[j] = gaps;

                if (j > 0)
                    allGaps[j] += allGaps[j - 1];

                if (j == allGaps.Length - 1)
                {
                    allGaps[j] += productCfg.paybackDay - gaps * (productCfg.paybackTimes);
                }
            }

            //代言收益
            TimeSpan settleGap = currentDate - productData.startPeripheralTime;
            bool getMoney = false;
            for (int j = 0; j < allGaps.Length; j++)
            {
                if (settleGap.Days == allGaps[j])
                {
                    getMoney = true;
                    break;
                }
            }

            if (getMoney)
            {
                productData.lastSettleTime = currentDate;
                PeripheralProductData.Result result = new PeripheralProductData.Result();
                productData.results.Add(result);

                //EMTeamMember member = GameManager.Instance._game.GetTeamMember(productData.teamMemberId);
                //if(member==null)
                //    result.addMoney = productData.GetPayback() / productData.GetPaybackTimes();
                //else result.addMoney = GetIncomeBase(member) * productData.GetPayback() / productData.GetPaybackTimes();

                result.addMoney = productData.GetCfg().backMoney / productData.GetPaybackTimes();
                resultProduct.Add(productData.Clone() as PeripheralProductData);
            }

            TimeSpan gap = currentDate - productData.startPeripheralTime;
            if (gap.Days >= productData.GetCfg().paybackDay)
            {
                //已经过期了
                productData.teamMemberId = 0;//已经过期了
                productData.peripheralProductId = 0;
            }
        }

        if (resultProduct.Count > 0)
        {
            GameManager.Instance._game._emailManager.SendPeripheralProductEnd(resultProduct);
        }
    }

    public void AddEndsorement(int memberId, int endsorementId)
    {
        _peripheralProduct.Add(new PeripheralProductData(GameManager.Instance._game.CurrentDate, endsorementId, memberId));
    }

    public PeripheralProductData GetEndsoringProduct(int id)
    {
        for (int i = 0; i < _peripheralProduct.Count; i++)
        {
            if (_peripheralProduct[i].peripheralProductId == id)
            {
                return _peripheralProduct[i];
            }
        }
        return null;
    }

    public PeripheralProductData GetEndsoringProductByMember(int memberId)
    {
        for (int i = 0; i < _peripheralProduct.Count; i++)
        {
            if (_peripheralProduct[i].teamMemberId == memberId)
            {
                return _peripheralProduct[i];
            }
        }
        return null;
    }

    public void InflunceFromTransfer(int member)
    {
        for (int i = _peripheralProduct.Count - 1; i >= 0; i--)
        {
            if (_peripheralProduct[i].teamMemberId == member)
            {
                _peripheralProduct.RemoveAt(i);
            }
        }
    }

    public static long GetIncomeBase(EMTeamMember member)
    {

        //代言活动的最终总收入 = A * 选手粉丝数 ^ B, 向下取整，最小值1
        //A = 0.02,B = 0.6
        float A = 0.27f;
        float B = 0.7f;
        float m = A * Mathf.Pow(member.Followers, B);

        if (m < 1)
            m = 1;

        float endorsementLevel = LuaManager.Instance.GetEndorsementLevel(GameManager.Instance._game._newData.financeLevel);
        m *= endorsementLevel;

        return Convert.ToInt64(m);
    }

    public static int GetIncomeValue(int peripheralProductId)
    {
        LuaManager.CfgPeripheralProduct product1 = LuaManager.Instance.GetPeripheralProduct(peripheralProductId);
        int id = product1.paybackId;

        LuaManager.CfgPayback payback = LuaManager.Instance.GetPayback(id);

        return payback.value[0];
    }

    public static long GetIncome(EMTeamMember member, int peripheralProductId)
    {
        return GetIncomeBase(member) * GetIncomeValue(peripheralProductId);
    }
}

//public void SendPeripheralProduct()
//{

//    _lastSendTime = GameManager.Instance._game.CurrentDate;

//    EmailData em = new EmailData();
//    em.time = GameManager.Instance._game.CurrentDate;
//    em.title = Language.Instance.GetText("word.productendorsement");
//    em.sender = Language.Instance.GetText("word.clubpublicrelationshipmanager");
//    em.category = EmailCategory.Sponsor;
//    em.tpye = EmailType.Endorsement;
//    em.content = Language.Instance.GetText("email.productendorsement");

//    List<PeripheralProductData> datas = new List<PeripheralProductData>();

//    LuaManager.CfgPeripheralProduct product1 = LuaManager.Instance.GetPeripheralProductRandom(1);
//    PeripheralProductData data = new PeripheralProductData();
//    data.peripheralProductId = product1.id;
//    data.seed = GameManager.Instance._game.CurrentDate.DayOfYear;
//    datas.Add(data);

//    LuaManager.CfgPeripheralProduct product2 = LuaManager.Instance.GetPeripheralProductRandom(2);
//    data = new PeripheralProductData();
//    data.peripheralProductId = product2.id;
//    data.seed = GameManager.Instance._game.CurrentDate.DayOfYear;
//    datas.Add(data);

//    LuaManager.CfgPeripheralProduct product3 = LuaManager.Instance.GetPeripheralProductRandom(3);
//    data = new PeripheralProductData();
//    data.peripheralProductId = product3.id;
//    data.seed = GameManager.Instance._game.CurrentDate.DayOfYear;
//    datas.Add(data);

//    em.data = datas;
//    GameManager.Instance._game._emailManager.SendEmail(em,true);
//}
