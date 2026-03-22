using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class CSUITacticPlayerSetting : MonoBehaviour {

    public Vector2 _pos;
    public UITeamMemberHead _head;
    //public UITeamMemberItemAttribute _ability;

    public Text _position, _k, _d, _a;

    private UITeamTacticFPSInstructionPlayer _playerSetting;

    void Init()
    {
        if(null == _playerSetting)
        {
            _playerSetting = Instantiate((Resources.Load("UIPrefabs/Team/UITeamPlayerInstructionSetting") as GameObject).GetComponent<UITeamTacticFPSInstructionPlayer>());
            _playerSetting.transform.SetParent(transform.GetChild(0));
            _playerSetting.transform.localScale = Vector3.one;
            _playerSetting.transform.SetSiblingIndex(3);
            _playerSetting.GetComponent<RectTransform>().anchoredPosition = _pos;
        }
    }

	public void Show(int index, EMTeamMember member)
    {
        Init();

        _head.Show(member);
        //_ability.Show(member);

        _position.ShowText("fps." + (EMGamePositionFPS)index);

        _k.text = CSGameManager.Instance._teams[0]._players[index]._playerGameStat.kill.ToString();
        _d.text = CSGameManager.Instance._teams[0]._players[index]._playerGameStat.dead.ToString();
        _a.text = CSGameManager.Instance._teams[0]._players[index]._playerGameStat.assist.ToString();

        _playerSetting.Show( CSGameManager.Instance._teamData1._data.fpsLineupData.PositionSetitng[(EMGamePositionFPS)index]);

        gameObject.SetActive(true);
    }
}
