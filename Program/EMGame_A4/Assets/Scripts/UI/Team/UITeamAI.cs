using UnityEngine;
using System.Collections;
using TMPro;
using XL.Game.Language;

public class UITeamAI : UIBase
{
    protected UICenter _center;
    protected EMTeam _team;

    protected override void Awake()
    {
        base.Awake();

        _center = GameObject.Instantiate(Resources.Load("UIPrefabs/Base/UICenter") as GameObject).GetComponent<UICenter>();
        _center.GetComponent<RectTransform>().SetParent(this.GetComponent<RectTransform>(), false);
        _center.GetComponent<RectTransform>().SetAsFirstSibling();
        _center.GetComponent<RectTransform>().localPosition = Vector3.zero;
        _center._close.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, BtnClose);
        _center._title.text = "word.team";
        _center.ShowTime(false);
    }

    void BtnClose()
    {
        UIManager.Instance.Command(UIOperation.HideStack, UIModelName.TeamAI, UIManager.CanvasType.normal);
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        if (argument.Length <= 0)
            return;

        int id = int.Parse(argument[0].ToString());
        _team = GameManager.Instance._game.GetTeam(id);
    }
}
