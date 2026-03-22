using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SceneObjectSpawn : MonoBehaviour
{
    public GameObject _object;
	
    void Awake()
    {
        if(null != _object)
        {
            GameObject obj = Instantiate(_object);
            Utility.SetParent(obj.transform, transform);
        }
    }
}
