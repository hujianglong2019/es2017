using UnityEngine;
using System.Collections;

public class UIStaffObserverInvestigate : MonoBehaviour
{
    public UIStaffObserverInvestigateItem[] _items;

    public void Show(EMStaff staff)
    {
        EMStaffObserver observer = staff as EMStaffObserver;
        for (int i = 0; i < _items.Length; i++)
        {
            _items[i].Show(observer);
        }
    }
}
