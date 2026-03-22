using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;

public class UIClubGameEndEnduranceItem : MonoBehaviour
{
    public TMPro.TextMeshProUGUI _textMeshName;
    public UIEnduranceBar _endurance;

    public void Show(EMTeamMember member, int addEndurance)
    {
        if (_textMeshName != null)
        {
            _textMeshName.text = "<link=\"ai_teammember:" + member._data.id.ToString() + "\">" + member._data.nickName + "</link>";
        }
        gameObject.SetActive(true);
        _endurance.ShowCostBar(member.enduranceCurrent + -addEndurance, member._data.endurance, addEndurance);
    }
}

