//using UnityEngine;
//using System;
//using System.Collections;
//using System.Collections.Generic;

//public class FacilityRoom : MonoBehaviour
//{
//    public int roomId;
//    public int roomLevel; // roomid level 读取配置表 ，房间功能和物品

//    public GameObject _btnRoomPosition;// 房间UI 显示的位置

//    public FacilityRoomEquipment[] _equipments;

//    public Dictionary<EMRoomEquipment, List<FacilityRoomEquipment>> _allEquipment;

//    public Dictionary<EMRoomEquipment, int> _allEquipmentMaxLevel;

//    void Awake()
//    {
//        _btnRoomPosition.gameObject.SetActive(false);
//        _allEquipment = new Dictionary<EMRoomEquipment, List<FacilityRoomEquipment>>();

//        for(int i=0;i< _equipments.Length;i++)
//        {
//            FacilityRoomEquipment equip = _equipments[i];

//            if(!_allEquipment.ContainsKey(equip.id))
//            {
//                _allEquipment.Add(equip.id, new List<FacilityRoomEquipment>());
//            }

//            _allEquipment[equip.id].Add(equip);
//        }

//        _allEquipmentMaxLevel = new Dictionary<EMRoomEquipment, int>();

//        LuaManager.CfgRoomData roomData = LuaManager.Instance.GetFacilityRoomData(roomId, roomLevel);
 
//        //for (int i= 0; i < roomData.equipment.Length; i++)
//        //{
//        //    _allEquipmentMaxLevel.Add((EMRoomEquipment)Enum.Parse(typeof(EMRoomEquipment), roomData.equipment[i]), roomData.equipmentMaxLevel[i]);
//        //}
//    }

//    public void ShowEditMode(bool editMode)
//    {
//        for (int i = 0; i < _equipments.Length; i++)
//        {
//            _equipments[i].ShowEditMode(editMode,this);
//        }
//    }

//    public void LevelUpItem(EMRoomEquipment id, int level)
//    {
//        for (int i = 0; i < _equipments.Length; i++)
//        {
//            if( _equipments[i].id == id)
//            {
//                _equipments[i].LevelUpItem(level);
//            }
//        }
//    }


//}
