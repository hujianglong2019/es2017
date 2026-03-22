using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections;
using System;

public class UITeamTacticsDevelopInfoHint : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public int _index;
    public UITeamTacticsDevelopInfo _developInfo;

    public void OnPointerEnter(PointerEventData eventData)
    {
        _developInfo.ShowHint(transform, _index);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        _developInfo.HideHint();
    }
}
