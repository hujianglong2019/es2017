using UnityEngine;
using System.Linq;
using System.Collections.Generic;

public class UITeamMobaEconomicItem : MonoBehaviour
{
    public UITeamEconomicDynamic _economicManager;
    public UIDrawPlanes _darwPlane;
    public Transform _bluePoint;
    public Transform _redPoint;
    public Transform _blueParent;
    public Transform _redParent;
    public Transform _greenPoint;
    public Transform _players;
    [HideInInspector]
    public Dictionary<int, int> NeedPoint;
    [HideInInspector]
    public List<Vector2> _pointsList;
    private float PerMinuteDis = 29.3f;//横向时间一格为10分钟，距离为293
    private float PerGapDis = 0.072f/2;//纵向经济一格2000，距离为72
    private List<MobaCorePlayer> Players;
    private int[] GoldLevel = new int[] { 1000, 3000, 5000, 10000, 20000 };


    public void ShowEconomic()
    {
        Players = new List<MobaCorePlayer>();
        for (int i = 0; i < 5; i++)
        {
            Players.Add(MobaGame.Instance.GetPlayer(0, i));
            Players.Add(MobaGame.Instance.GetPlayer(1, i));
        }

        NeedPoint = new Dictionary<int, int>();
        int lastGap = 0;
        int lastTime = 0;
        float lastXL = 0.0f;
        int maxGap = int.MinValue;
        foreach (var eco in MobaGame.Instance.TimeEconomicGap)//拿由每分钟取点，并把需要的点放入NeedPoint
        {
            if ((lastGap > 0 && eco.Value < 0) || (lastGap < 0 && eco.Value > 0) || eco.Value == 0 )//经济差正负值不同+经济差持平的时候
            {
                if (!NeedPoint.ContainsKey(eco.Key))
                {
                    NeedPoint.Add(eco.Key, eco.Value);//经济差反超的时候取点
                    if (eco.Value > maxGap)
                        maxGap = eco.Value;
                }
                
            }
            if (eco.Key - lastTime > 0)
            {
                float XL = ((eco.Value - lastGap)*PerGapDis) / ((eco.Key - lastTime)*PerMinuteDis);//经济差斜率
                if ((lastXL > 0 && XL < 0) || (lastXL < 0 && XL > 0))//斜率正负值相反的时候取点
                {
                    if (!NeedPoint.ContainsKey(eco.Key))
                    {
                        NeedPoint.Add(eco.Key, eco.Value);
                        if (eco.Value > maxGap)
                            maxGap = eco.Value;
                    }
                }
                lastXL = XL;
            }
            
            lastGap = eco.Value;
            lastTime = eco.Key;

        }

        foreach (var item in MobaGame.Instance.AllEconomicGap)//把由事件产生的点都加入NeedPoint
        {
            if (!NeedPoint.ContainsKey(item.Key))
            {
                NeedPoint.Add(item.Key, item.Value);
                if (item.Value > maxGap)
                    maxGap = item.Value;
            }
            
        }
        //float per = 0;
        //if (maxGap > 10000)
        //    per = (float)maxGap / 10000;
        //if (per < 1)
        //    per = 1;
        _pointsList = new List<Vector2>();
        var dicSort = from objDic in NeedPoint orderby objDic.Value descending select objDic;
        foreach (var eco in dicSort)
        {
            GameObject tempPoint = null;

            if (eco.Value > 0)
            {
                tempPoint = Instantiate(_bluePoint.gameObject, Vector3.zero, Quaternion.identity) as GameObject;
                tempPoint.transform.SetParent(_blueParent);
            }

            else
            {
                if (eco.Value == 0)
                {
                    tempPoint = Instantiate(_greenPoint.gameObject, Vector3.zero, Quaternion.identity) as GameObject;
                    tempPoint.transform.SetParent(_blueParent);
                }
                else
                {
                    tempPoint = Instantiate(_redPoint.gameObject, Vector3.zero, Quaternion.identity) as GameObject;
                    tempPoint.transform.SetParent(_redParent);
                }
            }
            float yDis = 0;
            for (int i = 0; i < GoldLevel.Length; i++)
            {
                if (eco.Value >= 0 && eco.Value < GoldLevel[i])
                {
                    if (i >= 1)
                    {
                        int thisCut = GoldLevel[i] - GoldLevel[i - 1];
                        int MyNumInCut = eco.Value - GoldLevel[i - 1];
                        float mul = (float)MyNumInCut / thisCut;
                        yDis = (i + mul) * 72;
                    }
                    else
                    {
                        float mul = (float)eco.Value / GoldLevel[0];
                        yDis = mul * 72;
                    }
                    break; 
                }
                if (eco.Value < 0 && Mathf.Abs(eco.Value) < GoldLevel[i])
                {
                    if (i >= 1)
                    {
                        int thisCut = GoldLevel[i] - GoldLevel[i - 1];
                        int MyNumInCut = Mathf.Abs(eco.Value) - GoldLevel[i - 1];
                        float mul = (float)MyNumInCut / thisCut;
                        yDis = -(i + mul) * 72;
                    }
                    else
                    {
                        float mul = (float)eco.Value / GoldLevel[0];
                        yDis = mul * 72;
                    }
                    break;
                }
            }
            tempPoint.name = eco.Key.ToString();
            tempPoint.transform.localScale = new Vector3(1f, 1f, 1f);
            tempPoint.SetActive(true);
            tempPoint.GetComponent<RectTransform>().anchoredPosition = new Vector3(PerMinuteDis * eco.Key, yDis, 0);
            Vector2 temp = new Vector2(PerMinuteDis * eco.Key, yDis);
            _pointsList.Add(temp);
            _economicManager.Recycle.Add(tempPoint);
            tempPoint.transform.SetAsLastSibling();
        }
        _darwPlane.ShowPanels();
        transform.GetComponent<RectTransform>().sizeDelta = new Vector2(4.5f * MobaGame.Instance.RealTimeMinute+17, 167);
        ShowPlayers();
    }

    void ShowPlayers()
    {
        float multiple = 1.0f;

        if (MobaUIController.Instance._careerMode)
        {
            Players = Players.OrderByDescending(u => u._mobaPlayerChampionNew.GoldHave).ToList();
            for (int i = 0; i < Players.Count; i++)
            {
                if (i == 0 && Players[i]._mobaPlayerChampionNew.GoldHave > 10000)
                    multiple = Players[0]._mobaPlayerChampionNew.GoldHave / 10000;
                _players.GetChild(i).GetComponent<UITeamEconomicPlayerItem>().ShowPlayerItem(Players[i], multiple);
            }
        }
        else
        {
            Players = Players.OrderByDescending(u => u._mobaPlayerChampion.GoldHave).ToList();
            for (int i = 0; i < Players.Count; i++)
            {
                if (i == 0 && Players[i]._mobaPlayerChampion.GoldHave > 10000)
                    multiple = Players[0]._mobaPlayerChampion.GoldHave / 10000;
                _players.GetChild(i).GetComponent<UITeamEconomicPlayerItem>().ShowPlayerItem(Players[i], multiple);
            }
        }
    }
}
