using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UICareerPreMatchPlayerItem : MonoBehaviour
{
    public Text _name, _level;
    public Image _icon;
    public Text _position;
    public Text _stress, _spirit;

    public Button _selectBtn;
    private Button _btnDetail;
    private EMCareerRole _roleData;
    private UICareerTeamMemberSelect _teamMemberSelect;

    private void Awake()
    {
        _btnDetail = GetComponent<Button>();
        if(_btnDetail!=null)
            _btnDetail.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickDetail);

        if(_selectBtn!=null)
            _selectBtn.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickExchange);
    }

    void OnClickDetail()
    {
        if(_roleData!=null)
        {
            if (_roleData is EMCareerOpponent)
            {
                EMTeam team = GameManager.Instance.GetCurrentMatch().Team2;
                EMTeam teamOpp = GameManager.Instance.GetCurrentMatch().Team1;
                UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerTeamMember, UIManager.CanvasType.top, -_roleData.GetGameID(), team._data.members, teamOpp._data.members,false,null);
            }

            else
            {
                EMTeam team = GameManager.Instance.GetCurrentMatch().Team1;
                EMTeam teamOpp = GameManager.Instance.GetCurrentMatch().Team2;
                UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerTeamMember, UIManager.CanvasType.top, _roleData.GetGameID(), team._data.members, teamOpp._data.members, false, null);
            }
        }
    }

    void OnClickExchange()
    {
        _teamMemberSelect = UIManager.Instance.GetareerPlayerSelect();
        _teamMemberSelect.OnSelect = OnSelectTeamMember;
        _teamMemberSelect.ShowTeamMember();
    }

    void OnSelectTeamMember(uint id)
    {
        _teamMemberSelect.Hide();

        uint player = id;
        EMTeam team = GameManager.Instance.GetTeam(0);
        for (int i = 0; i < GameManager.Instance._careerGame._playerTeamMembers.Count; i++)
        {
            if (GameManager.Instance._careerGame._playerTeamMembers[i] == player)
            {
                GameManager.Instance._careerGame._playerTeamMembers[i] = _roleData.GetGameID();
                team._data.members[i] = (int)_roleData.GetGameID();
            }
            else if (GameManager.Instance._careerGame._playerTeamMembers[i] == _roleData.GetGameID())
            {
                GameManager.Instance._careerGame._playerTeamMembers[i] = player;
                team._data.members[i] = (int)player;
            }
        }

        UIManager.Instance.GetUI(UIModelName.CareerPreMatch, UIManager.CanvasType.top).Reopen();
    }

    public void Show(CfgCareerRole role)
    {
        if (null != _name)
            _name.text = XL.Game.Language.Language.Instance.GetText(role._nickName);
        if (null != _level)
        {
            _level.text = "Lv." + role._level;
            _level.color = new Color(255F / 255F, 207F / 255F, 57F / 255F);
        }
        
        if (null != _icon)
            _icon.sprite = role._imageHead;
        if (null != _position)
            _position.text = XL.Game.Language.Language.Instance.GetText("STRINGS.CONFIG.POSITION_MOBA." + role._position.ToString().ToUpper());
    }

    public void Show(EMCareerRole role)
    {
        _roleData = role;

        if (null != _name)
            _name.text = role._nickName;
        if (null != _level)
        {
            _level.text = "Lv." + role._level;
            _level.color = new Color(255F / 255F, 207F / 255F, 57F / 255F);
        }
        if (null != _icon)
            _icon.sprite = role.GetRoleHeadImage();
        if (null != _position)
            _position.text = XL.Game.Language.Language.Instance.GetText("STRINGS.CONFIG.POSITION_MOBA." + role._position.ToString().ToUpper());

        if (null != _spirit)
            _spirit.text = role._spiritCurrent + "/" + role._spiritLimit;
        if (null != _stress)
            _stress.text = role._stressCurrent + "/" + role._stressLimit;
    }

    public void Show(EMTeamMember member)
    {
        _roleData = member._role;

        if (null != _name)
            _name.text = XL.Game.Language.Language.Instance.GetText(member._data.nickName);
        if (null != _level)
        {
            _level.text = "Lv." + member._role._level;
            _level.color = new Color(255F / 255F, 207F / 255F, 57F / 255F);
        }
        if (null != _icon)
            _icon.sprite = member._role.GetRoleHeadImage();
        if (null != _position)
            _position.text = XL.Game.Language.Language.Instance.GetText("STRINGS.CONFIG.POSITION_MOBA." + member._data.position[0]);

        if (null != _spirit)
            _spirit.text = member._role._spiritCurrent + "/" + member._role._spiritLimit;
        if (null != _stress)
            _stress.text = member._role._stressCurrent + "/" + member._role._stressLimit;

        if (null != _selectBtn)
            _selectBtn.name = member._data.id.ToString();
    }
}
