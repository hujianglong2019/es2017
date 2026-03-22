using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

using Sirenix.OdinInspector;
using Sirenix.Serialization;
using Sirenix.OdinInspector.Editor;
using Sirenix.Utilities.Editor;
using Sirenix.Utilities;

using NodeCanvas.DialogueTrees;
using ParadoxNotion.Design;

[CustomEditor(typeof(ModScheduleManager))]
public class ModScheduleManagerEditor : OdinEditor
{
    ModScheduleManager _manager;

    SerializedProperty _schedules;

    protected override void OnEnable()
    {
        base.OnEnable();

        _manager = target as ModScheduleManager;
        _schedules = serializedObject.FindProperty("_schedulesOfTheDay");

        if(_manager._schedules == null || _manager._schedules.Count == 0)
        {
            DateTime start = new DateTime(_manager._startYear, _manager._startMonth, _manager._startDay);
            DateTime end = new DateTime(_manager._endYear, _manager._endMonth, _manager._endDay);

            _manager._schedules = new List<CfgCareerScheduleDay>();
            for (int i = 0; i < (end - start).Days; i++)
            {
                _manager._schedules.Add(null);
            }
        }

        RefreshSchedules();
    }

    void RefreshSchedules()
    {
        //_manager._schedulesOfTheDay = _manager.GetScheduleOfTheDay(new DateTime(_manager._currYear, _manager._currMonth, _manager._currDay));
    }

    bool ResetSchedules(DateTime newStart, DateTime newEnd)
    {
        if (newEnd <= newStart)
            return false;

        DateTime start = new DateTime(_manager._startYear, _manager._startMonth, _manager._startDay);
        DateTime end = new DateTime(_manager._endYear, _manager._endMonth, _manager._endDay);
        if (newStart < start)
        {
            for (int i = 0; i < (start - newStart).Days; i++)
            {
                _manager._schedules.Insert(0, null);
            }
        }
        else if(newStart > start)
        {
            for (int i = 0; i < (newStart - start).Days; i++)
            {
                _manager._schedules.RemoveAt(0);
            }
        }

        if(newEnd > end)
        {
            for (int i = 0; i < (newEnd - end).Days; i++)
            {
                _manager._schedules.Add(null);
            }
        }
        else if(newEnd < end)
        {
            for (int i = 0; i < (end - newEnd).Days; i++)
            {
                _manager._schedules.RemoveAt(_manager._schedules.Count - 1);
            }
        }

        return true;
    }

    /**
    public override void OnInspectorGUI()
    {
        DateTime start = new DateTime(_manager._startYear, _manager._startMonth, _manager._startDay);
        DateTime end = new DateTime(_manager._endYear, _manager._endMonth, _manager._endDay);
        DateTime current = new DateTime(_manager._currYear, _manager._currMonth, _manager._currDay);

        SirenixEditorGUI.BeginIndentedHorizontal();

        GUILayout.Label("起:");

        int startYear = EditorGUILayout.IntField(_manager._startYear);
        if(startYear != _manager._startYear)
        {
            DateTime newStart = new DateTime(startYear, _manager._startMonth, _manager._startDay);
            if(newStart < end)
            {
                if (EditorUtility.DisplayDialog("", "修改日期会导致日程配置变化，确定吗？", "确定", "取消"))
                {
                    if (ResetSchedules(newStart, end))
                    {
                        _manager._startYear = startYear;
                        start = newStart;

                        if(current < start)
                        {
                            current = start;
                            _manager._currYear = startYear;
                            RefreshSchedules();
                        }
                    }
                }
            }
        }

        GUILayout.Label("年");

        int startMonth = EditorGUILayout.IntField(_manager._startMonth);
        if (startMonth != _manager._startMonth)
        {
            DateTime newStart = new DateTime(_manager._startYear, startMonth, _manager._startDay);
            if (newStart < end)
            {
                if (EditorUtility.DisplayDialog("", "修改日期会导致日程配置变化，确定吗？", "确定", "取消"))
                {
                    if (ResetSchedules(newStart, end))
                    {
                        _manager._startMonth = startMonth;
                        start = newStart;

                        if (current < start)
                        {
                            current = start;
                            _manager._currMonth = startMonth;
                            RefreshSchedules();
                        }
                    }
                }
            }
        }

        GUILayout.Label("月");

        int startDay = EditorGUILayout.IntField(_manager._startDay);
        if (startDay != _manager._startDay)
        {
            DateTime newStart = new DateTime(_manager._startYear, _manager._startMonth, startDay);
            if (newStart < end)
            {
                if (EditorUtility.DisplayDialog("", "修改日期会导致日程配置变化，确定吗？", "确定", "取消"))
                {
                    if (ResetSchedules(newStart, end))
                    {
                        _manager._startDay = startDay;
                        start = newStart;

                        if (current < start)
                        {
                            current = start;
                            _manager._currDay = startDay;
                            RefreshSchedules();
                        }
                    }
                }
            }
        }

        GUILayout.Label("日");

        GUILayout.Label("        止:");

        int endYear = EditorGUILayout.IntField(_manager._endYear);
        if (endYear != _manager._endYear)
        {
            DateTime newEnd = new DateTime(endYear, _manager._endMonth, _manager._endDay);
            if (newEnd > start)
            {
                if (EditorUtility.DisplayDialog("", "修改日期会导致日程配置变化，确定吗？", "确定", "取消"))
                {
                    if (ResetSchedules(start, newEnd))
                    {
                        _manager._endYear = endYear;
                        end = newEnd;

                        if (current > end)
                        {
                            current = end;
                            _manager._currYear = endYear;
                            RefreshSchedules();
                        }
                    }
                }
            }
        }

        GUILayout.Label("年");

        int endMonth = EditorGUILayout.IntField(_manager._endMonth);
        if (endMonth != _manager._endMonth)
        {
            DateTime newEnd = new DateTime(_manager._endYear, endMonth, _manager._endDay);
            if (newEnd > start)
            {
                if (EditorUtility.DisplayDialog("", "修改日期会导致日程配置变化，确定吗？", "确定", "取消"))
                {
                    if (ResetSchedules(start, newEnd))
                    {
                        _manager._endMonth = endMonth;
                        end = newEnd;

                        if (current > end)
                        {
                            current = end;
                            _manager._currMonth = endMonth;
                            RefreshSchedules();
                        }
                    }
                }
            }
        }

        GUILayout.Label("月");

        int endDay = EditorGUILayout.IntField(_manager._endDay);
        if (endDay != _manager._endDay)
        {
            DateTime newEnd = new DateTime(_manager._endYear, _manager._endMonth, endDay);
            if (newEnd > start)
            {
                if (EditorUtility.DisplayDialog("", "修改日期会导致日程配置变化，确定吗？", "确定", "取消"))
                {
                    if (ResetSchedules(start, newEnd))
                    {
                        _manager._endDay = endDay;
                        end = newEnd;

                        if (current > end)
                        {
                            current = end;
                            _manager._currDay = endDay;
                            RefreshSchedules();
                        }
                    }
                }
            }
        }

        GUILayout.Label("日");

        SirenixEditorGUI.EndIndentedHorizontal();

        GUILayout.Label("");

        SirenixEditorGUI.BeginIndentedHorizontal();

        if (SirenixEditorGUI.IconButton(EditorIcons.TriangleLeft, 32, 32))
        {
            if(current > start)
            //if(current.Year > start.Year || (current.Year == start.Year && current.DayOfYear > start.DayOfYear))
            {
                current = current.AddDays(-1);
                _manager._currYear = current.Year;
                _manager._currMonth = current.Month;
                _manager._currDay = current.Day;

                RefreshSchedules();
            }
        }

        GUILayout.FlexibleSpace();

        int year = EditorGUILayout.IntField(_manager._currYear, GUILayout.Width(40));
        if(year != _manager._currYear)
        {
            DateTime newTime = new DateTime(year, _manager._currMonth, _manager._currDay);
            if(newTime >= start && newTime <= end)
            {
                _manager._currYear = year;
                current = newTime;
                RefreshSchedules();
            }
        }

        GUILayout.Label("年");

        int month = EditorGUILayout.IntField(_manager._currMonth, GUILayout.Width(20));
        if (month != _manager._currMonth)
        {
            DateTime newTime = new DateTime(_manager._currYear, month, _manager._currDay);
            if (newTime >= start && newTime <= end)
            {
                _manager._currMonth = month;
                current = newTime;
                RefreshSchedules();
            }
        }

        GUILayout.Label("月");

        int day = EditorGUILayout.IntField(_manager._currDay, GUILayout.Width(20));
        if (day != _manager._currDay)
        {
            DateTime newTime = new DateTime(_manager._currYear, _manager._currMonth, day);
            if (newTime >= start && newTime <= end)
            {
                _manager._currDay = day;
                current = newTime;
                RefreshSchedules();
            }
        }

        GUILayout.Label("日");

        GUILayout.FlexibleSpace();

        if (SirenixEditorGUI.IconButton(EditorIcons.TriangleRight, 32, 32))
        {
            if(current < end)
            //if (current.Year < end.Year || (current.Year == end.Year && current.DayOfYear < end.DayOfYear))
            {
                current = current.AddDays(1);
                _manager._currYear = current.Year;
                _manager._currMonth = current.Month;
                _manager._currDay = current.Day;

                RefreshSchedules();
            }
        }

        SirenixEditorGUI.EndIndentedHorizontal();

        base.OnInspectorGUI();
    }
    **/

    public override void OnInspectorGUI()
    {
        #region Top Date Setting
        DateTime start = new DateTime(_manager._startYear, _manager._startMonth, _manager._startDay);
        DateTime end = new DateTime(_manager._endYear, _manager._endMonth, _manager._endDay);
        DateTime current = new DateTime(_manager._currYear, _manager._currMonth, _manager._currDay);

        SirenixEditorGUI.BeginIndentedHorizontal();

        GUILayout.Label("起:");

        int startYear = EditorGUILayout.IntField(_manager._startYear);
        if (startYear != _manager._startYear)
        {
            DateTime newStart = new DateTime(startYear, _manager._startMonth, _manager._startDay);
            if (newStart < end)
            {
                if (EditorUtility.DisplayDialog("", "修改日期会导致日程配置变化，确定吗？", "确定", "取消"))
                {
                    if (ResetSchedules(newStart, end))
                    {
                        _manager._startYear = startYear;
                        start = newStart;

                        if (current < start)
                        {
                            current = start;
                            _manager._currYear = startYear;
                            RefreshSchedules();
                        }
                    }
                }
            }
        }

        GUILayout.Label("年");

        int startMonth = EditorGUILayout.IntField(_manager._startMonth);
        if (startMonth != _manager._startMonth)
        {
            DateTime newStart = new DateTime(_manager._startYear, startMonth, _manager._startDay);
            if (newStart < end)
            {
                if (EditorUtility.DisplayDialog("", "修改日期会导致日程配置变化，确定吗？", "确定", "取消"))
                {
                    if (ResetSchedules(newStart, end))
                    {
                        _manager._startMonth = startMonth;
                        start = newStart;

                        if (current < start)
                        {
                            current = start;
                            _manager._currMonth = startMonth;
                            RefreshSchedules();
                        }
                    }
                }
            }
        }

        GUILayout.Label("月");

        int startDay = EditorGUILayout.IntField(_manager._startDay);
        if (startDay != _manager._startDay)
        {
            DateTime newStart = new DateTime(_manager._startYear, _manager._startMonth, startDay);
            if (newStart < end)
            {
                if (EditorUtility.DisplayDialog("", "修改日期会导致日程配置变化，确定吗？", "确定", "取消"))
                {
                    if (ResetSchedules(newStart, end))
                    {
                        _manager._startDay = startDay;
                        start = newStart;

                        if (current < start)
                        {
                            current = start;
                            _manager._currDay = startDay;
                            RefreshSchedules();
                        }
                    }
                }
            }
        }

        GUILayout.Label("日");

        GUILayout.Label("        止:");

        int endYear = EditorGUILayout.IntField(_manager._endYear);
        if (endYear != _manager._endYear)
        {
            DateTime newEnd = new DateTime(endYear, _manager._endMonth, _manager._endDay);
            if (newEnd > start)
            {
                if (EditorUtility.DisplayDialog("", "修改日期会导致日程配置变化，确定吗？", "确定", "取消"))
                {
                    if (ResetSchedules(start, newEnd))
                    {
                        _manager._endYear = endYear;
                        end = newEnd;

                        if (current > end)
                        {
                            current = end;
                            _manager._currYear = endYear;
                            RefreshSchedules();
                        }
                    }
                }
            }
        }

        GUILayout.Label("年");

        int endMonth = EditorGUILayout.IntField(_manager._endMonth);
        if (endMonth != _manager._endMonth)
        {
            DateTime newEnd = new DateTime(_manager._endYear, endMonth, _manager._endDay);
            if (newEnd > start)
            {
                if (EditorUtility.DisplayDialog("", "修改日期会导致日程配置变化，确定吗？", "确定", "取消"))
                {
                    if (ResetSchedules(start, newEnd))
                    {
                        _manager._endMonth = endMonth;
                        end = newEnd;

                        if (current > end)
                        {
                            current = end;
                            _manager._currMonth = endMonth;
                            RefreshSchedules();
                        }
                    }
                }
            }
        }

        GUILayout.Label("月");

        int endDay = EditorGUILayout.IntField(_manager._endDay);
        if (endDay != _manager._endDay)
        {
            DateTime newEnd = new DateTime(_manager._endYear, _manager._endMonth, endDay);
            if (newEnd > start)
            {
                if (EditorUtility.DisplayDialog("", "修改日期会导致日程配置变化，确定吗？", "确定", "取消"))
                {
                    if (ResetSchedules(start, newEnd))
                    {
                        _manager._endDay = endDay;
                        end = newEnd;

                        if (current > end)
                        {
                            current = end;
                            _manager._currDay = endDay;
                            RefreshSchedules();
                        }
                    }
                }
            }
        }

        GUILayout.Label("日");

        SirenixEditorGUI.EndIndentedHorizontal();

        GUILayout.Label("-----------------------------------------------------------------------------------");
        #endregion

        //列出所有月份
        for (int i = start.Year; i <= end.Year; i++)
        {
            int monthFrom = 1, monthTo = 12;

            if(i == start.Year && i == end.Year)
            {
                monthFrom = start.Month;
                monthTo = end.Month;
            }
            else if(i == start.Year)
            {
                monthFrom = start.Month;
            }
            else if(i == end.Year)
            {
                monthTo = end.Month;
            }

            for (int j = monthFrom; j <= monthTo; j++)
            {
                SirenixEditorGUI.BeginIndentedHorizontal();
                EditorGUILayout.PrefixLabel(i + " 年 " + j + " 月");
                if (SirenixEditorGUI.IconButton(EditorIcons.SettingsCog))
                {
                    ScheduleMonthWindow itemWindow = ScheduleMonthWindow.OpenWindow(_manager, i, j);
                }
                SirenixEditorGUI.EndIndentedHorizontal();
            }
        }
    }
}

public class ScheduleMonthWindow : OdinMenuEditorWindow
{
    public static ScheduleMonthWindow instance;

    public static ScheduleMonthWindow OpenWindow(ModScheduleManager manager, int year, int month)
    {
        //ModWindow._windowCounter++;

        //创建窗口
        //Rect wr = new Rect(0, 100, 1000, 900);
        ScheduleMonthWindow window = GetWindow<ScheduleMonthWindow>(true, year + "." + month, true);

        instance = window;

        window.position = GUIHelper.GetEditorWindowRect().AlignCenter(840, 760);

        window._manager = manager;
        window._year = year;
        window._month = month;
        window.Init();

        return window;
    }

    [HideInInspector]
    public ModScheduleManager _manager;
    [HideInInspector]
    public int _year, _month;

    public List<DateTime> _days;
    private GUIStyle _dayStyle;

    private InspectorContextMenu menu
    {
        get
        {
            if (m_Menu == null)
                m_Menu = new InspectorContextMenu();
            return m_Menu;
        }
    }

    public int _selectIndex;
    private InspectorContextMenu m_Menu;

    public void Init()
    {
        //计算要显示的日子 
        _days = new List<DateTime>();
        DateTime dayFirst = new DateTime(_year, _month, 1);
        int daysBefore = (dayFirst.DayOfWeek == DayOfWeek.Sunday) ? 7 : (int)dayFirst.DayOfWeek;
        for (int i = daysBefore; i > 0; i--)
        {
            _days.Add(dayFirst.AddDays(-i));
        }
        for (int i = 0; i < 42 - daysBefore; i++)
        {
            _days.Add(dayFirst.AddDays(i));
        }
        //削去不在日程范围中的日子
        for (int i = 0; i < _days.Count; i++)
        {
            if (_days[i] < new DateTime(_manager._startYear, _manager._startMonth, _manager._startDay))
                _days[i] = new DateTime(1970, 1, 1);
            else if (_days[i] >= new DateTime(_manager._endYear, _manager._endMonth, _manager._endDay))
                _days[i] = new DateTime(1970, 1, 1);
        }

        _dayStyle = GUIStyle.none;
        _dayStyle.fontSize = 18;
        _dayStyle.fontStyle = FontStyle.Bold;
    }

    protected override OdinMenuTree BuildMenuTree()
    {
        OdinMenuTree tree = new OdinMenuTree(supportsMultiSelect: true)
            {
                { "Schedule",  _manager,    EditorIcons.Pen},
            };

        return tree;
    }

    protected override void OnGUI()
    {
        //base.OnGUI();

        Rect rect = new Rect(0, 20, 90, 60);

        for (int i = 0; i < 7; i++)
        {
            rect.x = 110 * i + 50;
            GUI.Label(rect, ((DayOfWeek)i).ToString());
        }

        for (int i = 0; i < 6; i++)
        {
            for (int j = 0; j < 7; j++)
            {
                DrawScheduleItem(j, i);
            }
        }

        if (Event.current.type == EventType.MouseDown && Event.current.button == 1)
        {
            _selectIndex = GetSheduleItemIndexByPosition(Event.current.mousePosition);
            if (_selectIndex < 0)
                return;

            menu.ShowMenu();
            Event.current.Use();
        }
    }

    void DrawScheduleItem(int indexX, int indexY)
    {
        int index = indexY * 7 + indexX;
        if (_days[index] == new DateTime(1970, 1, 1))
            return;

        CfgCareerScheduleDay day = _manager.GetScheduleOfTheDay(_days[index]);
        CfgCareerSchedule[] info;
        if (day != null)
            info = day._schedules;
        else
            info = new CfgCareerSchedule[3];

        //BG
        Rect rect = new Rect(40 + 110 * indexX, 70 + 110 * indexY, 90, 90);
        GUI.DrawTexture(rect, _days[index].Month == _month ? EditorGUIUtility.whiteTexture : null);
        //Day Text
        GUI.Label(rect, _days[index].Day.ToString(), _dayStyle);
        //Setting button
        Rect btnRect = new Rect(rect.x, rect.y + 20, 90, 20);
        _manager._schedules[_manager.GetGetScheduleIndexOfTheDay(_days[index])] = (CfgCareerScheduleDay)EditorGUI.ObjectField(btnRect, "", _manager._schedules[_manager.GetGetScheduleIndexOfTheDay(_days[index])], typeof(CfgCareerScheduleDay), false);
        //Simple info
        Rect rectInfo = new Rect(rect.x, rect.y + 25, 90, 20);
        for (int i = 0; i < info.Length; i++)
        {
            rectInfo.y += 15;
            if(null != info[i])
                GUI.Label(rectInfo, info[i]._type + "  " + info[i]._summary);
        }
    }

    int GetSheduleItemIndexByPosition(Vector2 pos)
    {
        for (int i = 0; i < 6; i++)
        {
            for (int j = 0; j < 7; j++)
            {
                int x = 40 + 110 * j;
                int y = 70 + 110 * i;
                if (pos.x >= x && pos.x <= x + 90 && pos.y >= y && pos.y <= y + 90)
                {
                    if(_days[i * 7 + j] != new DateTime(1970, 1, 1))
                        return i * 7 + j;
                }
            }
        }

        return -1;
    }

    static CfgCareerScheduleDay schedules;

    [InspectorContextMenuItem("Copy")]
    static void Copy()
    {
        if(instance._selectIndex > 0)
        {
            schedules = instance._manager.GetScheduleOfTheDay(instance._days[instance._selectIndex]);
        }
    }

    [InspectorContextMenuItem("Paste")]
    static void Paste()
    {
        if(null != schedules)
        {
            instance._manager._schedules[instance._manager.GetGetScheduleIndexOfTheDay(instance._days[instance._selectIndex])] = schedules;
        }
    }
}