using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class UITeamTacticMOBAItem : MonoBehaviour
{
    public Text _name;
    public GameObject _select;

    public void Show(string name, bool select)
    {
        _name.text = name;
        Utility.SetActive(_select, select);
    }
}
