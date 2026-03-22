//using UnityEngine;
//using System.Collections;
//using System.Collections.Generic;
//using UnityStandardAssets.ImageEffects;

//public class FacilityManager : SingletonMonoBehaviour<FacilityManager>
//{ 
//    public Camera _camera;
//    private CameraRoomController _cameraController;
//    private BlurOptimized _blurEffect;

//    public FacilityBuild[] _builds;
//    public bool _editMode;

//    public DragonBones.UnityArmatureComponent[] _personAni;

//    [HideInInspector]
//    public FacilityBuild _currentBuild;

//    protected override void Awake()
//    {
//        base.Awake();

//        _blurEffect = _camera.GetComponent<BlurOptimized>();
//        _blurEffect.enabled = false;
//        _cameraController = _camera.GetComponent<CameraRoomController>();
//    }

//    public void SetBackground()
//    {
//        _blurEffect.enabled = true;
//    }

//    public void ClearBackground()
//    {
//        _blurEffect.enabled = false;
//    }

//    public void ShowEditMode(bool editMode)
//    {
//        _editMode = editMode;
//        _currentBuild.gameObject.SetActive(true);
//        _currentBuild.ShowEditMode(editMode);

//        if (_editMode)
//        {
//            UIManager.Instance.Command(UIOperation.Show, UIModelName.RoomLevelUp, UIManager.CanvasType.normal, _currentBuild);
//            UIManager.Instance.Command(UIOperation.Hide, UIModelName.GameMain, UIManager.CanvasType.normal);
//        }
//        else
//        {
//            UIManager.Instance.Command(UIOperation.Show, UIModelName.GameMain, UIManager.CanvasType.normal);
//            UIManager.Instance.Command(UIOperation.Hide, UIModelName.RoomLevelUp, UIManager.CanvasType.normal, _currentBuild);
//        }
//    } 

//    public void ShowBuild(int level)
//    {
//        this.gameObject.SetActive(true);
//        if(_currentBuild!=null)
//        {
//            Destroy(_currentBuild.gameObject);
//        }

//        FacilityBuild buildObj = GameObject.Instantiate(_builds[level-1]).GetComponent<FacilityBuild>();
//        buildObj.transform.SetParent(this.gameObject.transform);
//        _currentBuild = buildObj;
//        _cameraController.ResetCamera(_currentBuild);
//        _currentBuild.gameObject.SetActive(true);
//        _currentBuild.ShowEditMode(false);
//        _currentBuild.ResetPlayer();    
//    }

//    public void Hide()
//    {
//        if(_currentBuild!=null)
//        {
//            _currentBuild.gameObject.SetActive(false);
//        }
//    }

//    public void Show()
//    {
//        if (_currentBuild != null)
//        {
//            _currentBuild.gameObject.SetActive(true);
//            ClearBackground();
//        }
//    }
//}
