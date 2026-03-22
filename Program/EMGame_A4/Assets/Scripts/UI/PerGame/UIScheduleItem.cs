using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class UIScheduleItem : MonoBehaviour {

    public Image[] _logoFrame;
    public Image[] _logo;
    public Text[] _teamName;
    public Text _score;
    public Text _startDate;

    public void Show(EMMatch match)
    {
        if (match == null)
            return;
 
        if(_teamName.Length == 2)
        {

        }

    }

}
