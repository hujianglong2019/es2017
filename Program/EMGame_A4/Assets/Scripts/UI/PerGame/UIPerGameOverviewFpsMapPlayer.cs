using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;

public class UIPerGameOverviewFpsMapPlayer : MonoBehaviour
{
    public UIPerGameOverviewFpsMap _map;

    protected RectTransform _parent;
    public Vector3 _startPosition;

    protected Vector3 _startMoustPosition;

    public Text _name;
    public int _index;
    public bool _isT;

    void Awake()
    {
        EventTriggerListener.Get(this.gameObject).onDown = OnDown;
        EventTriggerListener.Get(this.gameObject).onUp = OnUp;
        EventTriggerListener.Get(this.gameObject).onDrag = OnDrag;
        EventTriggerListener.Get(this.gameObject).onEndDrag = OnEndDrag;
        EventTriggerListener.Get(this.gameObject).onEnter = OnEnter;
        EventTriggerListener.Get(this.gameObject).onExit = OnExit;

        _parent = this.transform.parent.transform.GetComponent<RectTransform>();
        _startPosition = this.GetComponent<RectTransform>().anchoredPosition;
    }

    void OnDown(GameObject obj)
    {
       // this.transform.SetParent(UIManager.Instance._canvas);
        this.transform.SetAsLastSibling();

        CanvasScaler scaler = GetComponentInParent<CanvasScaler>();
        Vector3 pos = new Vector2(Input.mousePosition.x * scaler.referenceResolution.x / Screen.width, Input.mousePosition.y * scaler.referenceResolution.y / Screen.height);
        pos.x -= scaler.referenceResolution.x / 2;
        pos.y -= scaler.referenceResolution.y / 2;
        _startMoustPosition = pos;
  
    }

    void OnUp(GameObject obj)
    {

    }

    void OnDrag(GameObject obj)
    {
        CanvasScaler scaler = GetComponentInParent<CanvasScaler>();
        Vector3 pos = new Vector2(Input.mousePosition.x * scaler.referenceResolution.x / Screen.width, Input.mousePosition.y * scaler.referenceResolution.y / Screen.height);
        pos.x -= scaler.referenceResolution.x / 2;
        pos.y -= scaler.referenceResolution.y / 2;

        pos -= _startMoustPosition;

        this.GetComponent<RectTransform>().anchoredPosition = _startPosition + pos;
        _map._dragPlayerIndex = _index;
    }

    void OnEndDrag(GameObject obj)
    {
        _map._dragPlayerIndex = -1;

        UIPerGameOverviewFpsMapPlayer[] player;
        if (_isT)
            player = _map._T;
        else player = _map._CT;

        for(int i=0;i<player.Length;i++)
        {
            if(player[i]._index != _index)
            {
                if(IsOverOtherPlayer(player[i]))
                {
                    ChangePlayer(player[i]);
                    break;
                }
            }
        }

        this.GetComponent<RectTransform>().anchoredPosition = _startPosition;
    }

    bool IsOverOtherPlayer(UIPerGameOverviewFpsMapPlayer p)
    {
        float dis = Vector2.Distance(this.GetComponent<RectTransform>().anchoredPosition, p.GetComponent<RectTransform>().anchoredPosition);

        if (dis < 20)
            return true;

        return false;
    }

    void ChangePlayer(UIPerGameOverviewFpsMapPlayer p)
    {
        Vector3 startP =  p._startPosition;
        p._startPosition = this._startPosition;
        p.GetComponent<RectTransform>().anchoredPosition = p._startPosition;
        this._startPosition = startP;
    }

    void OnEnter(GameObject obj)
    {
       
    }

    void OnExit(GameObject obj)
    {
      
    }
}
