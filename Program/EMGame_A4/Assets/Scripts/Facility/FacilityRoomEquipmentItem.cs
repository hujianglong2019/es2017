//using UnityEngine;
//using System.Collections;
//using System.Collections.Generic;
//using UnityStandardAssets.ImageEffects;

//public enum EquipmentItemState
//{
//    EditAdd,//编辑添加状态
//    EditLevel,//编辑升级状态
//    EditAddNot,//编辑添加状态,但要求没达到
//    EditLevelNot,//编辑升级状态,但要求没达到
//    Normal,//普通状态
//    Use,//使用状态
//}

//public class FacilityRoomEquipmentItem : MonoBehaviour
//{
//    public GameObject _selected;
//    public EMRoomEquipment _id;
//    public int _level;

//    //当前物品状态
//    protected EquipmentItemState _state;
//    protected FacilityRoomEquipment _parent;
//    [HideInInspector]
//    public int _currentLevel;

//    public void Init(FacilityRoomEquipment parent)
//    {
//        _parent = parent;
//    }

//    public virtual void ShowState(EquipmentItemState state)
//    {
//        if (state == EquipmentItemState.EditLevel || state == EquipmentItemState.EditAdd)
//        {
//            if(_selected!=null)
//                _selected.gameObject.SetActive(true);
//        }
//        else if (state == EquipmentItemState.EditAddNot || state == EquipmentItemState.EditLevelNot)
//        {
//            if (_selected != null)
//                _selected.gameObject.SetActive(false);
//        }
//        else
//        {
//            if (_selected != null)
//                _selected.gameObject.SetActive(false);
//        }
//    }

//    public EquipmentItemState GetState()
//    {
//        if (_currentLevel == 0)
//        {
//            //LuaManager.CfgRoomEquipmentData data = LuaManager.Instance.GetEquipmentData(_id.ToString(), 1);

//            //if (GameManager.Instance._game._finance.CirculatingFund < data.cost2)
//            //    return EquipmentItemState.EditAddNot;

//            int maxlevel = _parent._thisRoom._allEquipmentMaxLevel[_id];
//            if(maxlevel<=0)
//                return EquipmentItemState.EditAddNot;

//            return EquipmentItemState.EditAdd;
//        }
//        else
//        {
//            //int maxLevel = LuaManager.Instance.EquipmentMaxLevel(_id.ToString());
//            //if (maxLevel<= _currentLevel)
//            //    return EquipmentItemState.Normal; 

//            //LuaManager.CfgRoomEquipmentData data = LuaManager.Instance.GetEquipmentData(_id.ToString(), _currentLevel + 1);

//            //if (GameManager.Instance._game._finance.CirculatingFund < data.cost2)
//            //    return EquipmentItemState.EditLevelNot;

//            int maxlevel = _parent._thisRoom._allEquipmentMaxLevel[_id];
//            if (maxlevel <= _currentLevel)
//                return EquipmentItemState.EditLevelNot;

//            return EquipmentItemState.EditLevel;
//        }
//    }
//}
