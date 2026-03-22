using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using UnityEngine.UI.Extensions;
using System.Linq;


public class UIDrawPlanes : MonoBehaviour
{
    public UITeamMobaEconomicItem _EconomicItem;

    public UILineChart _lineChart;
    private List<Vector2> MyPoints;
    public void ShowPanels()
    {
        MyPoints = new List<Vector2>();
        _lineChart._points = new List<Vector2>();
        foreach (var item in _EconomicItem._pointsList)//拿到所有的点
        {
            MyPoints.Add(item);
        }
        MyPoints = MyPoints.OrderByDescending(u => u.x).ToList();

        for (int i = 0; i < MyPoints.Count; i++)
        {
            _lineChart._points.Add(MyPoints[i]);
        }

    }


    
}
