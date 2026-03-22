using UnityEngine;
using System;
using System.Collections.Generic;
using UnityEngine.UI;
using XL.Game.Language;

public class UIEmailContentFacilityComplete : UIEmailContentItem {

    protected List<int> _roomInfo;
    protected List<List<int>> _curTrainPlan;
    protected List<int> _mediaID;
    protected LuaManager.CfgRoomData _roomData;

    public Image _icon;
    public Text _desc;
    public Text _level;
    public Text _function;
    public Text _funcText;
    public Text _fee;

    public GameObject _media;
    public GameObject[] _mediaItems;

    public override void ShowContent(UIEmailContent baseContent, EmailData data)
    {
        base.ShowContent(baseContent,data);

        _roomInfo = _data.data as List<int>;
        _roomData = LuaManager.Instance.GetFacilityRoomData(_roomInfo[0], _roomInfo[1]);

        if (_roomInfo[0] == (int)EMRoomType.Home)
        {
            _icon.sprite = ResourceManager.FindSprite("Build/Facility/Icon", _roomData.icon);
        }
        else
        {
            int level = GameManager.Instance._game._facilityLevel;
            Sprite sp = ResourceManager.FindSprite("Build/Facility/Icon/" + _roomData.icon + "/Level" + level, _roomData.icon + (_roomInfo[1] == 0 ? 1 : _roomInfo[1]).ToString());
            if (null == sp)
            {
                level++;
                while (sp == null && level <= 3) //基地最大三级
                {
                    sp = ResourceManager.FindSprite("Build/Facility/Icon/" + _roomData.icon + "/Level" + level, _roomData.icon + (_roomInfo[1] == 0 ? 1 : _roomInfo[1]).ToString());
                    level++;
                }
            }
            _icon.sprite = sp;
        }

        _desc.ShowText(_roomData.description);
        _level.text = Language.Instance.GetText("STRINGS.WORD.LEVEL") + _roomInfo[1].ToString();
        Utility.SetActive(_media, false);
        _funcText.ShowText("STRINGS.UI.FACILITY.EFFECT:");
        if (_roomInfo[0] == (int)EMRoomType.Home)
        {
            string unlock = "";
            for (int i = 0; i < LuaManager.Instance._cfgFacilityData[_roomInfo[1] - 1].room.Length; i++)
            {
                if (LuaManager.Instance._cfgFacilityData[_roomInfo[1] - 1].roomLevel[i] == 0)
                {
                    int unlockId = (int)Enum.Parse(typeof(EMRoomType), LuaManager.Instance._cfgFacilityData[_roomInfo[1] - 1].room[i]);
                    unlock += Language.Instance.GetText(LuaManager.Instance.GetFacilityRoomData(unlockId, 1).name) + "\n";
                }
            }
            _function.text = unlock;
            _funcText.ShowText("STRINGS.UI.FACILITY.UNLOCKFACILITY:");
        }
        else if (_roomInfo[0] == (int)EMRoomType.PeripheralProducts)
        {
            _function.ShowText("STRINGS.UI.FACILITY.PERIPHERALSROOMEFFECT");
        }
        else if (_roomInfo[0] == (int)EMRoomType.Media)
        {
            _function.ShowText("STRINGS.UI.FACILITY.MEDIAROOMEFFECT");
            _mediaID = new List<int>();
            foreach (var item in LuaManager.Instance._mediaPublicity)
            {
                if (GameManager.Instance._game.GetRoomLevel(EMRoomType.Media) == item.Value.lockLevel)
                    _mediaID.Add(item.Key);
            }

            int count = (_mediaID.Count - 1) / 3 + 1;
 
            foreach(var it in _mediaItems)
            {
                Utility.SetActive(it, false);
                for(int childIndex =0; childIndex< it.transform.childCount;childIndex++)
                {
                    Utility.SetActive(it.transform.GetChild(childIndex).gameObject, false);
                }
            }

            for(int i=0;i< count;i++)
            {
                Utility.SetActive(_mediaItems[i], true);
            }

            Utility.SetActive(_media, true);
            for (int i=0;i< _mediaID.Count;i++)
            {
                int groupIndex = i / 3;
                _mediaItems[groupIndex].transform.GetChild(i % 3).name = _mediaID[i].ToString();
                _mediaItems[groupIndex].transform.GetChild(i % 3).GetComponent<UIFacilityMediaItem>().Show(_mediaID[i]);
            }
        }
        else
        {
            LuaManager.CfgRoomFuncData _funcData = LuaManager.Instance.GetFacilityRoomFuncData(_roomInfo[0], _roomInfo[1]);
            string _funcStr = Language.Instance.GetText("STRINGS.UI.FACILITY." + _funcData.func.ToString().ToUpper());
            _funcStr = string.Format(_funcStr,_funcData.value, _funcData.chance); 
            _function.text = _funcStr;
        }

        _fee.text = Utility.GetMoneyWithSymbol(_roomData.cost3, GameConst.CurrencyType(), false);
    }
 
}
