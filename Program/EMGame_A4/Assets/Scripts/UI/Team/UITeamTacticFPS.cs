using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class UITeamTacticFPS : MonoBehaviour
{
    [HideInInspector]
    public EMTeam _team;

    public Button _btnTacticManager;
    public UITeamTacticFPSInstructionTeam _instructionTeam;
    public UITeamTacticFPSMap _map;
    public UITeamTacticFPSLineup _lineup;

    void Awake()
    {
        _btnTacticManager.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickTacticManager);
    }

    void OnClickTacticManager()
    {
        UIManager.Instance.Command(UIOperation.Show, UIModelName.TeamTacticFPSManager,UIManager.CanvasType.top, _team);
    }

    public void Show(EMTeam team)
    {
        _team = team;
        _instructionTeam.Show(_team);
        _lineup.Show(_team, 0, true);
    }
}
