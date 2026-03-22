using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScrollViewTest : MonoBehaviour {

    public UIScrollView2 _nextDayItems;


    private void Awake()
    {
        _nextDayItems.Init(new UIScrollView2.ItemUpdateDeleget(OnUpdateNextDayItem));
        _nextDayItems.Reload(10);
    }

    bool OnUpdateNextDayItem(bool init, int index, GameObject obj)
    {
        if (init)
            return false;

        if (index >= 10)
            return false;

        obj.SetActive(true);

        return true;
    }
}
