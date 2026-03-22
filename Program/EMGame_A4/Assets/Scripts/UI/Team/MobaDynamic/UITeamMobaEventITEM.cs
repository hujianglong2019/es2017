using UnityEngine;
using System.Collections.Generic;

public class UITeamMobaEventITEM : MonoBehaviour
{
    public UITeamEconomicDynamic _economicManager;
    public Transform _blueBG;
    public Transform _redBG;
    public GameObject _bluePoint;
    public GameObject _redPoint;
    public GameObject _blueTower;
    public GameObject _redTower;

    private float PerMinuteDis = 29.3f;


    public void ShowBlueKillEvent()
    {
        foreach (var EventList in MobaGame.Instance.AllKills)
        {
            bool haveBlue = false;
            bool isBig = false;

            for (int i = 0; i < EventList.Value.Count; i++)
            {
                if (EventList.Value[i].IsBlueTeam)
                    haveBlue = true;
                if (EventList.Value[i].BeKillActor.Count >= 3)
                    isBig = true;
            }
            if (haveBlue)
            {
                GameObject tempPoint;
                tempPoint = Instantiate(_bluePoint, Vector3.zero, Quaternion.identity) as GameObject;
                tempPoint.transform.SetParent(_blueBG);
                tempPoint.name = EventList.Key.ToString();
                tempPoint.transform.localScale = new Vector3(1f, 1f, 1f);
                tempPoint.transform.SetAsLastSibling();
                tempPoint.SetActive(true);
                tempPoint.GetComponent<RectTransform>().anchoredPosition = new Vector3(PerMinuteDis * EventList.Key, 0, 0);
                tempPoint.transform.GetComponent<RectTransform>().sizeDelta = new Vector2(16.0f, 16.0f);
                if (isBig)
                    tempPoint.transform.GetComponent<RectTransform>().sizeDelta = new Vector2(24.0f, 24.0f);
                _economicManager.Recycle.Add(tempPoint);
            }
            
        }
    }

    public void ShowRedKillEvent()
    {
        foreach (var EventList in MobaGame.Instance.AllKills)
        {
            bool haveRed = false;
            bool isBig = false;
            for (int i = 0; i < EventList.Value.Count; i++)
            {
                if (EventList.Value[i].BeKillActor.Count >= 3)
                    isBig = true;
                if (!EventList.Value[i].IsBlueTeam)
                    haveRed = true;
            }
            if (haveRed)
            {
                GameObject tempPoint;
                tempPoint = Instantiate(_redPoint, Vector3.zero, Quaternion.identity) as GameObject;
                tempPoint.transform.SetParent(_redBG);
                tempPoint.name = EventList.Key.ToString();
                tempPoint.transform.localScale = new Vector3(1f, 1f, 1f);
                tempPoint.transform.SetAsLastSibling();
                tempPoint.SetActive(true);
                tempPoint.GetComponent<RectTransform>().anchoredPosition = new Vector3(PerMinuteDis * EventList.Key, 0, 0);
                tempPoint.transform.GetComponent<RectTransform>().sizeDelta = new Vector2(16.0f, 16.0f);
                if (isBig)
                    tempPoint.transform.GetComponent<RectTransform>().sizeDelta = new Vector2(24.0f, 24.0f);
                _economicManager.Recycle.Add(tempPoint);
            }

        }
    }

    public void ShowBlueTowerEvent()
    {
        foreach (var EventList in MobaGame.Instance.AllTowers)
        {
            bool haveBlue = false;
            for (int i = 0; i < EventList.Value.Count; i++)
            {
                if (EventList.Value[i].IsBlueTeam)
                {
                    haveBlue = true;
                    break;
                }
            }

            if (haveBlue)
            {
                GameObject tempTower;
                tempTower = Instantiate(_blueTower, Vector3.zero, Quaternion.identity) as GameObject;
                tempTower.transform.SetParent(_blueBG);
                tempTower.name = EventList.Key.ToString();
                tempTower.transform.localScale = new Vector3(1f, 1f, 1f);
                tempTower.transform.SetAsLastSibling();
                tempTower.SetActive(true);
                tempTower.GetComponent<RectTransform>().anchoredPosition = new Vector3(PerMinuteDis * EventList.Key, 0, 0);
                _economicManager.Recycle.Add(tempTower);
            }

        }
    }

    public void ShowRedTowerEvent()
    {
        foreach (var EventList in MobaGame.Instance.AllTowers)
        {
            bool haveRed = false;
            for (int i = 0; i < EventList.Value.Count; i++)
            {
                if (!EventList.Value[i].IsBlueTeam)
                {
                    haveRed = true;
                    break;
                }
            }
            if (haveRed)
            {
                GameObject tempTower;
                tempTower = Instantiate(_redTower, Vector3.zero, Quaternion.identity) as GameObject;
                tempTower.transform.SetParent(_redBG);
                tempTower.name = EventList.Key.ToString();
                tempTower.transform.localScale = new Vector3(1f, 1f, 1f);
                tempTower.transform.SetAsLastSibling();
                tempTower.SetActive(true);
                tempTower.GetComponent<RectTransform>().anchoredPosition = new Vector3(PerMinuteDis * EventList.Key, 0, 0);
                _economicManager.Recycle.Add(tempTower);
            }

        }
    }
}
