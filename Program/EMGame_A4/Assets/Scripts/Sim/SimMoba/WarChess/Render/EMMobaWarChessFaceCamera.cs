using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EMMobaWarChessFaceCamera : MonoBehaviour
{

    void LateUpdate()
    {
        transform.localEulerAngles = EMMobaWarChessManager.Instance._render._gameCamera.transform.localEulerAngles;
    }
}
