using UnityEngine;
using System.Collections;

public class DelayHide : MonoBehaviour
{

    public float _time = 1f;
    private float _timer = 0;

	void OnEnable ()
    {
        _timer = 0;
    }
	
	// Update is called once per frame
	void Update ()
    {
        _timer += Time.deltaTime;
        if(_timer >= _time)
        {
            gameObject.SetActive(false);
        }
	}
}
