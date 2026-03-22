//using UnityEngine;
//using System;
//using System.Collections;
//using System.Collections.Generic;


//public enum EMRoomType
//{

//}

//public enum EMRoomTrainingType
//{
//    none,
//    teamfight,
//    sleep,
//    reading,
//    fitness,
//    relax,
//}

//public enum EMRoomPositionType
//{
//    EveryWhere,
//    TrainingRoomComputer,
//    TrainingSleep,
//}

//public class EMRoom : MonoBehaviour
//{
//    private Dictionary<EMRoomPositionType, List<Transform>> _position;

//    void Awake () {

//        _position = new Dictionary<EMRoomPositionType, List<Transform>>();

//        foreach (var name in Enum.GetValues(typeof(EMRoomPositionType)))
//        {
//            List<Transform> pos = FindPosition(this.transform, (EMRoomPositionType)name);
//            _position.Add((EMRoomPositionType)name,pos);
//        }
//    }
	
//    List<Transform> FindPosition(Transform start, EMRoomPositionType postionType)
//    {
//        List<Transform> result = new List<Transform>();

//        for (int i=0;i< start.childCount;i++)
//        {
//            if(start.GetChild(i).gameObject.name.Contains(postionType.ToString()))
//            {
//                result.Add(start.GetChild(i));
//            }
//            else if(start.GetChild(i).childCount>0)
//            {
//                List<Transform> r2 = FindPosition(start.GetChild(i), postionType);
//                foreach(var t in r2)
//                {
//                    result.Add(t);
//                }
//            }
//        }

//        return result;
//    }

//	void Update () {

//	}

//    public Transform GetTrainingPosition(EMRoomPositionType trainingPosition, int memberIndex = 0)
//    {
//        if (_position.ContainsKey(trainingPosition))
//        {
//            if (_position[trainingPosition].Count > 0)
//            {
//                if (memberIndex == 0)
//                    return _position[trainingPosition][UnityEngine.Random.Range(0, _position[trainingPosition].Count)];

//                for (int i =0;i < _position[trainingPosition].Count;i++)
//                {
//                    if (_position[trainingPosition][i].name.Contains(memberIndex.ToString()))
//                        return _position[trainingPosition][i];
//                }
//            }

//        }
//        return null;
//    }
//}
