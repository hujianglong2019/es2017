using UnityEngine;
using System.Collections;
using UnityStandardAssets.ImageEffects;

public class CameraRoomController3D : MonoBehaviour
{

    public Camera _mainCamera;

    public float _speed = 3;

    private bool _bMoveCamera = false;
    private Vector3 _initCameraPos;

    private float _maxOrthographicSize = 11;
    private float _minOrthographicSize = 4;

    private float _initOrthographicSize;
    private float _currentOrthographicSize;

    private Vector3 _currentCameraPos, _lastCameraPos;
    private Vector3 _startMousePos;

    private Vector3 _offsetCameraMove;
    private Vector3 _offsetCamera;

    private float _blurBlackSize;
    private float _blurblurSize;

    private float _blurBlackSizeCurrent;
    private float _blurblurSizeCurrent;

    void Awake()
    {

        _bMoveCamera = false;
        _initCameraPos = Vector3.zero;
        _currentCameraPos = _initCameraPos;
    }

    void Update()
    {

        if (UIManager.Exists && UIManager.Instance.CurrentUI != null)
            return;

        //Zoom out
        if (Input.GetAxis("Mouse ScrollWheel") < 0)
        {
            if (_currentOrthographicSize < _maxOrthographicSize)
                _currentOrthographicSize += 0.5F;

            if (_currentOrthographicSize > _maxOrthographicSize)
                _currentOrthographicSize = _maxOrthographicSize;

            Bounds();
        }

        //Zoom in
        if (Input.GetAxis("Mouse ScrollWheel") > 0)
        {
            if (_currentOrthographicSize > _minOrthographicSize)
                _currentOrthographicSize -= 0.5F;

            if (_currentOrthographicSize < _minOrthographicSize)
                _currentOrthographicSize = _minOrthographicSize;
        }

        _mainCamera.orthographicSize = Mathf.Lerp(_mainCamera.orthographicSize, _currentOrthographicSize, 0.1f);

        if (Input.GetMouseButtonDown(1))
        {
            _bMoveCamera = true;
            _startMousePos = Input.mousePosition;
            _lastCameraPos = _mainCamera.transform.localPosition;
        }

        if (Input.GetMouseButtonUp(1))
        {
            _bMoveCamera = false;
        }

        if (_bMoveCamera)
        {
            Vector3 dis = -(Input.mousePosition - _startMousePos);
            dis.x /= Screen.width;
            dis.y /= Screen.height;
            dis = dis * _speed * _currentOrthographicSize;
            _currentCameraPos = _lastCameraPos + new Vector3(dis.x, dis.y, 0);

            Bounds();
        }

        _mainCamera.transform.localPosition = Vector3.Lerp(_mainCamera.transform.localPosition, _currentCameraPos, 0.1f);

        if (Input.GetKeyDown(KeyCode.Space))
        {
        }
    }

    public void ResetCamera(FacilityBuild3D build)
    {
        _mainCamera.transform.localPosition = _initCameraPos;
        _currentCameraPos = _initCameraPos;
        _initOrthographicSize = build._initOrthographicSize;
        _maxOrthographicSize = build._maxOrthographicSize;
        _minOrthographicSize = build._minOrthographicSize;
        _currentOrthographicSize = _initOrthographicSize;

        _mainCamera.orthographicSize = _minOrthographicSize;
        Vector3 minSize = _mainCamera.ScreenToWorldPoint(new Vector3(Screen.width, Screen.height, 0));

        _mainCamera.orthographicSize = _maxOrthographicSize;
        _offsetCameraMove = _mainCamera.ScreenToWorldPoint(new Vector3(Screen.width, Screen.height, 0));
        _offsetCameraMove -= minSize;

        _mainCamera.orthographicSize = _maxOrthographicSize;
        _offsetCamera = _mainCamera.ScreenToWorldPoint(new Vector3(Screen.width, Screen.height, 0));
        _offsetCamera -= minSize;

        _mainCamera.orthographicSize = _initOrthographicSize;
    }

    void Bounds()
    {
        Vector2 currentOffsetCamera = _offsetCameraMove * (_maxOrthographicSize - _currentOrthographicSize) / (_maxOrthographicSize - _minOrthographicSize) * 2.5f;

        Vector3 maxPos = _initCameraPos + new Vector3(currentOffsetCamera.x, currentOffsetCamera.y, 0);
        Vector3 minPos = _initCameraPos - new Vector3(currentOffsetCamera.x, currentOffsetCamera.y, 0);

        Vector3 pos = _currentCameraPos;

        if (pos.x > minPos.x)
        {
            pos.x = minPos.x;
        }

        if (pos.y < minPos.y)
        {
            pos.y = minPos.y;
        }

        if (pos.x < maxPos.x)
        {
            pos.x = maxPos.x;
        }

        if (pos.y > maxPos.y)
        {
            pos.y = maxPos.y;
        }

        _currentCameraPos = pos;
    }
}
