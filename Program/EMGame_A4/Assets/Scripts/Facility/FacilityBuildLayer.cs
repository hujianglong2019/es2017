using UnityEngine;
using System.Collections;
using System.Collections.Generic;

[ExecuteInEditMode]
public class FacilityBuildLayer : MonoBehaviour
{
    public bool _bPosition;

    void Update()
    {
        if(_bPosition)
        {
            for(int i=0;i< this.transform.childCount;i++)
            {
                Transform child = this.transform.GetChild(i);
                Vector3 pos = child.position;
                pos.z += i*0.01f;
                child.position = pos;
            }
        }
    }
    
}
