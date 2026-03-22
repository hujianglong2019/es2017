using UnityEngine;
using System.Collections;

public class CameraRoomController : MonoBehaviour {

    public Camera _mainCamera;

    private bool _bMoveCamera = false;
    private Vector3 _initCameraPos;

    private float _maxOrthographicSize2 = 6;
    private float _maxOrthographicSize = 6;
    private float _minOrthographicSize = 2;
    private float _initOrthographicSize;


    private float _currentOrthographicSize;


    private Vector3 _currentCameraPos;
    private Vector3 _startMousePos;

    private Vector2 _offsetCameraMove;
    private Vector2 _offsetCamera;
 
    void Start()
    {
        _bMoveCamera = false;
        _initCameraPos = _mainCamera.transform.position;
        _initOrthographicSize = _mainCamera.orthographicSize;
        _currentOrthographicSize = _initOrthographicSize;

        _mainCamera.transform.position = Vector3.zero;

        _mainCamera.orthographicSize = _minOrthographicSize;
        Vector2 minSize  = _mainCamera.ScreenToWorldPoint(new Vector3(Screen.width, Screen.height, 0));


        _mainCamera.orthographicSize = _maxOrthographicSize2;
        _offsetCameraMove = _mainCamera.ScreenToWorldPoint(new Vector3(Screen.width,Screen.height,0));
        _offsetCameraMove -= minSize;

        _mainCamera.orthographicSize = _maxOrthographicSize;
        _offsetCamera = _mainCamera.ScreenToWorldPoint(new Vector3(Screen.width, Screen.height, 0));
        _offsetCamera -= minSize;

        _mainCamera.transform.position = _initCameraPos;
    }

    void Update()
    {
        if (UIManager.Exists && UIManager.Instance.CurrentUI != null)
            return;

        Vector2 d = Vector2.MoveTowards(new Vector2(_mainCamera.orthographicSize, 0), new Vector2(_currentOrthographicSize, 0),0.2f);
        _mainCamera.orthographicSize = d.x;
        _currentCameraPos = _mainCamera.transform.position;

        //Zoom out
        if (Input.GetAxis("Mouse ScrollWheel") < 0)
        {
            if (_currentOrthographicSize < _maxOrthographicSize)
                _currentOrthographicSize += 0.5F;

            if (_currentOrthographicSize > _maxOrthographicSize)
                _currentOrthographicSize = _maxOrthographicSize;
        }

        //Zoom in
        if (Input.GetAxis("Mouse ScrollWheel") > 0)
        {
            if (_currentOrthographicSize > _minOrthographicSize)
                _currentOrthographicSize -= 0.5F;

            if (_currentOrthographicSize < _minOrthographicSize)
                _currentOrthographicSize = _minOrthographicSize;
        }

        if (Input.GetMouseButtonDown(1))
        {
            _bMoveCamera = true;
            _startMousePos = Input.mousePosition;
        }

        if (Input.GetMouseButtonUp(1))
        {
            _bMoveCamera = false;
        }

        if (_bMoveCamera)
        {
            Vector3 delta =  Input.mousePosition - _startMousePos;
            _startMousePos = Input.mousePosition;

            delta = new Vector3(delta.x / Screen.width, delta.y / Screen.height, 0);
            delta *= _currentOrthographicSize;

            Vector2 currentOffsetCamera = _offsetCameraMove * (_maxOrthographicSize2 - _currentOrthographicSize) / (_maxOrthographicSize2 - _minOrthographicSize);

            Vector3 maxPos = _initCameraPos + new Vector3(currentOffsetCamera.x, currentOffsetCamera.y, 0);
            Vector3 minPos = _initCameraPos - new Vector3(currentOffsetCamera.x, currentOffsetCamera.y, 0);

            Vector3 pos = _currentCameraPos;
            pos -= delta;

            if (pos.x < minPos.x)
            {
                pos.x = minPos.x;
            }

            if (pos.y < minPos.y)
            {
                pos.y = minPos.y;
            }

            if (pos.x > maxPos.x)
            {
                pos.x = maxPos.x;
            }

            if (pos.y > maxPos.y)
            {
                pos.y = maxPos.y;
            }

            _currentCameraPos = pos;
        }
        else
        {
            Vector2 currentOffsetCamera = _offsetCamera * (_maxOrthographicSize - _currentOrthographicSize) / (_maxOrthographicSize - _minOrthographicSize);

            Vector3 maxPos = _initCameraPos + new Vector3(currentOffsetCamera.x, currentOffsetCamera.y, 0);
            Vector3 minPos = _initCameraPos - new Vector3(currentOffsetCamera.x, currentOffsetCamera.y, 0);

            Vector3 pos = _currentCameraPos;
     
            if (pos.x < minPos.x)
            {
                pos.x = minPos.x;
            }

            if (pos.y < minPos.y)
            {
                pos.y = minPos.y;
            }

            if (pos.x > maxPos.x)
            {
                pos.x = maxPos.x;
            }

            if (pos.y > maxPos.y)
            {
                pos.y = maxPos.y;
            }

            _currentCameraPos = pos;
        }


        if (Input.GetKeyDown(KeyCode.Space))
        {
            ShowInitCenter();
        }

     /*   if (Input.GetMouseButtonDown(0))
        {
            RaycastHit hit;
            Ray ray = _mainCamera.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out hit))
            {
                if (!FacilityManager.Instance._editMode)
                {
                    FacilityManager.Instance.ShowEditMode(true);
                }
                else
                {
                    FacilityRoomEquipment equipmentItem = hit.collider.gameObject.GetComponent<FacilityRoomEquipment>();
                    if(equipmentItem!=null)
                    {
                        UIManager.Instance.Command(UIOperation.Show, UIModelName.RoomEquipment, equipmentItem);
                    }
                }
            }
        }

        if (Input.GetMouseButtonDown(1))
        {
            if(FacilityManager.Instance._editMode)
            {
                FacilityManager.Instance.ShowEditMode(false);
                ShowInitCenter();
            }
        }*/

        UpdateCameraPosition();
    }

    void UpdateCameraPosition()
    {
        _mainCamera.transform.position = Vector3.MoveTowards(_mainCamera.transform.position, _currentCameraPos, Time.deltaTime*10);
    }

    void ShowCenter(GameObject center)
    {
        Vector3 pos = _mainCamera.transform.position;
        pos.x = center.transform.position.x;
        pos.y = center.transform.position.y;
        _mainCamera.transform.position = pos;
        _currentOrthographicSize = _minOrthographicSize;
    }

    void ShowInitCenter()
    {
        _mainCamera.transform.position = _initCameraPos;
        _currentOrthographicSize = _initOrthographicSize;
    }

    public void ResetCamera()//FacilityBuild build)
    {
        //_bMoveCamera = false;
        //_initCameraPos = build._initCameraPos;
        //_initOrthographicSize = build._initOrthographicSize;
        //_currentOrthographicSize = _initOrthographicSize;

        //_maxOrthographicSize2 = build._maxOrthographicSize2;
        //_maxOrthographicSize = build._maxOrthographicSize;
        //_minOrthographicSize = build._minOrthographicSize;

        //_mainCamera.transform.position = Vector3.zero;

        //_mainCamera.orthographicSize = _minOrthographicSize;
        //Vector2 minSize = _mainCamera.ScreenToWorldPoint(new Vector3(Screen.width, Screen.height, 0));


        //_mainCamera.orthographicSize = _maxOrthographicSize2;
        //_offsetCameraMove = _mainCamera.ScreenToWorldPoint(new Vector3(Screen.width, Screen.height, 0));
        //_offsetCameraMove -= minSize;

        //_mainCamera.orthographicSize = _maxOrthographicSize;
        //_offsetCamera = _mainCamera.ScreenToWorldPoint(new Vector3(Screen.width, Screen.height, 0));
        //_offsetCamera -= minSize;

        //_mainCamera.transform.position = _initCameraPos;
        //_currentCameraPos = _mainCamera.transform.position;
    }
}
