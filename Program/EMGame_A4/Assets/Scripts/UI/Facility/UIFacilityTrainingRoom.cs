using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using System;
using XL.Game.Language;
using UnityEngine.Events;

public class UIFacilityTrainingRoom : UIFacilityInfoBase {

    public UIScrollView2 _curFunc, _nextFunc;

    private List<List<int>> _curTrainPlan, _nextTrainPlan;

    protected override void Awake()
    {
        base.Awake();
        _curFunc.Init(OnItemUpdateCur);
        _nextFunc.Init(OnItemUpdateNext);
    }

    #region scroll update
    bool OnItemUpdateCur(bool init, int index, GameObject item)
    {
        if (null == _curTrainPlan || index >= _curTrainPlan[(int)GameManager.Instance._game.GetPlayerTeam()._data.game].Count)
            return false;

        item.GetComponent<UIFacilityTrainingRoomItem>().Show(_curTrainPlan[(int)GameManager.Instance._game.GetPlayerTeam()._data.game][index]);
        return true;
    }

    //bool OnItemUpdateCurMoba(bool init, int index, GameObject item)
    //{
    //    if (null == _curTrainPlan || index >= _curTrainPlan[1].Count)
    //        return false;

    //    item.GetComponent<UIFacilityTrainingRoomItem>().Show(_curTrainPlan[1][index]);
    //    return true;
    //}

    bool OnItemUpdateNext(bool init, int index, GameObject item)
    {
        if (null == _nextTrainPlan || index >= _nextTrainPlan[(int)GameManager.Instance._game.GetPlayerTeam()._data.game].Count)
            return false;

        item.GetComponent<UIFacilityTrainingRoomItem>().Show(_nextTrainPlan[(int)GameManager.Instance._game.GetPlayerTeam()._data.game][index]);
        return true;
    }

    //bool OnItemUpdateNextMoba(bool init, int index, GameObject item)
    //{
    //    if (null == _nextTrainPlan || index >= _nextTrainPlan[1].Count)
    //        return false;

    //    item.GetComponent<UIFacilityTrainingRoomItem>().Show(_nextTrainPlan[1][index]);
    //    return true;
    //}
    #endregion

    public override void Show()
    {
        base.Show();

        _facility.ResetCenter(_data.name, new string[0], new RectTransform[0], new UnityAction[0]);
    }

    public override void Refresh()
    {
        base.Refresh();


        _curFunc.Reload(null == _curTrainPlan ? 0 : _curTrainPlan[(int)GameManager.Instance._game.GetPlayerTeam()._data.game].Count);
        _nextFunc.Reload(null == _nextTrainPlan ? 0 : _nextTrainPlan[(int)GameManager.Instance._game.GetPlayerTeam()._data.game].Count);
    }
}
