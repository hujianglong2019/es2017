using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class UIEmailContentGameEndResultStatItem : MonoBehaviour {

	public TMPro.TextMeshProUGUI _textMeshName;
    public Text _k, _d, _a;

    public void Show(int teamIndex, int memberIndex, EMMatch.DMatchResultPerson result, bool[] highLight)
    {
        EMTeamMember member = MobaGame.Exists ? MobaGame.Instance.GetPlayer(teamIndex,memberIndex)._teamMember : GameManager.Instance._game.GetTeamMember(result.teamMemberId);
        _textMeshName.text = "<link=\"ai_teammember:" + result.teamMemberId.ToString() + "\">" + member._data.nickName + "</link>";
        _k.text = result.kill.ToString();
        _d.text = result.dead.ToString();
        _a.text = result.assist.ToString();

        _k.color = highLight[0] ? Color.yellow : Color.white;
        _d.color = highLight[1] ? Color.yellow : Color.white;
        _a.color = highLight[2] ? Color.yellow : Color.white;
    }
}
