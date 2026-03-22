using UnityEngine;
using System.Collections;

public class UITeamMember : UIBase
{
    public UITeamMemberItem _item;
    protected UICenterSide _centerSide;
    protected EMTeamMember member;
    public UITutorialSequence _tutorialSequence;

    protected override void Awake()
    {
        base.Awake();

        _centerSide = GameObject.Instantiate(Resources.Load("UIPrefabs/Base/UICenterSide") as GameObject).GetComponent<UICenterSide>();
        _centerSide.GetComponent<RectTransform>().SetParent(this.GetComponent<RectTransform>(), false);
        _centerSide.GetComponent<RectTransform>().SetAsFirstSibling();
        _centerSide.GetComponent<RectTransform>().localPosition = Vector3.zero;

        _centerSide._close.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, BtnClose);
    }

    public void HideCenterSide(bool hide = true)
    {
        Utility.SetActive(_centerSide.gameObject, !hide);
    }

    public void Show(EMTeamMember member)
    {
        _item.Show(member);
    }

    public void BtnClose()
    {
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.TeamMember, UIManager.CanvasType.normal);
    }

    public void MoveScorllToBottom()
    {
        _item.GetComponent<RectTransform>().offsetMax = new Vector2(0, 374);
    }

    public void MoveScorllToTop()
    {
        _item.GetComponent<RectTransform>().offsetMax = Vector2.zero;
    }

    public override void Open(params object[] argument)
    {
        if(argument.Length > 1 && argument[1] is bool && (bool)argument[1]) //is staff?
        {
            UIManager.Instance.Command(UIOperation.Show, UIModelName.StaffDetail, UIManager.CanvasType.normal, argument[0]);
            UIManager.Instance.Command(UIOperation.Hide, UIModelName.TeamMember, UIManager.CanvasType.normal);
            return;
        }

        if (argument.Length <= 0)
            return;

        base.Open(argument);

        UIManager.Instance.Command(UIOperation.Hide, UIModelName.StaffDetail, UIManager.CanvasType.normal);
        int id = int.Parse(argument[0].ToString());

        member = GameManager.Instance._game.GetTeamMember(id);
        _centerSide._title.text = member._data.nickName;

        if (_tutorialSequence == null)
        {
            Transform tutorial = this.transform.Find("Tutorial");
            if (tutorial != null)
            {
                _tutorialSequence = tutorial.GetComponent<UITutorialSequence>();
            }
        }

        if (_tutorialSequence != null)
        {
            _tutorialSequence.StartTutorial(this.gameObject, UIManager.CanvasType.normal);
        }

        Show(member);
    }

    public override void Reopen()
    {
        base.Reopen();

        if(null != member)
            UIManager.Instance.Command(UIOperation.Show, UIModelName.TeamMember, UIManager.CanvasType.normal, member._data.id);
    }
}
