using UnityEngine;
using UnityEngine.UI;
using System;

public class UIStaffAbility : MonoBehaviour
{
    public GameObject _FPSNames, _MOBANames;
    public Text[] _abilityNums;
    public RectTransform[] _abilitySliders; 

    public void Show(EMStaff staff)
    {
        if(null != _FPSNames)
            _FPSNames.SetActive(staff._data.game == EMGameType.FPS);
        if(null != _MOBANames)
            _MOBANames.SetActive(staff._data.game == EMGameType.MOBA);

        for (int i = 0; i < staff._data.ability.Length; i++)
        {
            _abilityNums[i].text = staff._data.ability[i].ToString();
            _abilitySliders[i].localScale = new Vector3(staff._data.ability[i] / 100, 1, 1);
        }
    }
}
