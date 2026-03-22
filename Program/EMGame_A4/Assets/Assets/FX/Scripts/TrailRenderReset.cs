using UnityEngine;
using System.Collections;

public class TrailRenderReset : MonoBehaviour
{
    private TrailRenderer _trailRender;
    private float _lifeTime;
    private float _resetTime = 0.02f;
    private float _currentResetTime = 0;

	void Start () 
    {
        _trailRender = GetComponent<TrailRenderer>();
        _lifeTime = _trailRender.time;
	}

    void Update()
    {
        if (_currentResetTime < 0)
            return;

        _currentResetTime -= Time.deltaTime;

        if(_currentResetTime<0)
        {
            _trailRender.time = _lifeTime;
            _trailRender.enabled = true;
        }
    }
	
    void OnEnable()
    {
        if(_trailRender)
        {
            _trailRender.time = 0;
            _currentResetTime = _resetTime;
            _trailRender.enabled = false;
        }
	}

    IEnumerator ShowTrailRender(float time)
    {
        yield return new WaitForSeconds(time);
        _trailRender.time = _lifeTime;
        _trailRender.enabled = true;
    }
}
