using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using XL.Game.Language;

public class UIFPSSkillForget : UIBase
{
    public RectTransform _scrollContent;

    public List<UITeamMemberHead> _members;

    public List<UITeamTacticsDevelopKnowlegdeIcon> _mapKnowledgeIcons;
    public GameObject _noMapKnowledgeTip;
    public Toggle _mapSelectAll;

    public List<UITeamTacticsDevelopKnowlegdeIcon> _skillKnowledgeIcons;
    public GameObject _noSkillKnowledgeTip;
    public Toggle _skillKnowledgeSelectAll;

    public List<UIMapSkillFpsItem> _skillIcons;
    public GameObject _noSkillTip;
    public Toggle _skillSelectAll;

    public Button _btnCancel;
    public Button _btnConfirm;

    private int _selectMemberIndex;
    private List<int> _selectMapIndex, _selectKnowledgeIndex, _selectSkillIndex;

    private List<EMTeamMember.FpsKnowlegde> _mapKnowledges, _skillKnowledges;
    private List<LuaManager.CfgPlayerFpsSkill> _skills;
    private EMTeam _team;
    private EMTeamMember _teammember;

    protected override void Awake()
    {
        base.Awake();
        
        _btnCancel.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, Close);
        _btnConfirm.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, Confirm);

        _mapSelectAll.onValueChanged.AddListener(SelectAllMap);
        _skillKnowledgeSelectAll.onValueChanged.AddListener(SelectAllSkillKnowledge);
        _skillSelectAll.onValueChanged.AddListener(SelectAllSkill);
    }

    void Confirm()
    {
        for (int i = 0; i < _selectMapIndex.Count; i++)
        {
            if (_selectMapIndex[i] == 1)
            {
                _teammember.RemoveKnowledge(_mapKnowledges[i]);
            }
        }

        for (int i = 0; i < _selectKnowledgeIndex.Count; i++)
        {
            if (_selectKnowledgeIndex[i] == 1)
            {
                _teammember.RemoveKnowledge(_skillKnowledges[i]);
            }
        }

        for (int i = 0; i < _selectSkillIndex.Count; i++)
        {
            if (_selectSkillIndex[i] == 1)
            {
                _teammember.RemoveSkill(_skills[i]);
            }
        }
        Close();
    }

    void Close()
    {
        UIManager.Instance.Command(UIOperation.HideStack, UIModelName.FPSMapSkillForget, UIManager.CanvasType.normal);
    }

    void SelectAllMap(bool value)
    {
        for(int i=0;i<_selectMapIndex.Count;i++)
        {
            if(value)
                _selectMapIndex[i] = 1;
            else _selectMapIndex[i] = 0;
        }
        ShowMapKnowledge();

    }

    void SelectAllSkillKnowledge(bool value)
    {
        for (int i = 0; i < _selectKnowledgeIndex.Count; i++)
        {
            if (value)
                _selectKnowledgeIndex[i] = 1;
            else _selectKnowledgeIndex[i] = 0;
        }
        ShowSkillKnowledge();
    }

    void SelectAllSkill(bool value)
    {
        for (int i = 0; i < _selectSkillIndex.Count; i++)
        {
            if (value)
                _selectSkillIndex[i] = 1;
            else _selectSkillIndex[i] = 0;
        }
        ShowMapSkill();
    }

    void ShowMember()
    {
        for (int i = 0; i < _team._data.members.Count; i++)
        {
            if (i >= _members.Count)
            {
                UITeamMemberHead member = Instantiate(_members[0]);
                RectTransform template = _members[0].GetComponent<RectTransform>();
                member.transform.SetParent(template.parent);
                member.transform.localPosition = Vector3.zero;
                member.transform.localScale = Vector3.one;
                _members.Add(member);
            }

            Utility.SetActive(_members[i].gameObject, true);
            _members[i].name = i.ToString();
            _members[i].Show(GameManager.Instance._game.GetTeamMember(_team._data.members[i]));
            _members[i].Selected(i == _selectMemberIndex);
        }

        for (int i = _team._data.members.Count; i < _members.Count; i++)
        {
            Utility.SetActive(_members[i].gameObject, false);
        }

    }

    void ShowMapKnowledge()
    {
        for (int i = 0; i < _mapKnowledges.Count; i++)
        {
            if (i >= _mapKnowledgeIcons.Count)
            {
                UITeamTacticsDevelopKnowlegdeIcon mapIcon = Instantiate(_mapKnowledgeIcons[0]);
                RectTransform template = _mapKnowledgeIcons[0].GetComponent<RectTransform>();
                mapIcon.transform.SetParent(template.parent);
                mapIcon.transform.localPosition = Vector3.zero;
                mapIcon.transform.localScale = Vector3.one;
                _mapKnowledgeIcons.Add(mapIcon);
            }

            Utility.SetActive(_mapKnowledgeIcons[i].gameObject, true);
            _mapKnowledgeIcons[i].name = i.ToString();
            _mapKnowledgeIcons[i].Show(_mapKnowledges[i]);
            _mapKnowledgeIcons[i].Select(_selectMapIndex[i] > 0);

        }

        for (int i = _mapKnowledges.Count; i < _mapKnowledgeIcons.Count; i++)
        {
            Utility.SetActive(_mapKnowledgeIcons[i].gameObject, false);
        }

        if(_mapKnowledges.Count == 0)
        {
            Utility.SetActive(_noMapKnowledgeTip, true);
            Utility.SetActive(_mapSelectAll.gameObject, false);
        }
        else
        {
            Utility.SetActive(_noMapKnowledgeTip, false);
            Utility.SetActive(_mapSelectAll.gameObject, true);
        }

        UpdateState();
    }

    void ShowMapSkill()
    {
        for (int i = 0; i < _skills.Count; i++)
        {
            if (i >= _skillIcons.Count)
            {
                UIMapSkillFpsItem skill = Instantiate(_skillIcons[0]);
                RectTransform template = _skillIcons[0].GetComponent<RectTransform>();
                skill.transform.SetParent(template.parent);
                skill.transform.localPosition = Vector3.zero;
                skill.transform.localScale = Vector3.one;
                _skillIcons.Add(skill);
            }

            Utility.SetActive(_skillIcons[i].gameObject, true);
            _skillIcons[i].name = i.ToString();
            _skillIcons[i].Show(_skills[i]);
            _skillIcons[i].Select(_selectSkillIndex[i]>0);
        }

        for (int i = _skills.Count; i < _skillIcons.Count; i++)
        {
            Utility.SetActive(_skillIcons[i].gameObject, false);
        }

        if (_skills.Count == 0)
        {
            Utility.SetActive(_noSkillTip, true);
            Utility.SetActive(_skillSelectAll.gameObject, false);
        }
        else
        {
            Utility.SetActive(_noSkillTip, false);
            Utility.SetActive(_skillSelectAll.gameObject, true);
        }

        UpdateState();
    }

    void ShowSkillKnowledge()
    {
        for (int i = 0; i < _skillKnowledges.Count; i++)
        {
            if (i >= _skillKnowledgeIcons.Count)
            {
                UITeamTacticsDevelopKnowlegdeIcon mapIcon = Instantiate(_skillKnowledgeIcons[0]);
                RectTransform template = _skillKnowledgeIcons[0].GetComponent<RectTransform>();
                mapIcon.transform.SetParent(template.parent);
                mapIcon.transform.localPosition = Vector3.zero;
                mapIcon.transform.localScale = Vector3.one;
                _skillKnowledgeIcons.Add(mapIcon);
            }

            Utility.SetActive(_skillKnowledgeIcons[i].gameObject, true);
            _skillKnowledgeIcons[i].name = i.ToString();
            _skillKnowledgeIcons[i].Show(_skillKnowledges[i]);
            _skillKnowledgeIcons[i].Select(_selectKnowledgeIndex[i]>0);
        }

        for (int i = _skillKnowledges.Count; i < _skillKnowledgeIcons.Count; i++)
        {
            Utility.SetActive(_skillKnowledgeIcons[i].gameObject, false);
        }

        if (_skillKnowledges.Count == 0)
        {
            Utility.SetActive(_noSkillKnowledgeTip, true);
            Utility.SetActive(_skillKnowledgeSelectAll.gameObject, false);
        }
        else
        {
            Utility.SetActive(_noSkillKnowledgeTip, false);
            Utility.SetActive(_skillKnowledgeSelectAll.gameObject, true);
        }

        UpdateState();
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        _scrollContent.anchoredPosition = Vector2.zero;

        _team = GameManager.Instance._game.GetPlayerTeam();
        if(_team==null || _team._data.members.Count<=0)
        {
            Close();
            return;
        }

        _selectMemberIndex = -1;
        ShowMember();       
        OnClickMember(_members[0].gameObject);
    }

    public override void Reopen()
    {
        base.Reopen();
        Open();
    }

    public void OnClickMember(GameObject go)
    {
        int select = int.Parse(go.name);
        if (select == _selectMemberIndex)
            return;

        _selectMemberIndex = select;
        _teammember = GameManager.Instance._game.GetTeamMember(_team._data.members[_selectMemberIndex]);
        ShowMember();


        this._mapKnowledges = new List<EMTeamMember.FpsKnowlegde>();
        this._selectMapIndex = new List<int>();
        for (int i = 0; i < _teammember.fpsKnowlegdes.Count; i++)
        {
            if (_teammember.fpsKnowlegdes[i].IsMapKnowlegde())
            {
                this._mapKnowledges.Add(_teammember.fpsKnowlegdes[i]);
                this._selectMapIndex.Add(0);
            } 
        }

        this._skillKnowledges = new List<EMTeamMember.FpsKnowlegde>();
        this._selectKnowledgeIndex = new List<int>();
        for (int i = 0; i < _teammember.fpsKnowlegdes.Count; i++)
        {
            if (!_teammember.fpsKnowlegdes[i].IsMapKnowlegde())
            {
                _skillKnowledges.Add(_teammember.fpsKnowlegdes[i]);
                _selectKnowledgeIndex.Add(0);
            }
               
        }

        this._skills = new List<LuaManager.CfgPlayerFpsSkill>();
        this._selectSkillIndex = new List<int>();
        for (int i = 0; i < _teammember.fpsSkills.Count; i++)
        {
            LuaManager.CfgPlayerFpsSkill skill = LuaManager.Instance.GetFPSSkill(_teammember.fpsSkills[i].skillID);
            if(skill!=null)
            {
                _skills.Add(skill);
                this._selectSkillIndex.Add(0);
            }
        }

        ShowMapKnowledge();
        ShowSkillKnowledge();
        ShowMapSkill();

        _mapSelectAll.isOn = false;
        _skillKnowledgeSelectAll.isOn = false;
        _skillSelectAll.isOn = false;

    }

    public void OnClickMap(GameObject go)
    {
        int select = int.Parse(go.name);
 
        if(_selectMapIndex[select] >0)
        {
            _selectMapIndex[select] = 0;
        }
        else
        {
            _selectMapIndex[select] = 1;
        }
        ShowMapKnowledge();
    }

    public void OnClickSkillKnowledge(GameObject go)
    {
        int select = int.Parse(go.name);
        if (_selectKnowledgeIndex[select] > 0)
        {
            _selectKnowledgeIndex[select] = 0;
        }
        else
        {
            _selectKnowledgeIndex[select] = 1;
        }
        ShowSkillKnowledge();
    }

    public void OnClickSkill(GameObject go)
    {
        int select = int.Parse(go.name);
        if (_selectSkillIndex[select] > 0)
        {
            _selectSkillIndex[select] = 0;
        }
        else
        {
            _selectSkillIndex[select] = 1;
        }
        ShowMapSkill();
    }

    void UpdateState()
    {
        bool forget = false;
        for (int i = 0; i < _selectMapIndex.Count; i++)
        {
            if (_selectMapIndex[i] == 1)
            {
                forget = true;
                break;
            }
        }
 
        for (int i = 0; i < _selectKnowledgeIndex.Count; i++)
        {
            if (_selectKnowledgeIndex[i] == 1)
            {
                forget = true;
                break;
            }
        }
   
        for (int i = 0; i < _selectSkillIndex.Count; i++)
        {
            if (_selectSkillIndex[i] == 1)
            {
                forget = true;
                break;
            }
        }

        _btnConfirm.interactable = forget;
    }
}
