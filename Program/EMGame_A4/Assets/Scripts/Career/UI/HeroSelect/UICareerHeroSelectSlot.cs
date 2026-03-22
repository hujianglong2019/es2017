using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UICareerHeroSelectSlot : MonoBehaviour
{
    public GameObject _lock;
    public UICareerChampionItem _item;
    public UICareerHeroSelect _uiSelect;

    protected uint _hero;

	public void Show(string hero, int level = 0)
    {
        _hero = 0;

        if (string.IsNullOrEmpty(hero))
        {
            Utility.SetActive(_lock, true);
            Utility.SetActive(_item.gameObject, false);
        }
        else
        {
            Utility.SetActive(_lock, false);
            Utility.SetActive(_item.gameObject, true);

            uint.TryParse(hero, out _hero);

            _item.Show(hero.ToString(), level);
        }
    }

    public void OnSlotSelect()
    {
        if(_hero > 0)
        {
            _uiSelect.Remove(_hero);
        }
    }
}
