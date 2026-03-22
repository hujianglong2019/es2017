using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class UICareerMainNpcItem : MonoBehaviour
{
    public Image _icon;
    public Text _name;
    public Button _btnInteract;
    public Image _iconMsg;
    public Image _iconRelationLevelUp;

    private EMCareerNPCRender _npcRender;

    void Awake()
    {
        _btnInteract.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnInteract);
    }

    public void Show(int index,EMCareerNPCRender npcRender)
    {
        _npcRender = npcRender;

        if(_iconMsg!=null)
            Utility.SetActive(_iconMsg.gameObject, false);

        if (_iconRelationLevelUp != null)
            Utility.SetActive(_iconRelationLevelUp.gameObject, false);

        CfgCareerNPC cfgNPC = GameManager.Instance._careerGame._npcManager.GetNpc(_npcRender.Id);
        if (null != cfgNPC)
        {
            _icon.sprite = cfgNPC._roleData._imageInteractionIcon;
            _name.ShowText(cfgNPC._roleData._name);

            int relationLevel = GameManager.Instance._careerGame._player.GetRelationLevel(cfgNPC.ID);
            float relationValue = GameManager.Instance._careerGame._player.GetRelationValue(cfgNPC.ID);

            Utility.SetActive(_iconMsg.gameObject, true);
            Utility.SetActive(_iconRelationLevelUp.gameObject, false);

            if (relationLevel >= cfgNPC._relationMax)
            {
                Utility.SetActive(_iconMsg.gameObject, false);
            }
            else
            {
                if(relationValue == 100)
                {
                    Utility.SetActive(_iconRelationLevelUp.gameObject, true);
                }
            }
        }
        else
        {
            SceneElement item = npcRender.gameObject.GetComponent<SceneElement>();
            if (null != item)
            {
                _icon.sprite = item._icon;
                _name.ShowText(item._name);
            }
        }

        Utility.SetActive(this.gameObject,true);
    }

    public void DoTweening_DOAnchorPosX(float startX,float endX,float time)
    {
        this.GetComponent<RectTransform>().anchoredPosition = new Vector2(startX, this.GetComponent<RectTransform>().anchoredPosition.y);
        this.GetComponent<RectTransform>().DOAnchorPosX(endX, time).SetEase(Ease.OutExpo);
    }

    public void DoTweening_DOAnchorPosY(float startY, float endY, float time)
    {
        this.GetComponent<RectTransform>().anchoredPosition = new Vector2(this.GetComponent<RectTransform>().anchoredPosition.x,startY);
        this.GetComponent<RectTransform>().DOAnchorPosY(endY, time).SetEase(Ease.OutExpo);
    }

    void OnInteract()
    {
        _npcRender.OnInteract();
    }
}
