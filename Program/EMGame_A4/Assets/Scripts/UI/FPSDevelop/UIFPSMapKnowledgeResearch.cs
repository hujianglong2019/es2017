using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using XL.Game.Language;

public class UIFPSMapKnowledgeResearch : UIBase
{
    public RectTransform _scrollContent;

    public List<UITeamMemberHead> _members;
    public List<UITeamTacticsDevelopKnowlegdeIcon> _maps;
    public List<UITeamTacticsDevelopKnowlegdeIcon> _mapKnowledgeIcons;
    public List<UITeamTacticsDevelopKnowlegdeIcon> _needMapKnowledgeIcons;

    public GameObject _summaryPanel;
    public Text _summary;

    public Button _btnCancel;
    public Button _btnConfirm;

    private int _selectMemberIndex, _selectMapIndex, _selectMapKnowledgeIndex;


    private List<EMTeamMember.FpsKnowlegde> _mapKnowledgeDatas;
    private List<EMTeamMember.FpsKnowlegde> _needMapKnowledgeDatas;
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

        if (_selectMapKnowledgeIndex < 0)
        {
            Close();
            return;
        }

        //Map Knowledge
        EMResearchManager.ResearchMaterial mapKnowledge = new EMResearchManager.ResearchMaterial(_mapKnowledgeDatas[_selectMapKnowledgeIndex].id, _mapKnowledgeDatas[_selectMapKnowledgeIndex].level, _mapKnowledgeDatas[_selectMapKnowledgeIndex].param);

        //remove cosume
        for (int i = 0; i < _needMapKnowledgeDatas.Count; i++)
        {
            for (int j = 0; j < _needMapKnowledgeDatas[i].count; j++)
                _teammember.RemoveMapKnowledge(_needMapKnowledgeDatas[i].param, _needMapKnowledgeDatas[i].level);
        }

        int days =   LuaManager.Instance._mapKnowledgeLevelUp[_mapKnowledgeDatas[_selectMapKnowledgeIndex].level].costDays;
        GameManager.Instance._game._researchManager.StartFpsKnowledgeResearch(_teammember._data.id, mapKnowledge, days);

        Close();
    }

    void Close()
    {
        UIManager.Instance.Command(UIOperation.HideStack, UIModelName.FPSMapKnowledgeResearch, UIManager.CanvasType.normal);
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

    void ShowMap()
    {
        for (int i = 0; i < GameManager.Instance._game.FpsMapDatasList.Count; i++)
        {
            if (i >= _maps.Count)
            {
                UITeamTacticsDevelopKnowlegdeIcon mapIcon = Instantiate(_maps[0]);
                RectTransform template = _maps[0].GetComponent<RectTransform>();
                mapIcon.transform.SetParent(template.parent);
                mapIcon.transform.localPosition = Vector3.zero;
                mapIcon.transform.localScale = Vector3.one;
                _maps.Add(mapIcon);
            }

            Utility.SetActive(_maps[i].gameObject, true);
            _maps[i].name = i.ToString();
            _maps[i].Show(new EMTeamMember.FpsKnowlegde(LuaManager.Instance.GetFPSMapKnowlegde().id,0,GameManager.Instance._game.FpsMapDatasList[i].mapID.ToString()));
            _maps[i].Select(i == _selectMapIndex);
        }

        for (int i = GameManager.Instance._game.FpsMapDatasList.Count; i < _maps.Count; i++)
        {
            Utility.SetActive(_maps[i].gameObject, false);
        }
    }

    void ShowMapKnowledge()
    {
        for (int i = 0; i < _mapKnowledgeDatas.Count; i++)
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
            _mapKnowledgeIcons[i].Show(_mapKnowledgeDatas[i]);
            _mapKnowledgeIcons[i].Select(i == _selectMapKnowledgeIndex);

        }

        for (int i = _mapKnowledgeDatas.Count; i < _mapKnowledgeIcons.Count; i++)
        {
            Utility.SetActive(_mapKnowledgeIcons[i].gameObject, false);
        }
    }

    bool ShowNeedMapKnowledge()
    {
        bool canResearch = true;
        for (int i = 0; i < _needMapKnowledgeDatas.Count; i++)
        {
            if (i >= _needMapKnowledgeIcons.Count)
            {
                UITeamTacticsDevelopKnowlegdeIcon mapIcon = Instantiate(_needMapKnowledgeIcons[0]);
                RectTransform template = _needMapKnowledgeIcons[0].GetComponent<RectTransform>();
                mapIcon.transform.SetParent(template.parent);
                mapIcon.transform.localPosition = Vector3.zero;
                mapIcon.transform.localScale = Vector3.one;
                _needMapKnowledgeIcons.Add(mapIcon);
            }

            Utility.SetActive(_needMapKnowledgeIcons[i].gameObject, true);
            _needMapKnowledgeIcons[i].name = i.ToString();
            _needMapKnowledgeIcons[i].Show(_needMapKnowledgeDatas[i]);
            _needMapKnowledgeIcons[i].Select(false);

            if (_teammember != null)
            {
                int haveCount = _teammember.GetMapKnowledgeCount(_needMapKnowledgeDatas[i].param, _needMapKnowledgeDatas[i].level);
                if (haveCount < _needMapKnowledgeDatas[i].count)
                {
                    _needMapKnowledgeIcons[i].Confict(true);
                    canResearch = false;
                }
                else
                {
                    _needMapKnowledgeIcons[i].Confict(false);
                }

                _needMapKnowledgeIcons[i].ShowNeedCount(haveCount, _needMapKnowledgeDatas[i].count);
            }
        }

        for (int i = _needMapKnowledgeDatas.Count; i < _needMapKnowledgeIcons.Count; i++)
        {
            Utility.SetActive(_needMapKnowledgeIcons[i].gameObject, false);
        }

        if (canResearch)
        {
            Utility.SetActive(_summaryPanel.gameObject, true);
        }
        else
        {
            Utility.SetActive(_summaryPanel.gameObject, false);
        }

        return canResearch;
    }

    void ShowSummary()
    {
        if (LuaManager.Instance._mapKnowledgeLevelUp.ContainsKey(_mapKnowledgeDatas[_selectMapKnowledgeIndex].level))
        {
            int time  = LuaManager.Instance._mapKnowledgeLevelUp[_mapKnowledgeDatas[_selectMapKnowledgeIndex].level].costDays;
            _summary.ShowText(string.Format(Language.Instance.GetText("research.costtime{0:D}"), time));
        }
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
        
        _selectMemberIndex = _selectMapIndex = _selectMapKnowledgeIndex = - 1;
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

        _selectMapIndex = _selectMapKnowledgeIndex = -1;
        ShowMap();
        OnClickMap(_maps[0].gameObject);

    }

    public void OnClickMap(GameObject go)
    {
        int select = int.Parse(go.name);
        _selectMapIndex = select;
        ShowMap();

        _selectMapKnowledgeIndex = -1;

        int mapId = GameManager.Instance._game.FpsMapDatasList[_selectMapIndex].mapID;
        int mapknowledgeId = LuaManager.Instance.GetFPSMapKnowlegde().id;
        _mapKnowledgeDatas = new List<EMTeamMember.FpsKnowlegde>();
        for(int levelIndex = 2; levelIndex <=5; levelIndex++)
        {
            _mapKnowledgeDatas.Add(new EMTeamMember.FpsKnowlegde(mapknowledgeId, levelIndex, mapId.ToString()));
        }

        ShowMapKnowledge();
        OnClickMapKnowledge(_mapKnowledgeIcons[0].gameObject);
    }

    public void OnClickMapKnowledge(GameObject go)
    {
        int select = int.Parse(go.name);
        _selectMapKnowledgeIndex = select;
        ShowMapKnowledge();

        _needMapKnowledgeDatas = new List<EMTeamMember.FpsKnowlegde>();
        if (LuaManager.Instance._mapKnowledgeLevelUp.ContainsKey(_mapKnowledgeDatas[_selectMapKnowledgeIndex].level))
        {
            EMTeamMember.FpsKnowlegde item = new EMTeamMember.FpsKnowlegde(_mapKnowledgeDatas[_selectMapKnowledgeIndex].id, _mapKnowledgeDatas[_selectMapKnowledgeIndex].level-1,_mapKnowledgeDatas[_selectMapKnowledgeIndex].param);

            item.count = LuaManager.Instance._mapKnowledgeLevelUp[_mapKnowledgeDatas[_selectMapKnowledgeIndex].level].costCount;

            _needMapKnowledgeDatas.Add(item);
        }

        bool canResearch = ShowNeedMapKnowledge();

        CheckState(canResearch);
    }
 
    void CheckState(bool canresearch)
    {
        bool bResearching = GameManager.Instance._game._researchManager.IsMemberResearching(_team._data.members[_selectMemberIndex]);

        if (!canresearch || bResearching)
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
