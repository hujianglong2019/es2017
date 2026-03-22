using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;
public class HeroBanMove : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public Transform _select;
    private GameObject m_DraggingIcon;


    private Vector2 onBeginDragPosition;

    private RectTransform m_DraggingPlane;

    public void OnBeginDrag(PointerEventData eventData)
    {
        onBeginDragPosition = eventData.position;

    }

    public void OnDrag(PointerEventData data)
    {
        if (m_DraggingIcon != null)
        {
            SetDraggedPosition(data);
        }
        else
        {

            Vector2 tempPosition = data.position;
            if (//((tempPosition.y > onBeginDragPosition.y + 0.5f) || (tempPosition.x > onBeginDragPosition.x + 0.5f)) &&
               //Mathf.Abs(tempPosition.x - onBeginDragPosition.x) < Mathf.Abs(tempPosition.y - onBeginDragPosition.y) &&
               data.pointerCurrentRaycast.gameObject == data.pointerPressRaycast.gameObject)
            {

                creatm_DraggingIcon(data);
            }
            else if (Mathf.Abs(tempPosition.y - onBeginDragPosition.y) > Mathf.Abs(tempPosition.x - onBeginDragPosition.x))
            {
                data.scrollDelta = new Vector2(0, -data.delta.y);
            }
        }
        data.IsScrolling();

    }

    private void SetDraggedPosition(PointerEventData data)
    {
        if (data.pointerEnter != null && data.pointerEnter.transform as RectTransform != null)
            m_DraggingPlane = data.pointerEnter.transform as RectTransform;

        var rt = m_DraggingIcon.GetComponent<RectTransform>();
        Vector3 globalMousePos;
        if (RectTransformUtility.ScreenPointToWorldPointInRectangle(m_DraggingPlane, data.position, data.pressEventCamera, out globalMousePos))
        {
            rt.position = globalMousePos;
            rt.rotation = m_DraggingPlane.rotation;
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (m_DraggingIcon != null)
        {
            int id = int.Parse(m_DraggingIcon.name);
            CalDistance(id);
            Destroy(m_DraggingIcon);
        }
    }

    static public T FindInParents<T>(GameObject go) where T : Component
    {
        if (go == null) return null;
        var comp = go.GetComponent<T>();

        if (comp != null)
            return comp;

        Transform t = go.transform.parent;
        while (t != null && comp == null)
        {
            comp = t.gameObject.GetComponent<T>();
            t = t.parent;
        }
        return comp;
    }

    void creatm_DraggingIcon(PointerEventData data)
    {
        var canvas = FindInParents<Canvas>(gameObject);
        if (canvas == null)
            return;

        m_DraggingIcon = new GameObject("HeroIcon");

        m_DraggingIcon.transform.SetParent(canvas.transform, false);
        m_DraggingIcon.transform.SetAsLastSibling();
        m_DraggingIcon.name = transform.parent.name;
        _select.parent.GetComponent<HeroBanSelect>().OnclickHero(transform.parent.gameObject);
        var image = m_DraggingIcon.AddComponent<Image>();
        CanvasGroup group = m_DraggingIcon.AddComponent<CanvasGroup>();
        group.blocksRaycasts = false;
        //                
        image.sprite = GetComponent<Image>().sprite;
        image.SetNativeSize();

        m_DraggingPlane = transform as RectTransform;

        SetDraggedPosition(data);

    }

    void CalDistance(int id)
    {
        Transform go = null;
        float mini = float.MaxValue;
        int index = 0;
        for (int i = 0; i < _select.parent.GetComponent<HeroBanSelect>().chooseNum; i++)
        {
            if (m_DraggingIcon != null && _select.GetChild(i).gameObject.activeSelf)
            {
                float dis = Vector2.Distance(Camera.main.WorldToScreenPoint(_select.GetChild(i).position), Camera.main.WorldToScreenPoint(m_DraggingIcon.transform.position));
                if (dis < mini)
                {
                    mini = dis;
                    go = _select.GetChild(i);
                    index = i;
                }
            }
        }
        Debug.Log("mini" + mini.ToString());
        if (mini > 50.0f)
            return;
        if (go != null)
        {
            if (go.GetChild(1).gameObject.activeSelf)
            {
                int moveID = int.Parse(go.GetChild(1).name);
                for (int i = 0; i < _select.parent.GetComponent<HeroBanSelect>().thisTimeChoose.Count; i++)
                {
                    if (_select.parent.GetComponent<HeroBanSelect>().thisTimeChoose[i] == moveID)
                        _select.parent.GetComponent<HeroBanSelect>().thisTimeChoose[i] = id;
                }
            }
            else
            {
                if (_select.parent.GetComponent<HeroBanSelect>().thisTimeChoose.Count > index)
                    _select.parent.GetComponent<HeroBanSelect>().thisTimeChoose[index] = id;
                else
                    _select.parent.GetComponent<HeroBanSelect>().thisTimeChoose.Add(id);
            }
            
            go.GetChild(1).gameObject.name = id.ToString();
            transform.parent.GetComponent<HeroIcon>()._isSelected = true;
            _select.parent.GetComponent<HeroBanSelect>().ShowList();
        }
    }
}