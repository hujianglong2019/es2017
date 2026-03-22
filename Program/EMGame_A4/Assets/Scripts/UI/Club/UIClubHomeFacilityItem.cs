using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using XL.Game.Language;

public class UIClubHomeFacilityItem : MonoBehaviour
{
    public Text title;
    public UIOverallStar star;

    public void Show(LuaManager.CfgRoomData roomData)
    {
        title.text = Language.Instance.GetText(roomData.name);
        star.Show(roomData.level,1, roomData.level);
    }
}
