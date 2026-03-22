using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;

public class UICompetitionPastAwardsGroupItem : MonoBehaviour {

    public Text _season;
    public List<UICompetitionPastAwardsItem> _items;

    public void Show(int index,UICompetitionAbout.PastAward award)
    {
        _season.text = award.date;

        foreach(var it in _items)
        {
            it.gameObject.SetActive(false);
        }

        int i = 0;
        foreach(var item in award.awards)
        {
            _items[i].Show(index, item.Key, item.Value);
            _items[i].gameObject.SetActive(true);
            i++;
        }
    }

}
