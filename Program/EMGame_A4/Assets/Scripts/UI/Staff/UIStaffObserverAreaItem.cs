using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class UIStaffObserverAreaItem : MonoBehaviour
{
    public int _index;
    public Image _icon;
    public Text _name;
    public Text _level;
    public UIHintCustom _hint;
    public Image _bg;
    public Color[] _color;

	public void Show(EMStaff staff)
    {
        #region 兼容老错存档
        if (staff._data.skillPool.Length <= _index)
        {
            if(_index == 0)
            {
                staff._data.skillPool = new int[] {3 };
            }
            else
            {
                gameObject.SetActive(false);
                return;
            }
        }
        if (staff._data.functionPool.Length <= _index)
        {
            if (_index == 0)
            {
                staff._data.functionPool = new int[] { 42 };
            }
            else
            {
                gameObject.SetActive(false);
                return;
            }
        }
        #endregion

        int level = staff._data.skillPool[_index] - 1;
        EMDivision division = (EMDivision)(staff._data.functionPool[_index] / 10);
        int competitionLevel = staff._data.functionPool[_index] % 10;
        CfgCompetition com = LuaManager.Instance.GetCompetition(competitionLevel, staff._data.game, division);
        _icon.sprite = UICompetitionIcon.GetLogSprite(com.icon);
        _name.ShowText(com.name);
        _level.ShowText(new string[] { "STRINGS.UI.STAFF_DETAIL.LOW", "STRINGS.UI.STAFF_DETAIL.MIDDLE", "STRINGS.UI.STAFF_DETAIL.HIGH" }[level]);
        _hint._content = new string[] { "STRINGS.UI.STAFF_DETAIL.AREAABILITYDESC_LOW", "STRINGS.UI.STAFF_DETAIL.AREAABILITYDESC_MIDDLE", "STRINGS.UI.STAFF_DETAIL.AREAABILITYDESC_HIGH" }[level];
        _bg.color = _color[level];
    }

    public void Show(int level, EMDivision division, int competitionLevel)
    {
        level -= 1;
        CfgCompetition com = LuaManager.Instance.GetCompetition(competitionLevel, GameManager.Instance._game.gameType, division);
        _icon.sprite = UICompetitionIcon.GetLogSprite(com.icon);
        _name.ShowText(com.name);
        _level.ShowText(new string[] { "STRINGS.UI.STAFF_DETAIL.LOW", "STRINGS.UI.STAFF_DETAIL.MIDDLE", "STRINGS.UI.STAFF_DETAIL.HIGH" }[level]);
        _hint._content = new string[] { "STRINGS.UI.STAFF_DETAIL.AREAABILITYDESC_LOW", "STRINGS.UI.STAFF_DETAIL.AREAABILITYDESC_MIDDLE", "STRINGS.UI.STAFF_DETAIL.AREAABILITYDESC_HIGH" }[level];
        _bg.color = _color[level];
    }
}
