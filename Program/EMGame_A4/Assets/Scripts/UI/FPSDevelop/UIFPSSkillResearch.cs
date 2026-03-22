using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using XL.Game.Language;

public class UIFPSSkillResearch : UIBase
{
    public RectTransform _scrollContent;

    public List<UITeamMemberHead> _members;
    public List<UITeamTacticsDevelopKnowlegdeIcon> _mapKnowledgeIcons;
    public GameObject _noMapKnowledgeTip;
    public List<UIMapSkillFpsItem> _mapSkillIcons;
    public GameObject _mapSkillPanel;
    public List<UITeamTacticsDevelopKnowlegdeIcon> _skillKnowledgeIcons;
    public GameObject _skillKnowledgePanel;

    public GameObject _coachPanel, _coachNo;
    public List<UIStaffHead> _coaches;

    public GameObject _summaryPanel;
    public Text _summary;

    public Button _btnCancel;
    public Button _btnConfirm;

    private int _selectMemberIndex, _selectMapIndex, _selectSkillIndex, _selectCoachIndex;

    private List<EMTeamMember.FpsKnowlegde> _mapKnowledges, _skillKnowledges;
    private List<int> _skillKnowledgeCounts;
    private List<LuaManager.CfgPlayerFpsSkill> _allFpsSkills;
    private EMTeam _team;
    private EMTeamMember _teammember;

    protected override void Awake()
    {
        base.Awake();
        
        _btnCancel.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, Close);
        _btnConfirm.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, Confirm);

    }

    void Confirm()
    {
        if (_teammember == null)
        {
            Close();
            return;
        }
         
        if (_selectMapIndex < 0)
        {
            Close();
            return;
        }

        if (_selectSkillIndex < 0)
        {
            Close();
            return;
        }

        if (_selectCoachIndex < 0)
        {
            Close();
            return;
        }


        List<EMResearchManager.ResearchMaterial> understands = new List<EMResearchManager.ResearchMaterial>();

        //Map
        understands.Add(new EMResearchManager.ResearchMaterial(_mapKnowledges[_selectMapIndex].id, _mapKnowledges[_selectMapIndex].level, _mapKnowledges[_selectMapIndex].param));

        //Skill
        understands.Add(new EMResearchManager.ResearchMaterial(_allFpsSkills[_selectSkillIndex].id, _allFpsSkills[_selectSkillIndex].level, _mapKnowledges[_selectMapIndex].param));
     
        //coach
        int coach = GameManager.Instance._game._staffManager.coaches[_selectCoachIndex];

        _teammember.RemoveKnowledge(_mapKnowledges[_selectMapIndex]);

        for(int i=0;i< _skillKnowledges.Count;i++)
        {
            for(int j=0;j< _skillKnowledgeCounts[i];j++)
                _teammember.RemoveKnowledge( _skillKnowledges[i].GetName());
        } 
          
        GameManager.Instance._game._researchManager.StartFPSMapSkillResearch(_teammember._data.id, understands, coach);

        Close();
    }

    void Close()
    {
        UIManager.Instance.Command(UIOperation.HideStack, UIModelName.FPSMapSkillResearch, UIManager.CanvasType.normal);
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
            bool avaliable = !GameManager.Instance._game._researchManager.IsMemberResearching(_team._data.members[i]);
            Utility.SetActive(_members[i].transform.Find("busy").gameObject, !avaliable);
            _members[i].GetComponent<Button>().enabled = avaliable;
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
            _mapKnowledgeIcons[i].Select(i == _selectMapIndex);

        }

        for (int i = _mapKnowledges.Count; i < _mapKnowledgeIcons.Count; i++)
        {
            Utility.SetActive(_mapKnowledgeIcons[i].gameObject, false);
        }

        if (_mapKnowledges.Count == 0)
        {
            Utility.SetActive(_noMapKnowledgeTip.gameObject, true);
            Utility.SetActive(_mapSkillPanel.gameObject, false);
            Utility.SetActive(_skillKnowledgePanel.gameObject, false);
            Utility.SetActive(_coachPanel.gameObject, false);
            Utility.SetActive(_summaryPanel.gameObject, false);
        }
        else
        {
            Utility.SetActive(_noMapKnowledgeTip.gameObject, false);
            Utility.SetActive(_mapSkillPanel.gameObject, true);
            Utility.SetActive(_skillKnowledgePanel.gameObject, true);
            Utility.SetActive(_coachPanel.gameObject, true);
            Utility.SetActive(_summaryPanel.gameObject, true);
        }
    }

    void ShowMapSkill()
    {
        for (int i = 0; i < _allFpsSkills.Count; i++)
        {
            if (i >= _mapSkillIcons.Count)
            {
                UIMapSkillFpsItem skill = Instantiate(_mapSkillIcons[0]);
                RectTransform template = _mapSkillIcons[0].GetComponent<RectTransform>();
                skill.transform.SetParent(template.parent);
                skill.transform.localPosition = Vector3.zero;
                skill.transform.localScale = Vector3.one;
                _mapSkillIcons.Add(skill);
            }

            Utility.SetActive(_mapSkillIcons[i].gameObject, true);
            _mapSkillIcons[i].name = i.ToString();
            _mapSkillIcons[i].Show(_allFpsSkills[i]);
            _mapSkillIcons[i].Select(i == _selectSkillIndex);

            if(_teammember!=null)
            {
                List<string> knowledge = new List<string>();
                List<int> count = new List<int>();
                _allFpsSkills[i].GetNeedKnowlegdes(out knowledge, out count);

                bool isCanResearch = true;
                for(int j=0;j< knowledge.Count;j++)
                {
                    if(knowledge[j] != EMFPSKnowlegde.MapKnowledge.ToString())
                    {
                        int haveCount = _teammember.GetKnowledgeCount(knowledge[j]);
                        if (haveCount < count[j])
                        {
                            isCanResearch = false;
                            break;
                        }
                    }
                }

                _mapSkillIcons[i].Confict(!isCanResearch);
            }

        }

        for (int i = _allFpsSkills.Count; i < _mapSkillIcons.Count; i++)
        {
            Utility.SetActive(_mapSkillIcons[i].gameObject, false);
        }

    }

    bool ShowNeedKnowledge(LuaManager.CfgPlayerFpsSkill skill)
    {
        _skillKnowledges = new List<EMTeamMember.FpsKnowlegde>();
        _skillKnowledgeCounts = new List<int>();

        if (skill!=null)
        {
            List<string> ks = new List<string>();
             skill.GetNeedKnowlegdes(out ks, out _skillKnowledgeCounts);

            for(int i=0;i< ks.Count;i++)
            {
                LuaManager.CfgPlayerFpsKnowledge know = LuaManager.Instance.GetFPSKnowlegde(ks[i]);
                if(know.type!= EMFPSKnowlegde.MapKnowledge)
                {
                    EMTeamMember.FpsKnowlegde data = new EMTeamMember.FpsKnowlegde(know.id, 0, "");
                    _skillKnowledges.Add(data);
                }
            }
        }

        bool canResearch = true;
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
            _skillKnowledgeIcons[i].Select(false);

            if (_teammember != null)
            {
                int haveCount = _teammember.GetKnowledgeCount(_skillKnowledges[i].GetName());
                if (haveCount < _skillKnowledgeCounts[i])
                {
                    _skillKnowledgeIcons[i].Confict(true);
                    canResearch = false;
                }
                else
                {
                    _skillKnowledgeIcons[i].Confict(false);
                }

                _skillKnowledgeIcons[i].ShowNeedCount(haveCount, _skillKnowledgeCounts[i]);
            }
        }

        for (int i = _skillKnowledges.Count; i < _skillKnowledgeIcons.Count; i++)
        {
            Utility.SetActive(_skillKnowledgeIcons[i].gameObject, false);
        }

        if (canResearch)
        {
            Utility.SetActive(_coachPanel.gameObject, true);
            Utility.SetActive(_summaryPanel.gameObject, true);
        }
        else
        {
            Utility.SetActive(_coachPanel.gameObject, false);
            Utility.SetActive(_summaryPanel.gameObject, false);
        }

        return canResearch;

    }

    void ShowCoach()
    {
        for (int i = 0; i < GameManager.Instance._game._staffManager.coaches.Count; i++)
        {
            if (i >= _coaches.Count)
            {
                UIStaffHead coach = Instantiate(_coaches[0]);
                RectTransform template = _coaches[0].GetComponent<RectTransform>();
                coach.transform.SetParent(template.parent);
                coach.transform.localPosition = Vector3.zero;
                coach.transform.localScale = Vector3.one;
                _coaches.Add(coach);
            }

            Utility.SetActive(_coaches[i].gameObject, true);
            _coaches[i].name = i.ToString();
            _coaches[i].Show(GameManager.Instance._game._staffManager.coaches[i]);
            _coaches[i].Selected(_selectCoachIndex == i);
            Utility.SetActive(_coaches[i].transform.Find("busy").gameObject, false); 
        }

        for (int i = GameManager.Instance._game._staffManager.coaches.Count; i < _coaches.Count; i++)
        {
            Utility.SetActive(_coaches[i].gameObject, false);
        }

        if (GameManager.Instance._game._staffManager.coaches.Count <= 0)
        {
            Utility.SetActive(_coachNo, true);
            Utility.SetActive(_summaryPanel.gameObject, false);
        }
        else
        {
            Utility.SetActive(_coachNo, false);
            Utility.SetActive(_summaryPanel.gameObject, true);
        }
    }

    void ShowSummary()
    {
        int time = GameManager.Instance._game._researchManager.GetResearchTime(_mapKnowledges[_selectMapIndex], GameManager.Instance._game._staffManager.coaches[_selectCoachIndex],
            GameManager.Instance._game.GetTeamMember(GameManager.Instance._game.GetPlayerTeam()._data.members[_selectMemberIndex]));

        _summary.ShowText(string.Format(Language.Instance.GetText("research.costtime{0:D}"), time));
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

        _selectMemberIndex = _selectMapIndex = _selectSkillIndex = _selectCoachIndex = - 1;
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

        _selectMapIndex = _selectSkillIndex = _selectCoachIndex = -1;

        _mapKnowledges = new List<EMTeamMember.FpsKnowlegde>();
        for (int i = 0; i < _teammember.fpsKnowlegdes.Count; i++)
        {
            if (_teammember.fpsKnowlegdes[i].IsMapKnowlegde())
                _mapKnowledges.Add(_teammember.fpsKnowlegdes[i]);
        }

        ShowMapKnowledge();

        if (_mapKnowledges.Count > 0)
        {
            OnClickMap(_mapKnowledgeIcons[0].gameObject);
        }

        CheckState();

    }

    public void OnClickMap(GameObject go)
    {
        int select = int.Parse(go.name);
        if (select == _selectMapIndex)
            return;

        _selectMapIndex = select;
        ShowMapKnowledge();

        EMTeamMember.FpsKnowlegde mapknowlegde =  _mapKnowledges[_selectMapIndex];

        _allFpsSkills = new List<LuaManager.CfgPlayerFpsSkill>();
        foreach (var item in LuaManager.Instance._allFPSSkills)
        {
            if(mapknowlegde.level == item.Value.level)
                _allFpsSkills.Add(item.Value);
        }

        ShowMapSkill();

        if (_allFpsSkills.Count > 0)
        {
            OnClickSkill(_mapSkillIcons[0].gameObject);
        }
    }

    public void OnClickSkill(GameObject go)
    {
        int select = int.Parse(go.name);
        _selectSkillIndex = select;
        ShowMapSkill();

        if (ShowNeedKnowledge(_allFpsSkills[_selectSkillIndex]))
        {
            ShowCoach();
            if (GameManager.Instance._game._staffManager.coaches.Count > 0)
            {
                OnClickCoach(_coaches[0].gameObject);
            }
        }

        CheckState();
    }

    public void OnClickCoach(GameObject go)
    {
        int select = int.Parse(go.name);
        _selectCoachIndex = select;

        ShowCoach();
        CheckState();
    }

    void CheckState()
    {
        bool bResearching = GameManager.Instance._game._researchManager.IsMemberResearching(_team._data.members[_selectMemberIndex]);

        if (_selectCoachIndex==-1 || bResearching)
        {
            _btnConfirm.interactable = false;
        }
        else
        {
            _btnConfirm.interactable = true;
            ShowSummary();
        }
    }
}
