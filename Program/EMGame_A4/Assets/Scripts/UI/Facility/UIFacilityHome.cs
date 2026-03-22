using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using System;
using System.Collections.Generic;
using XL.Game.Language;

public class UIFacilityHome : UIFacilityInfoBase {
    public UIScrollView2 _scroll;

    public Text _nextUnlock;

    private List<UIFacilityNavBar.RoomData> _roomData;

    protected override void Awake()
    {
        base.Awake();
        _scroll.Init(OnItemUpdate);
    }

    protected override void Init()
    {
        _maxLevel = UIFacility.MaxHomeLevel;
    }

    protected override void UpLevel()
    {
        if (GameManager.Instance._game._roomBuilding > 0)
        {
            UIManager.Instance.Command(UIOperation.Show,UIModelName.Dialog,UIManager.CanvasType.top,"", "STRINGS.UI.FACILITY.UPGRADEERROR", UIDialogBtnStat.ok, null);
            return;
        }

        if (LuaManager.Instance.CanHomeLevelUp())
        {
            TransactionItem item = new TransactionItem();
            item.title = Language.Instance.GetText("STRINGS.UI.FACILITY.UPGRADE") + " " + Language.Instance.GetText(_data.name);
            item.cost = -Convert.ToInt64(_dataNext.cost2);
            UIManager.Instance.Command(UIOperation.Show, UIModelName.FinanceExpense, UIManager.CanvasType.top, item, new UIFinanceExpense.UIFinanceExpenseCallBack(LevelUp));
        }
        else
        {
            UIManager.Instance.Command(UIOperation.Show,UIModelName.Dialog,UIManager.CanvasType.top,"", "STRINGS.UI.FACILITY.UPGRADEHOMEERROR", UIDialogBtnStat.ok, null);
        }
    }

    bool OnItemUpdate(bool init, int index, GameObject item)
    {
        if (null == _roomData || index >= _roomData.Count)
            return false;

        if(index % 2 == 0)
            item.transform.GetChild(0).GetComponent<Image>().color = new Color(79 / 255f, 85 / 255f, 113 / 255f, 0.18f);
        else
            item.transform.GetChild(0).GetComponent<Image>().color = new Color(79 / 255f, 85 / 255f, 113 / 255f, 0.25f);

        item.GetComponent<UIFacilityHomeItem>().Show(_roomData[index]._id, _roomData[index]._level);
        item.name = _roomData[index]._id.ToString();
        return true;
    }

	public override void Show()
    {
        base.Show();

        _facility.ResetCenter(_data.name, new string[0], new RectTransform[0], new UnityAction[0]);
    }

    public override void Refresh()
    {
        base.Refresh();

        _facility._navBar.Init();
        _roomData = new List<UIFacilityNavBar.RoomData>();
        for (int i = 0; i < _facility._navBar._roomData.Count; i++)
        {
            if(LuaManager.Instance.GetRoomIsAvailable(_facility._navBar._roomData[i]._id))
            {
                _roomData.Add(_facility._navBar._roomData[i]);
            }
        }
        _scroll.Reload(_roomData.Count);

        if (_level < _maxLevel)
        {
            string unlock = "";
            for (int i = 0; i < LuaManager.Instance._cfgFacilityData[_level].room.Length; i++)
            {
                if(LuaManager.Instance._cfgFacilityData[_level].roomLevel[i] == 0)
                {
                    int unlockId = (int)Enum.Parse(typeof(EMRoomType), LuaManager.Instance._cfgFacilityData[_level].room[i]);
                    unlock += Language.Instance.GetText(LuaManager.Instance.GetFacilityRoomData(unlockId, 1).name) + "\n";
                }
            }
            _nextUnlock.text = unlock;

            _info.anchoredPosition = new Vector2(-334, -224);
            _next.gameObject.SetActive(true);
        }
        else
        {
            _info.anchoredPosition = new Vector2(0, -224);
            _next.gameObject.SetActive(false);
        }
    }
}
