using UnityEngine;
using System.Collections;

public class MobaCameraFollow : MonoBehaviour {

	protected float _startSize;
	protected Transform _parent;
	protected Vector3 _localPosition;

	public float _cameraSize = 11;
	public float _pullCameraSpeed = 0.5f;

    protected Camera _camera;

	void Start () {

		_startSize = Camera.main.orthographicSize;
        _camera = GetComponent<Camera>();
        _parent = _camera.gameObject.transform.parent;
		_localPosition = _camera.gameObject.transform.localPosition;
    }

#if UNITY_EDITOR
    void Update()
    {
		if (Input.GetKeyDown("0"))
		{
            _camera.transform.SetParent (MobaGame.Instance.GetPlayerRender(0, 0).transform);
            _camera.transform.localPosition = new Vector3 (0, 0, -100);
			if (_camera.orthographicSize == _startSize)
                _camera.orthographicSize = _cameraSize;
		}
		else if (Input.GetKeyDown("1"))
        {
            _camera.transform.SetParent (MobaGame.Instance.GetPlayerRender(0,1).transform);
            _camera.transform.localPosition = new Vector3 (0, 0, -100);
			if (_camera.orthographicSize == _startSize)
                _camera.orthographicSize = _cameraSize;
        }
		else if (Input.GetKeyDown("2"))
		{
            _camera.transform.SetParent (MobaGame.Instance.GetPlayerRender(0, 2).transform);
            _camera.transform.localPosition = new Vector3 (0, 0, -100);
			if (_camera.orthographicSize == _startSize)
                _camera.orthographicSize = _cameraSize;
		}
		else if (Input.GetKeyDown("3"))
		{
            _camera.transform.SetParent (MobaGame.Instance.GetPlayerRender(0, 3).transform);
            _camera.transform.localPosition = new Vector3 (0, 0, -100);
			if (_camera.orthographicSize == _startSize)
                _camera.orthographicSize = _cameraSize;
		}
		else if (Input.GetKeyDown("4"))
		{
            _camera.transform.SetParent (MobaGame.Instance.GetPlayerRender(0, 4).transform);
            _camera.transform.localPosition = new Vector3 (0, 0, -100);
			if (_camera.orthographicSize == _startSize)
                _camera.orthographicSize = _cameraSize;
		}
		else if (Input.GetKeyDown("5"))
		{
            _camera.transform.SetParent (MobaGame.Instance.GetPlayerRender(1, 0).transform);
            _camera.transform.localPosition = new Vector3 (0, 0, -100);
		}
		else if (Input.GetKeyDown("6"))
		{
            _camera.transform.SetParent (MobaGame.Instance.GetPlayerRender(1, 1).transform);
            _camera.transform.localPosition = new Vector3 (0, 0, -100);
			if (_camera.orthographicSize == _startSize)
                _camera.orthographicSize = _cameraSize;
		}
		else if (Input.GetKeyDown("7"))
		{
            _camera.transform.SetParent (MobaGame.Instance.GetPlayerRender(1, 2).transform);
            _camera.transform.localPosition = new Vector3 (0, 0, -100);
			if (_camera.orthographicSize == _startSize)
                _camera.orthographicSize = _cameraSize;
		}
		else if (Input.GetKeyDown("8"))
		{
            _camera.transform.SetParent (MobaGame.Instance.GetPlayerRender(1, 3).transform);
            _camera.transform.localPosition = new Vector3 (0, 0, -100);
			if (_camera.orthographicSize == _startSize)
                _camera.orthographicSize = _cameraSize;
		}
		else if (Input.GetKeyDown("9"))
		{
            _camera.transform.SetParent (MobaGame.Instance.GetPlayerRender(1, 4).transform);
            _camera.transform.localPosition = new Vector3 (0, 0, -100);
			if (_camera.orthographicSize == _startSize)
                _camera.orthographicSize = _cameraSize;
		}

		if (Input.GetKey(KeyCode.W)) {
            _camera.orthographicSize -= _pullCameraSpeed * Time.deltaTime;
		}
		else if (Input.GetKey (KeyCode.S)) {
            _camera.orthographicSize += _pullCameraSpeed * Time.deltaTime;
		}
		else if (Input.GetKeyDown (KeyCode.Q)) {
            _camera.orthographicSize = _startSize;
            _camera.transform.SetParent (_parent);
            _camera.transform.transform.localPosition = _localPosition;
		}
    }
#endif
}
