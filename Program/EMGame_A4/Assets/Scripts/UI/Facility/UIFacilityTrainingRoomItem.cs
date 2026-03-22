using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class UIFacilityTrainingRoomItem : MonoBehaviour {

    public Image _icon;
    public GameObject[] _level;
    public TextScript _name;

    public void Show(int trainPlanId)
    {
        //LuaManager.CfgTrainingData data = LuaManager.Instance.GetTrainingPlanData(trainPlanId);

        //_name.ShowText(data.name);
        //_icon.sprite = ResourceManager.FindSprite("UI/UITrainingLogo/TrainingLogo", data.icon);

        //for (int i = 0; i < _level.Length; i++)
        //{
        //    _level[i].SetActive(data.level > i);
        //}
    }
}
