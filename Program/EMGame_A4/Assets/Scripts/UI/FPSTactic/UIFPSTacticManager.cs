using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using XL.Game.Language;

public class UIFPSTacticManager : UIBase
{
    protected UICenter _center;
    protected EMTeam _team;

    public UIFPSTacticManagerHome _tacticHome;
    private UIFPSTacticManagerHome _tacticHomeObj;

    protected override void Awake()
    {
        base.Awake();

        _center = GameObject.Instantiate(Resources.Load("UIPrefabs/Base/UICenter") as GameObject).GetComponent<UICenter>();
        _center.GetComponent<RectTransform>().SetParent(this.GetComponent<RectTransform>(), false);
        _center.GetComponent<RectTransform>().SetAsFirstSibling();
        _center.GetComponent<RectTransform>().localPosition = Vector3.zero;

        _center._close.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, BtnClose);
        _center._title.ShowText("STRINGS.UI.FPS_TACTICMANAGER.TITLE");
        _center.ShowTime(false);

        _tacticHomeObj = GameObject.Instantiate(_tacticHome);
        _tacticHomeObj.transform.SetParent(this.transform);
        _tacticHomeObj.transform.SetAsLastSibling();
        _tacticHomeObj.transform.localPosition = Vector3.zero;
        _tacticHomeObj.transform.localScale = Vector3.one;
        _tacticHomeObj.gameObject.SetActive(false);
    }

    void BtnClose()
    {
        UIManager.Instance.Command(UIOperation.HideStack, UIModelName.FPSTacticMananger, UIManager.CanvasType.normal);
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);
        _team = GameManager.Instance._game.GetPlayerTeam();
        _tacticHomeObj.Show(_team);
    }

    public override void Reopen()
    {
        base.Reopen();
        _tacticHomeObj.Reopen();
    }

}
