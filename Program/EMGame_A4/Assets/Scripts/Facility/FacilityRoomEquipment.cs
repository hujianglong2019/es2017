//using UnityEngine;
//using System.Collections;
//using System.Collections.Generic;
//using UnityStandardAssets.ImageEffects;

//public class FacilityRoomEquipment : MonoBehaviour
//{
//    public EMRoomEquipment id;

//    public GameObject _btnAdd;//可以添加 
//    public GameObject _btnLevelUp;//可以升级
//    public ParticleSystem _levelupEffect;

//    public FacilityRoomEquipmentItem[] _levelEquipment;

//    [HideInInspector]
//    public int _level;
//    [HideInInspector]
//    public FacilityRoomEquipmentItem _currentEquipment;

//    protected bool _editMode;
//    [HideInInspector]
//    public FacilityRoom _thisRoom;

//    void Awake()
//    {
//        if(_levelupEffect!=null)
//            _levelupEffect.gameObject.SetActive(false);

//        foreach(var e in _levelEquipment)
//        {
//            e.Init(this);
//        }
//    }

//    public void ShowEditMode(bool editMode , FacilityRoom room)
//    {
//        _editMode = editMode;
//        _thisRoom = room;

//        for (int i = 0; i < _levelEquipment.Length; i++)
//        {
//            _levelEquipment[i].gameObject.SetActive(false);
//        }

//        _btnAdd.gameObject.SetActive(false);
//        _btnLevelUp.gameObject.SetActive(false);

//        if (editMode)
//        {
//            //2种情况
//            _level = GameManager.Instance._game.GetEquipmentLevel(id);
//            if (_level > 0)
//                _currentEquipment = _levelEquipment[_level - 1];
//            else _currentEquipment = _levelEquipment[_level];

//            _currentEquipment._id = id;
//            _currentEquipment._currentLevel = _level;
//            _currentEquipment.gameObject.SetActive(true);

//            EquipmentItemState state = _currentEquipment.GetState();
//            if(state == EquipmentItemState.EditAdd)
//            {
//                _btnAdd.gameObject.SetActive(true);
//            }
//            else if(state == EquipmentItemState.EditLevel)
//            {
//                _btnLevelUp.gameObject.SetActive(true);
//            }

//            _currentEquipment.ShowState(state);
//        }
//        else
//        {
//            _level = GameManager.Instance._game.GetEquipmentLevel(id);
//            if (_level > 0)
//            {
//                _currentEquipment = _levelEquipment[_level - 1];
//                _currentEquipment.gameObject.SetActive(true);
//                _currentEquipment.ShowState(EquipmentItemState.Normal);
//            }
//        }

//    }

//    public void ShowEquipmentUI()
//    {
//        UIManager.Instance.Command(UIOperation.Show, UIModelName.RoomEquipment, UIManager.CanvasType.normal);
//    }

//    public void LevelUpItem(int level)
//    {
//        _level = level;
//        ShowEditMode(_editMode,_thisRoom);
//        _levelupEffect.gameObject.SetActive(false);
//        _levelupEffect.gameObject.SetActive(true);
//    }

//}
