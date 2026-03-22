using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;
using XL.Game.Language;

public class UITrainingChange : MonoBehaviour
{
    public UIScrollView2 _contractItem;
    public Dropdown _timeType;

    private EMTeamMember MyMember;
    private TrainingData myData;
    private float[] UseArrayAdd;
    private float[] UseArray;

    void Awake()
    {
        _contractItem.Init(new UIScrollView2.ItemUpdateDeleget(OnContractItem));
    }

    bool OnContractItem(bool init, int index, GameObject item)
    {
        if (init)
            return false;

        if (index >= UseArray.Length)
            return false;

        item.gameObject.name = index.ToString();
        item.GetComponent<UITrainingChangeItem>().ShowItem(MyMember,UseArray[index],UseArrayAdd[index],index);

        return true;
    }

    public void ShowChange(EMTeamMember member)
    {
        MyMember = member;
        myData = new TrainingData(MyMember._data.id);
        if (GameManager.Instance._game._trainingManager._trainingPlanData.ContainsKey(MyMember._data.id))
            myData = Utility.Clone(GameManager.Instance._game._trainingManager._trainingPlanData[MyMember._data.id]);

        UseArrayAdd = new float[MyMember._data.abilityNew.Length];
        UseArray = new float[MyMember._data.abilityNew.Length];
        if (null != myData._latestWeekDataAdd)
        {
            for (int i = 0; i < UseArrayAdd.Length; i++)
            {
                UseArrayAdd[i] = myData._latestWeekDataAdd[i];
            }
        }
        if (null != myData._latestWeekData)
        {
            for (int i = 0; i < UseArray.Length; i++)
            {
                UseArray[i] = myData._latestWeekData[i];
            }
        }

        _contractItem.Reload(MyMember._data.abilityNew.Length);

        Dropdown.OptionDataList dropData = new Dropdown.OptionDataList();
        dropData.options = new List<Dropdown.OptionData>();
        dropData.options.Add(new Dropdown.OptionData(Language.Instance.GetText("STRINGS.UI.TRAINING.BASE.LASTWEEK")));
        dropData.options.Add(new Dropdown.OptionData(Language.Instance.GetText("STRINGS.UI.TRAINING.BASE.LASTMONTH")));
        dropData.options.Add(new Dropdown.OptionData(Language.Instance.GetText("STRINGS.UI.TRAINING.BASE.LASTYEAR")));

        _timeType.ClearOptions();
        _timeType.AddOptions(dropData.options);
        _timeType.onValueChanged.AddListener(OnGameTypeChanged);
    }

    void OnGameTypeChanged(int value)
    {
        UseArrayAdd = new float[MyMember._data.abilityNew.Length];
        UseArray = new float[MyMember._data.abilityNew.Length];
        if (value == 0)//week
        {
            UseArrayAdd = myData._latestWeekDataAdd;
            UseArray = myData._latestWeekData;
        }
        else if (value == 1)//month
        {
            UseArrayAdd = myData._latestMonthDataAdd;
            UseArray = myData._latestMonthData;
        }
        else if (value == 2)//year
        {
            UseArrayAdd = myData._latestYearDataAdd;
            UseArray = myData._latestYearData;
        }
        _contractItem.Refresh();
    }
}
