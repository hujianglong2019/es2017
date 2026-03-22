using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class UITeamTacticsDevelopInfoFpsItem : MonoBehaviour
{
    public RectTransform _top;
    public RectTransform _average;
    public RectTransform _myLevel;
    public Text _title;

    private float _width;
    private float _height;

    void Awake()
    {
        _width = this.GetComponent<LayoutElement>().preferredWidth;
        _height = this.GetComponent<LayoutElement>().preferredHeight;
    }

    public void Show(UIFpsMapEditorSelect.CfgFpsMap mapdata,float highLevel,float averageLevel,float myLevel)
    {
        Utility.SetActive(this.gameObject, true);

        if (mapdata!=null)
        {
            _title.ShowText(mapdata.mapName);
        }
        else
        {
            _title.ShowText("word.all");
        }

        _average.sizeDelta = new Vector2(_width, _height * averageLevel / highLevel);
        _myLevel.localScale = new Vector3(1, myLevel/ highLevel, 1);
    }
}
