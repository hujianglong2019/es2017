using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class UICareerInteractHint : UIBase
{
    public Text _text;

    public CanvasGroup _group;
    public RectTransform _line;
    public RectTransform _textGroup;

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        EMCareerNPCRender npc = null;

        if(argument.Length > 0)
            npc = (EMCareerNPCRender)argument[0];

        if(null == npc)
        {
            UIManager.Instance.Command(UIOperation.Hide, UIModelName.CareerInteractHint, UIManager.CanvasType.normal);
            return;
        }

        _text.text = npc.GetInteractText();

        _group.DOFade(1, 0.5F).SetEase(Ease.Linear);

        _textGroup.localScale = Vector3.zero;
        _textGroup.DOScale(1, 0.5F).SetEase(Ease.OutBounce);

        _line.localScale = new Vector3(0, 1, 1);
        _line.DOScaleX(1, 0.5F).SetEase(Ease.OutBounce);
    }

    public void OnHintClick()
    {
        EMCareerGameRender.Instance._player.Interact();
    }
}
