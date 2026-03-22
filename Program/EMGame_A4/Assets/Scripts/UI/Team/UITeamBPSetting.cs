using UnityEngine;
using System.Collections;

public class UITeamBPSetting : MonoBehaviour
{
    public UITeamBPSettingMoba _mobaSetting;
	
    public void Show(EMTeam team)
    {
        _mobaSetting.Show(team);
    }
}
