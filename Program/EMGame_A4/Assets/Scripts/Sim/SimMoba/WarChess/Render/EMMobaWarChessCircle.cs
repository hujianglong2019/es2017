using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class EMMobaWarChessCircle : MonoBehaviour
{
    public Material _circleMaterial;

    private void Update()
    {
        _circleMaterial.SetFloat("_Radius", this.transform.parent.localScale.x);
        _circleMaterial.SetVector("_Center", new Vector4(this.transform.position.x, this.transform.position.y, this.transform.position.z, 0.0f));
    }
}

