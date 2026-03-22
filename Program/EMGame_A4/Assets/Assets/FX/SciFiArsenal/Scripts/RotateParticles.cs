using UnityEngine;
using System.Collections;

public class RotateParticles : MonoBehaviour {

    private float magicParticlesRotation = 10f;
    public float mprSpeed   = 2f;

	void Update () {
        transform.Rotate(0, mprSpeed, 0 * magicParticlesRotation * Time.deltaTime, 0);
    }
}
