using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EMMobaWarChessCameraControl : MonoBehaviour
{
    public Camera _camera;

    public Vector3 _positon;
    public Vector3 _lookatTarget;
    private bool _isRotating;
    public float _rotateSpeed;
    private Vector3 _offsetPosition;
    private float _distance;
    public float _scrollSpeed;
    public float _minDistance;
    public float _maxDistance;

    public Transform _parent;
    public bool _bFollowedTarget;
    public GameObject _followedTarget;

    protected int _viewIndex;

    void OnEnable()
    {
        _camera.transform.localPosition = _positon;
        _camera.transform.LookAt(_lookatTarget + _parent.position);
        _camera.transform.RotateAround(_lookatTarget + _parent.position, Vector3.up, -45);
    }

    public void ChangeView()
    {
        _viewIndex++;
        _camera.transform.localPosition = _positon;
        _camera.transform.LookAt(_lookatTarget + _parent.position);
        _camera.transform.RotateAround(_lookatTarget + _parent.position, Vector3.up, -45 - 90 * _viewIndex);
    }

    public void FollowTarget(EMMobaWarChessRole role)
    {
        EMMobaWarChessRoleRender r = EMMobaWarChessManager.Instance._render.GetRoleByData(role);
        if(null != r)
            FollowTarget(r.gameObject);
    }

    public void FollowTarget(GameObject target)
    {
        _followedTarget = target;
    }

    void Update()
    {
        if (_bFollowedTarget && _followedTarget != null)
        {
            this._parent.position = Vector3.MoveTowards(this._parent.position, _followedTarget.transform.position, Time.deltaTime * 10);
        }

        RotateView();
        ScrollView();
        _camera.transform.localPosition = _offsetPosition + _lookatTarget;
    }

    private void ScrollView()
    {
        _distance = _offsetPosition.magnitude;
        //向前滑动拉近 向后滑动拉远
        _distance -= Input.GetAxis("Mouse ScrollWheel") * _scrollSpeed;
        _distance = Mathf.Clamp(_distance, _minDistance, _maxDistance);
        _offsetPosition = _offsetPosition.normalized * _distance;
    }

    //然后在Update里面调用ScrollView方法

    private void RotateView()
    {
        //鼠标右键按下可以旋转视野
        if (Input.GetMouseButtonDown(1))
            _isRotating = true;
        if (Input.GetMouseButtonUp(1))
            _isRotating = false;

        if (_isRotating)
        {
            Vector3 originalPosition = _camera.transform.position;
            Quaternion originalRotation = _camera.transform.rotation;
            _camera.transform.RotateAround(_lookatTarget + _parent.position, Vector3.up, _rotateSpeed * Input.GetAxis("Mouse X"));
            //_camera.transform.RotateAround(_lookatTarget, _camera.transform.right, -_rotateSpeed * Input.GetAxis("Mouse Y"));
            //float x = _camera.transform.eulerAngles.x;
            ////旋转的范围为10度到80度
            //if (x <= 40 || x >= 75)
            //{
            //   _camera.transform.position = originalPosition;
            //   _camera.transform.rotation = originalRotation;
            //}
        }

        _offsetPosition = _camera.transform.localPosition - _lookatTarget;
    }

}
