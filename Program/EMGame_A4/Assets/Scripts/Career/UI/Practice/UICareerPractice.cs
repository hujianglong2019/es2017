using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UICareerPractice : UICareerBase
{
    public Text _times;
    public UIScrollViewLayoutGroup _teams;

    protected Action _onPracticeEnd;

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        if (argument.Length > 0 && null != argument[0])
            _onPracticeEnd = (Action)argument[0];
        else
            _onPracticeEnd = null;

        _teams.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnTeamUpdate), GameManager.Instance._careerGame._practiceTeams.Count);
        _teams.SelectedIndex = 0;

        _times.text = string.Format(XL.Game.Language.Language.Instance.GetText("STRINGS.UI.CAREERUI.PRACTICE.TIMES"), (GameManager.Instance._careerGame._practiceTime + 1).ToString() + "/3");
    }

    protected override void ShowBottomBar()
    {
    }

    protected override void HideBottomBar()
    {
    }

    bool OnTeamUpdate(int index, GameObject item)
    {
        if (index >= GameManager.Instance._careerGame._practiceTeams.Count)
            return false;

        item.name = index.ToString();
        item.GetComponent<UICareerPracticeTeamItem>().Show(GameManager.Instance._careerGame._practiceTeams[index]);

        return true;
    }

    public void OnNextClick()
    {
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.CareerPractice, UIManager.CanvasType.top);

        EMCareerActionManager.TakeAction(new CfgCareerAction() { _type = CareerActionType.PlayMatch, _team = new CfgCareerTeam() { ID = GameManager.Instance._careerGame._practiceTeams[_teams.SelectedIndex] },_bo = EMCupCompetitionSystem.BO1 }, () =>
          {
              if(null != _onPracticeEnd)
                 _onPracticeEnd();
          });

        GameManager.Instance.GetCurrentMatch()._isPractice = true;
    }

    public void OnTeamClick(GameObject team)
    {
        int index = int.Parse(team.name);
        _teams.SelectedIndex = index;

        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);
    }

    protected override bool UpdateHotKey()
    {
        if (!base.UpdateHotKey())
        {
            return false;
        }

        if (Input.GetKeyDown(KeyCode.Return))
        {
            OnNextClick();
        }

        return true;
    }
}
