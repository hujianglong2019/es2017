using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Spine.Unity;

public class EMCareerNPCRenderCollider : MonoBehaviour
{
    [HideInInspector]
    public EMCareerNPCRender _render;

    public void Init(EMCareerNPCRender render)
    {
        _render = render;

        Utility.SetLayer(gameObject, 11);
    }

    //void OnMouseDown()
    //{
    //    if (null != _render)
    //        _render.OnMouseDown();
    //}
}
