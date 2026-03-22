using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Linq;
using NodeCanvas.DialogueTrees;
using DG.Tweening;
using System.Text.RegularExpressions;

public class UICareerMouseInSound :MonoBehaviour,IPointerEnterHandler
{
    public void OnPointerEnter(PointerEventData eventData)
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.Career_UI_MouseIn, false, 0);
    }
}
