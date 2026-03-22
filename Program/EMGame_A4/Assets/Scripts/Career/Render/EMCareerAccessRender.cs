using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EMCareerAccessRender : EMCareerNPCRender
{
    private uint _accessToScene;

    public void ShowAccess(uint scene)
    {
        _accessToScene = scene;

        //gameObject.SetActive(true);
    }

    public override string GetInteractText()
    {

        if(_accessToScene == 0)
            return XL.Game.Language.Language.Instance.GetText("STRINGS.UI.CAREERUI.MAP.BIGMAP");
        else
        {
            CfgCareerScene cfg = GameManager.Instance._careerGame._sceneManager.GetScene(_accessToScene);
            if (null != cfg)
            {
                return XL.Game.Language.Language.Instance.GetText(cfg._name);
            }
            else
                return base.GetInteractText();
        }
    }

    public override void OnInteract()
    {
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.CareerInteractHint, UIManager.CanvasType.normal);

        if(_accessToScene == 0)
        {
            UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerScreeEffect, UIManager.CanvasType.normal, UICareerScreenEffect.EffectType.Out, new UICareerScreenEffect.OnEffectEnd(() =>
                {
                    UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerMain, UIManager.CanvasType.normal,true);
                }));
        }
        else
            GameManager.Instance._careerGame.EnterScene(_accessToScene, true);
    }

    //void OnTriggerEnter2D(Collider2D other)
    //{
    //    if(other.GetComponent<EMCareerPlayerRender>() != null)
    //    {
    //        if(_accessToScene == 0)
    //        {
    //            Debug.Log("打开大地图");
    //            UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerMap, UIManager.CanvasType.top);
    //        }
    //        else
    //        {
    //            Debug.Log("跳转到对应场景");
    //            GameManager.Instance._careerGame.EnterScene(_accessToScene);
    //        }
    //    }
    //}
}
