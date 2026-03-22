using UnityEngine;
using System.Collections;
using XL.Game.Language;

public class UITeamRelationManager : UIBase
{
    public UITeamRelation _relation;

    protected UICenter _center;
    protected EMTeam _team;
    public UITutorialSequence _tutorialSequence;

    protected override void Awake()
    {
        base.Awake();

        _center = GameObject.Instantiate(Resources.Load("UIPrefabs/Base/UICenter") as GameObject).GetComponent<UICenter>();
        _center.GetComponent<RectTransform>().SetParent(this.GetComponent<RectTransform>(), false);
        _center.GetComponent<RectTransform>().SetAsFirstSibling();
        _center.GetComponent<RectTransform>().localPosition = Vector3.zero;

        _center._close.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, BtnClose);
        _center._title.ShowText("STRINGS.UI.TEAMRELATION.TEAMRELATION_TITLE");
        _center.ShowTime(false);
    }


    public void BtnClose()
    {
        UIManager.Instance.Command(UIOperation.HideStack,this._modleName,this._canvasType);
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);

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
            _tutorialSequence.StartTutorial(this.gameObject, this._canvasType);
        }

        _team = GameManager.Instance._game.GetPlayerTeam();
        if (argument.Length <= 1)
        {
            _relation.Show(null);
        }
        else if (argument[1] == null)
        {
            _relation.Show(null);
        }
        else if (argument[1] is EMTeamMember)
        {
            _relation.Show(argument[1] as EMTeamMember);
        }
    }

    public override void Reopen()
    {
        base.Reopen();
        _relation.Show(null);
    }
}
