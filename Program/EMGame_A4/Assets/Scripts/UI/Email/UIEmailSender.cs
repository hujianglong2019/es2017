using UnityEngine;
using UnityEngine.UI;
using XL.Game.Language;
using System;

public class UIEmailSender : MonoBehaviour
{
    public Text _emailTitle;
    public Image _iconOhter;
    public UITeamMemberHead _iconMember;
    public UIStaffHead _iconStaff;
    public UIClubIcon _iconClub;
    public Text _sender;
    public Image _bg;

    public Color _bgColor = new Color(39 / 255f, 67 / 255f, 81 / 255f, 1);

    public void Show(string emailtitle, string sender, Sprite sendericon = null)
    {
        _emailTitle.ShowText(emailtitle);
        _bg.color = _bgColor;
        if (sender.Contains("Secretary") || sender.Contains("SECRETARY"))
        {
            Utility.SetActive(_iconOhter.gameObject, false);
            Utility.SetActive(_iconStaff.gameObject, true);
            Utility.SetActive(_iconMember.gameObject, false);
            Utility.SetActive(_iconClub.gameObject, false);

            _iconStaff.Show(GameManager.Instance._game.Secretary);
            _sender.text = Language.Instance.GetText("STRINGS.UI.EMAIL.COMMON.ADDRESSER") + ":" + Language.Instance.GetText(GameManager.Instance._game.Secretary._data.name);
        }
        else if (sender.StartsWith("Member"))
        {
            Utility.SetActive(_iconOhter.gameObject, false);
            Utility.SetActive(_iconStaff.gameObject, false);
            Utility.SetActive(_iconMember.gameObject, true);
            Utility.SetActive(_iconClub.gameObject, false);

            int id = 0;
            int.TryParse(sender.Substring(6, sender.Length - 6), out id);
            EMTeamMember member = GameManager.Instance._game.GetTeamMember(id);
            if (null != member)
            {
                _iconMember.Show(member);
                _sender.text = Language.Instance.GetText("STRINGS.UI.EMAIL.COMMON.ADDRESSER") + ":" + member._data.fullname;
            }
        }
        else if (sender.StartsWith("Staff"))
        {
            Utility.SetActive(_iconOhter.gameObject, false);
            Utility.SetActive(_iconStaff.gameObject, true);
            Utility.SetActive(_iconMember.gameObject, false);
            Utility.SetActive(_iconClub.gameObject, false);

            int id = 0;
            int.TryParse(sender.Substring(5, sender.Length - 5), out id);
            EMStaff staff = GameManager.Instance._game.GetStaff(id);
            if(null != staff)
            {
                _iconStaff.Show(staff);
                _sender.text = Language.Instance.GetText("STRINGS.UI.EMAIL.COMMON.ADDRESSER") + ":" + staff._data.name;
            }
        }
        else if (sender.StartsWith("Club"))
        {
            Utility.SetActive(_iconOhter.gameObject, false);
            Utility.SetActive(_iconStaff.gameObject, false);
            Utility.SetActive(_iconMember.gameObject, false);
            Utility.SetActive(_iconClub.gameObject, true);

            int id = 0;
            int.TryParse(sender.Substring(4, sender.Length - 4), out id);
            EMClub club = GameManager.Instance._game.GetClub(id);
            if (null != club)
            {
                _iconClub.ShowIcon(club);
                _sender.text = Language.Instance.GetText("STRINGS.UI.EMAIL.COMMON.ADDRESSER") + ":" + club._data.name;
            }
        }
        else
        {
            Utility.SetActive(_iconOhter.gameObject, true);
            Utility.SetActive(_iconStaff.gameObject, false);
            Utility.SetActive(_iconMember.gameObject, false);
            Utility.SetActive(_iconClub.gameObject, false);

            _iconOhter.sprite = sendericon;
            _sender.text = Language.Instance.GetText("STRINGS.UI.EMAIL.COMMON.ADDRESSER") + ":" + sender;
        }
    }
}
