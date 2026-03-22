using UnityEngine;
using System;
using System.Collections;
using XL.Game.Language;

public class UITeam : UIBase
{
    public UITeamHome _home;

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
        _center._title.ShowText("STRINGS.UI.CHAMPION.TEAM");
        _center.ShowTime(false);
    }
 

    void Home()
    {
        _home.Show(_team);
    }

    public void BtnClose()
    {
        UIManager.Instance.Command(UIOperation.HideStack, UIModelName.Team, UIManager.CanvasType.normal);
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

        int id = int.Parse(argument[0].ToString());
        _team = GameManager.Instance._game.GetTeam(id);

        Home();
    }

    public override void Reopen()
    {
        base.Reopen();

        if (_home.gameObject.activeSelf)
        {
            Home();
        }
    }
}
