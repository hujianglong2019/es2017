using UnityEngine;
using System.Collections.Generic;

public class UITeamMemberExperience : MonoBehaviour
{
    public UIExpBar _expBar;

	public void Show(EMTeamMember member)
    {
        _expBar.ShowBar(member.experienceCurrent, member._data.experienceMax);
    }
}
