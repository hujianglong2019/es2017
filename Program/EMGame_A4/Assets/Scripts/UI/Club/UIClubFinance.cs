using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class UIClubFinance : MonoBehaviour
{
    protected EMFinance _finance;
     
    public void Show()
    {
        _finance = GameManager.Instance._game._finance;
    }
}
