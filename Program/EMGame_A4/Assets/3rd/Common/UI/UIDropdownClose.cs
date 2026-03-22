using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System;

public class UIDropdownClose : MonoBehaviour,  IPointerClickHandler{

    private Dropdown _dropdown;

    void Awake()
    {
        _dropdown = GetComponent<Dropdown>();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if(null != _dropdown)
        {
            Transform dropdownList = _dropdown.transform.Find("Dropdown List");
            if (null != dropdownList && dropdownList.gameObject.activeSelf)
            {
                _dropdown.Hide();
            }
        }
    }
}
