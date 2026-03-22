using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;
public class HeroPositionMove : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public Transform Members;
    public Transform _member;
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
            int id = _member.GetSiblingIndex();//pos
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
        m_DraggingIcon.name = gameObject.name;
        var image = m_DraggingIcon.AddComponent<Image>();
        CanvasGroup group = m_DraggingIcon.AddComponent<CanvasGroup>();
        group.blocksRaycasts = false;
        // 
        UIHeroPoolItem hero = GetComponent<UIHeroPoolItem>();
        if (null != hero)
        {
            image.sprite = hero._icon.sprite;
        }
        else
        {
            image.sprite = GetComponent<Image>().sprite;
        }
        image.SetNativeSize();

        m_DraggingPlane = transform as RectTransform;

        SetDraggedPosition(data);

    }

    void CalDistance(int id)
    {
        Transform go = null;
        float mini = float.MaxValue;
        int unactiveID = 0;//被换的member pos
        for (int i = 0; i < 5; i++)
        {
            if (m_DraggingIcon != null)
            {
                float dis = Vector2.Distance(Camera.main.WorldToScreenPoint(Members.GetChild(i).GetChild(0).Find("HeroIcon").position), Camera.main.WorldToScreenPoint(m_DraggingIcon.transform.position));
                if (dis < mini)
                {
                    mini = dis;
                    go = Members.GetChild(i);
                    unactiveID = i;
                }
            }
        }
        if (mini > 50.0f || unactiveID == id)
            return;
        if (go != null)
        {
            int activeID = id;//主动换的member pos即拖动的；

            List<UIHeroBanPick.BPData> blueMemberHeros = UIHeroBanPick.BPManagerInstance._bpDataBlue;
            if (activeID < 5 && activeID >= 0)
            {
                int temp = blueMemberHeros[activeID].hero;
                blueMemberHeros[activeID].hero = blueMemberHeros[unactiveID].hero;
                blueMemberHeros[unactiveID].hero = temp;
                UIHeroBanPick.BPManagerInstance.AutoSelectSkill(blueMemberHeros[activeID]);
                UIHeroBanPick.BPManagerInstance.AutoSelectSkill(blueMemberHeros[unactiveID]);
                UIHeroBanPick.BPManagerInstance.ResetScrollMember();
            }

        }
    }
}