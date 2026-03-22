//using UnityEngine;
//using System.Collections;
//using System.Collections.Generic;

//[ExecuteInEditMode]
//public class FacilityBuild : MonoBehaviour
//{
//    public Vector3 _initCameraPos;//初始位置
//    public float _initOrthographicSize;//初始大小
//    public float _maxOrthographicSize2;//最大可拖拽范围
//    public float _maxOrthographicSize;//最大范围
//    public float _minOrthographicSize;//最小范围

//    public FacilityRoom[] _rooms;

//    public void ShowEditMode(bool editMode)
//    {
//        for(int i=0;i< _rooms.Length;i++)
//        {
//            _rooms[i].ShowEditMode(editMode);   
//        }
//    }

//    public void ResetPlayer()
//    {
//        for (int i = 0; i < _rooms.Length; i++)
//        {
//           if( _rooms[i] is FacilityRoomTraining)
//            {
//                (_rooms[i] as FacilityRoomTraining).ResetPlayer();
//            }
//        }
//    }

//    public void LevelUpItem(EMRoomEquipment id, int level)
//    {
//        for (int i = 0; i < _rooms.Length; i++)
//        {
//            _rooms[i].LevelUpItem(id,level);
//        }
//    }

//    public FacilityRoomEquipment GetEquipment(EMRoomEquipment id)
//    {
//        for (int i = 0; i < _rooms.Length; i++)
//        {
//            if (_rooms[i]._allEquipment.ContainsKey(id))
//                return _rooms[i]._allEquipment[id][0];
//        }

//        return null;
//    }
//}
