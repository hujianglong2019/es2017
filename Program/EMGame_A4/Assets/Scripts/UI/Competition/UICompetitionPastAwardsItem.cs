using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;

public class UICompetitionPastAwardsItem : MonoBehaviour {

    public Text _award;
    public Text _name;


    public void Show(int index, string award, string name)
    {
        _award.ShowText(award);
        _name.ShowText(name);
    }

}
