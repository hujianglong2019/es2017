//using UnityEngine;
//using System;
//using System.Collections;
//using System.Collections.Generic;

//public class FacilityRoomTraining : FacilityRoom
//{
//    public int teamIndex;// 0 第一支队伍

//    public void ResetPlayer()
//    {
//        List<int> playerTeams = GameManager.Instance._game.GetPlayerTeams();
//        if (teamIndex < playerTeams.Count)
//        {
//            EMTeam team = GameManager.Instance._game.GetTeam(playerTeams[teamIndex]);

//            if(_allEquipment.ContainsKey(EMRoomEquipment.ComputerChair))
//            {
//                List<FacilityRoomEquipment> chairs = _allEquipment[EMRoomEquipment.ComputerChair];

//                for(int i=0;i<chairs.Count;i++)
//                {
//                    FacilityRoomEquipmentChair chair = chairs[i]._currentEquipment as FacilityRoomEquipmentChair;
//                    //chair._personPosition;

//                    DragonBones.UnityArmatureComponent an =  GameObject.Instantiate( FacilityManager.Instance._personAni[0]);
//                    an.transform.SetParent(chair._personPosition.transform);
//                    an.transform.localPosition = Vector3.zero;
//                    an.transform.localScale = Vector3.one;
//                    an.animation.Play("playgame");
//                }
//            }
//        }
//    }
//}
