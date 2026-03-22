using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using System;

public class UICommunicationTrainItem : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public GameObject _bg;
    public Text _position;
    public Text _expLevel;
    public Image _expBg;
    public GameObject[] _skill;
    public UITeamTacticsDevelopHereIcon[] _skillIcon;
    public Text[] _skillLevel;
    public Image[] _skillLevelBg;
    public UICommunicationTrainItemTip _tip;

    private bool _isOn;
    public CursorManager.CursorState _cursorState = CursorManager.CursorState.Tooltip;

    private int _index;
    private LuaManager.CfgCommunicationExp _cfgExp;
    private LuaManager.CfgCommunicationSkill _cfgSkill;

    public void Show(int index, LuaManager.CfgCommunicationExp cfgExp, LuaManager.CfgCommunicationSkill cfgSkill)
    {
        _index = index;
        _cfgExp = cfgExp;
        _cfgSkill = cfgSkill;

        _position.ShowText(GameManager.Instance._game.gameType.ToString().ToLower() + "." + (GameManager.Instance._game.gameType == EMGameType.MOBA ? Enum.GetNames(typeof(EMGamePositionMoba))[index] : Enum.GetNames(typeof(EMGamePositionFPS))[index]));

        ShowLevel(cfgExp.expLevel[index], _expLevel, _expBg);

        foreach (var item in _skill)
        {
            Utility.SetActive(item, false);
        }

        int num = 0;
        foreach (var item in cfgSkill.skillItems[index])
        {
            if(!item.type.Contains(EMMobaUnderstandType.NONE))
            {
                Utility.SetActive(_skill[num], false);
                ShowLevel(item.level[0], _skillLevel[num], _skillLevelBg[num]);
                _skillIcon[num].Show(new EMTeamMember.MemberSkillItem(item.type[0], 0, item.param[0]));
                num++;
                if (num >= _skill.Length)
                    break;
            }
        }
    }

    void ShowLevel(int level, Text text, Image bg)
    {
        switch(level)
        {
            case -1:
                text.ShowText("word.mcm_GoldNeedLow");
                bg.color = new Color(141 / 255f, 66 / 255f, 78 / 255f, 1);
                break;
            case 0:
                text.ShowText("word.mcm_GoldNeedMedium");
                bg.color = new Color(129 / 255f, 103 / 255f, 70 / 255f, 1);
                break;
            case 1:
                text.ShowText("word.mcm_GoldNeedHigh");
                bg.color = new Color(58 / 255f, 123 / 255f, 124 / 255f, 1);
                break;
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        _isOn = true;
        Utility.SetActive(_bg, true);
        _tip.Show(_index,_cfgExp,_cfgSkill);
 
        Utility.SetActive(_tip.gameObject,true);

        _tip.transform.SetParent(this.transform);
        _tip.GetComponent<RectTransform>().anchoredPosition = new Vector2(this.GetComponent<RectTransform>().sizeDelta.x,0);

        Canvas canvas = this.GetComponentInParent<Canvas>();
        _tip.transform.SetParent(canvas.transform);
        _tip.GetComponent<RectTransform>().SetAsLastSibling();
         
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        _isOn = false;
        Utility.SetActive(_bg, false);
     
        Utility.SetActive(_tip.gameObject, false);

        _tip.GetComponent<RectTransform>().anchoredPosition = new Vector2(this.GetComponent<RectTransform>().sizeDelta.x, 0);
         
    }

    void OnDisable()
    {
        OnPointerExit(null);
    }

    void Update()
    {
        if (_isOn && _cursorState != CursorManager.CursorState.Normal)
        {
            UIManager.Instance.CursorManager.State = _cursorState;
        }
    }
}
