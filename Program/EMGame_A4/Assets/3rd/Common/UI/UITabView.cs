using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;

public class UITabView : MonoBehaviour {

    public Button[] _tabs;
    public RectTransform[] _tabViews;

    public Color _colorSelect = new Color(255, 255, 255);
    public Color _colorNormal = new Color(183, 184, 190);

    void OnEnable()
    {
        for (int i = 0; i < _tabs.Length; i++)
        {
            _tabs[i].onClick.RemoveAllListeners();
            Button bt = _tabs[i];
            _tabs[i].onClick.AddListener(delegate() { this.SelectTab(bt); });
            _tabs[i].gameObject.GetComponent<Image>().enabled = false;
            _tabs[i].transform.GetChild(0).GetComponent<Text>().color = _colorNormal;
        }

        SelectTab(_tabs[0]);
    }

    void SelectTab(Button bt)
    {
        for(int i=0;i< _tabs.Length;i++)
        {
            if (bt == _tabs[i])
            {
                _tabViews[i].gameObject.SetActive(true);
                _tabs[i].Select();
                _tabs[i].gameObject.GetComponent<Image>().enabled = true;
                _tabs[i].transform.GetChild(0).GetComponent<Text>().color = _colorSelect;
                _tabs[i].transform.SetAsFirstSibling();
            }
            else
            {
                _tabViews[i].gameObject.SetActive(false);
                _tabs[i].gameObject.GetComponent<Image>().enabled = false;
                _tabs[i].transform.GetChild(0).GetComponent<Text>().color = _colorNormal;
            }
            }
    }

    public void OpenView(int index)
    {
        if(index>=0 && index < _tabs.Length)
            SelectTab(_tabs[index]);
    }
}
