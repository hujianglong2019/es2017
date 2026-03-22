using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using XL.Game.Language;

public class UIEmailContentPlayerResearchFinishedFPS : UIEmailContentItem
{
    public Text _text;
    public UITeamMemberHead _head;
    public GameObject _getSkill, _getFpsMapProficiency, _skillCost, _getFpsMapKnowledge, _fpsMapKnowledgeCost;
    public UIMapSkillFpsItem _fpsSkillItem;
    public UIFPSMapPoolItem _fromMapPoolItem, _toMapPoolItem;
    public List<UITeamTacticsDevelopKnowlegdeIcon> _costKnowledgeItems;
    public UITeamTacticsDevelopKnowlegdeIcon _getFpsMapKnowledgeItem;
    public List<UITeamTacticsDevelopKnowlegdeIcon> _getFpsMapKnowledgeCostItem;

    private EMTeamMember _member;
    private EMResearchManager.Research _research;

    public override void ShowContent(UIEmailContent baseContent, EmailData data)
    {
        base.ShowContent(baseContent, data);

        List<object> edatas = data.data as List<object>;

        _research = edatas[0] as EMResearchManager.Research;
        _member = GameManager.Instance._game.GetTeamMember(_research.member);
        _head.Show(_member);

        Utility.SetActive(_getSkill, false);
        Utility.SetActive(_getFpsMapProficiency, false);
        Utility.SetActive(_skillCost, false);
        Utility.SetActive(_getFpsMapKnowledge, false);
        Utility.SetActive(_fpsMapKnowledgeCost, false);

        if (_research.IsSkillResearch)
        {
            string text = Language.Instance.GetText("STRINGS.UI.EMAIL.PLAYER.PLAYERMAPSKILLRESEARCHFINISHED");
            text = string.Format(text, _research.timeTotal.ToString());
            _text.text = text;

            Utility.SetActive(_getSkill, true);
            Utility.SetActive(_skillCost, true);

            _fpsSkillItem.Show(_research.resultFps);

            int oldLevel = int.Parse(edatas[1].ToString());
            int newLevel = int.Parse(edatas[2].ToString());

            EMTeamMember.FpsKnowlegde mapKnowledge = _research.material[0].ChangeToFpsKnowlegde();
            if (mapKnowledge.IsMapKnowlegde())
            {
                int mapID = 0;
                if (int.TryParse(mapKnowledge.param, out mapID))
                {
                    _fromMapPoolItem.Show(new EMTeamMember.FpsMapProficiency(mapID, oldLevel));
                    _toMapPoolItem.Show(new EMTeamMember.FpsMapProficiency(mapID, newLevel));

                    if(oldLevel< newLevel)
                        Utility.SetActive(_getFpsMapProficiency, true);
                }
            }

            List<EMTeamMember.FpsKnowlegde> costKnowledges = new List<EMTeamMember.FpsKnowlegde>();
            //costKnowledges.Add(_research.material[0].ChangeToFpsKnowlegde());

            LuaManager.CfgPlayerFpsSkill skillcfg = LuaManager.Instance.GetFPSSkill(_research.resultFps.skillID);

            List<string>  skillKnowledges = new List<string>();
            List<int> skillKnowledgeCounts = new List<int>();
            skillcfg.GetNeedKnowlegdes(out skillKnowledges,out skillKnowledgeCounts);
            
            for(int i=0;i< skillKnowledges.Count;i++)
            {
                LuaManager.CfgPlayerFpsKnowledge know = LuaManager.Instance.GetFPSKnowlegde(skillKnowledges[i]);
                EMTeamMember.FpsKnowlegde item = new EMTeamMember.FpsKnowlegde(know.id, 0, "");
                if(!item.IsMapKnowlegde())
                {
                    item.count = skillKnowledgeCounts[i];
                    costKnowledges.Add(item);
                }
            }

            int count = costKnowledges.Count;
            for (int i = 0; i < count; i++)
            {
                if (i >= _costKnowledgeItems.Count)
                {
                    UITeamTacticsDevelopKnowlegdeIcon mapIcon = Instantiate(_costKnowledgeItems[0]);
                    RectTransform template = _costKnowledgeItems[0].GetComponent<RectTransform>();
                    mapIcon.transform.SetParent(template.parent);
                    mapIcon.transform.localPosition = Vector3.zero;
                    mapIcon.transform.localScale = Vector3.one;
                    _costKnowledgeItems.Add(mapIcon);
                }

                Utility.SetActive(_costKnowledgeItems[i].gameObject, true);
                _costKnowledgeItems[i].Show(costKnowledges[i]);
            }

            for (int i = count; i < _costKnowledgeItems.Count; i++)
            {
                Utility.SetActive(_costKnowledgeItems[i].gameObject, false);
            }
        }
        else
        {
            Utility.SetActive(_getFpsMapKnowledge, true);
            Utility.SetActive(_fpsMapKnowledgeCost, true);

            string text = Language.Instance.GetText("STRINGS.UI.EMAIL.PLAYER.PLAYEMAPKNOWLEDGERESEARCHFINISHED");
            text = string.Format(text, _research.timeTotal.ToString());
            _text.text = text;

            EMTeamMember.FpsKnowlegde getKnowledge = _research.material[0].ChangeToFpsKnowlegde();
            _getFpsMapKnowledgeItem.Show(getKnowledge);

            EMTeamMember.FpsKnowlegde knowledge = new EMTeamMember.FpsKnowlegde(getKnowledge.id, getKnowledge.level - 1, getKnowledge.param);
            knowledge.count = LuaManager.Instance._mapKnowledgeLevelUp[getKnowledge.level].costCount;
            _getFpsMapKnowledgeCostItem[0].Show(knowledge);
        }
     
    }

    public override void OnClickConfirm()
    {
        if (_research.IsSkillResearch)
        {
            //判断是否超出技巧潜力上限
            bool _overFlow = _member._data.skillLimit < _member.FpsSkillCost + LuaManager.Instance.GetFpsSkillCost(_research.resultFps.skillLevel);

            if (!_overFlow)
            {
                base.OnClickConfirm();
                _member.AddFpsSkill(_research.resultFps);
                UIManager.Instance.RefreshActiveUI();
            }
            else
            {
                UIManager.Instance.Command(UIOperation.Show, UIModelName.Dialog, UIManager.CanvasType.top, "", "STRINGS.UI.EMAIL.PLAYER.FPSSKILLLIMITANDFORGET", UIDialogBtnStat.ok_cancel, new UIDialog.UIDialogCallBack(OnDialogButton), new UIDialog.UIDialogCallBack(OnDialogButton));
            }
        }
        else
        {
            if (!_member.MapKnowledgeIsFull())
            {
                base.OnClickConfirm();
                _member.AddFpsMapKnowlegde(int.Parse(_research.material[0].ChangeToFpsKnowlegde().param), _research.material[0].ChangeToFpsKnowlegde().level);
                UIManager.Instance.RefreshActiveUI();
            }
            else
            {
                UIManager.Instance.Command(UIOperation.Show, UIModelName.Dialog, UIManager.CanvasType.top, "", " STRINGS.UI.EMAIL.PLAYER.MAPKNOWLEDGEFPSISFULL", UIDialogBtnStat.ok_cancel, new UIDialog.UIDialogCallBack(OnDialogButton), new UIDialog.UIDialogCallBack(OnDialogButton));
            }
        }
            
    }

    void OnDialogButton(UIDialogBtnStat stat)
    {
        if(stat == UIDialogBtnStat.ok)
        {
            UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.FPSMapSkillForget, UIManager.CanvasType.normal, _research.member);
        }
        else
        {
            base.OnClickConfirm();
        }
    }
}
