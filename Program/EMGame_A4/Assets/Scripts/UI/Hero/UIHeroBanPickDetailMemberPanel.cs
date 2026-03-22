using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections;
using System;

public class UIHeroBanPickDetailMemberPanel : MonoBehaviour, IPointerClickHandler
{
    public GameObject _target;

    public void OnPointerClick(PointerEventData eventData)
    {
        _target.SetActive(false);
    }

    void LateUpdate ()
    {
	    if(Input.GetMouseButton(1))
        {
            _target.SetActive(false);
        }
	}
}
