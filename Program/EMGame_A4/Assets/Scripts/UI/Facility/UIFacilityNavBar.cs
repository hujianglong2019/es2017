using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class UIFacilityNavBar : MonoBehaviour {

    public class RoomData
    {
        public int _id;
        public int _level;
        public RoomData(int id, int level)
        {
            _id = id;
            _level = level;
        }
    }

    public UIFacility _facility;

    public GameObject _home;
    public UIScrollView2 _scroll;

    [HideInInspector]
    public List<RoomData> _roomData;

    void Awake()
    {
        _scroll.Init(OnItemUpdate);
    }

    public void Init()
    {
        _roomData = new List<RoomData>();
        foreach (var item in GameManager.Instance._game._roomLevel)
        {
            _roomData.Add(new RoomData(item.Key, item.Value));
        }

        //_roomData.Sort((x, y) => (x._id.CompareTo(y._id)));
        _roomData.Sort(delegate(RoomData left, RoomData right)
        {
            if(left._level > 0 && right._level <= 0)
            {
                return -1;
            }
            else if(right._level > 0 && left._level <= 0)
            {
                return 1;
            }
            else if(left._level > 0 && right._level > 0)
            {
                return left._id.CompareTo(right._id);
            }
            else
            {
                bool leftAvaliable = LuaManager.Instance.GetRoomIsAvailable(left._id);
                bool rightAvaliable = LuaManager.Instance.GetRoomIsAvailable(right._id);
                if ((leftAvaliable && rightAvaliable) || (!leftAvaliable && !rightAvaliable))
                {
                    return left._id.CompareTo(right._id);
                }
                else if(leftAvaliable && !rightAvaliable)
                {
                    return -1;
                }
                else if (!leftAvaliable && rightAvaliable)
                {
                    return 1;
                }
                return 0;
            }
        });
    }

    bool OnItemUpdate(bool init, int index, GameObject item)
    {

        if (null == _roomData || index >= _roomData.Count)
            return false;

        item.GetComponent<UIFacilityNavItem>().Show(_roomData[index]._id, _roomData[index]._level);

        item.name = _roomData[index]._id.ToString();

        return true;
    }

    public void ClickRoom(GameObject g)
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);

        for (int i = 0; i < _scroll._items.Count; i++)
        {
            _scroll._items[i].GetComponent<UIFacilityNavItem>().SetSelect(false);
        }

        g.GetComponent<UIFacilityNavItem>().SetSelect(true);

        int roomId = int.Parse(g.name);
        _facility.OpenRoomPanel(roomId);
    }

    void Refreshselect()
    {
        for (int i = 0; i < _scroll._items.Count; i++)
        {
            if(_scroll._items[i].name.Equals(_facility._activePanel._id.ToString()))
                _scroll._items[i].GetComponent<UIFacilityNavItem>().SetSelect(true);
            else
                _scroll._items[i].GetComponent<UIFacilityNavItem>().SetSelect(false);
        }
    }

    public void Show()
    {
        Init();
        _scroll.Reload(_roomData.Count);
        Refreshselect();
    }

    public void Refresh()
    {
        Init();
        _scroll.ReloadView();
        Refreshselect();
    }
}
