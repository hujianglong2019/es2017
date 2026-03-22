using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using System.Collections.Generic;

public class UIStaffMemberEditHeadItem : MonoBehaviour
{
    public Image head;

    public RectTransform selected;

    public UnityAction<int> OnSelected;

    protected int itemIndex;

    void Awake()
    {
        this.GetComponent<Button>().onClick.AddListener(OnClick);
    }

    void OnClick()
    {
        if (OnSelected != null)
            OnSelected(itemIndex);

        selected.gameObject.SetActive(true);
    }

    public void Show(Sprite sprite, int index)
    {
        head.sprite = sprite;
        itemIndex = index;
        selected.gameObject.SetActive(false);
    }

}
