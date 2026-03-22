using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;
using DG.Tweening;

public class UICareerRelationLevelResult : UICareerBase
{
    public Image _npcHalf;
    public Text _titleLevelUp, _tagName, _level;
    public RectTransform _getTalent;
    public Text _titleGetTalent,_name,_desc;

    private uint _npcID;
    private CfgCareerNPC _cfgNpc;

    private Action _callback;

    protected override void Update()
    {
        base.Update();
    }

    public override void Close(params object[] argument)
    {
        base.Close(argument);

        if (_callback != null)
            _callback();
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        _callback = null;
        if (argument.Length > 1 && argument[1] != null && argument[1] is Action)
            _callback = argument[1] as Action;

        this.GetComponent<CanvasGroup>().alpha = 0F;
        this.GetComponent<CanvasGroup>().DOFade(1, 0.2F);

        _npcID = uint.Parse(argument[0].ToString());
        _cfgNpc = GameManager.Instance._careerGame._npcManager.GetNpc(_npcID);
        _npcHalf.sprite = _cfgNpc._roleData._imageHalf;

        int relationLevel = GameManager.Instance._careerGame._player.GetRelationLevel(_npcID)+1;

        if(relationLevel==1)
        {
            _titleLevelUp.ShowText("STRINGS.UI.CAREERUI.RELATION.LEVEL_NEW");
        }
        else
        {
            _titleLevelUp.ShowText("STRINGS.UI.CAREERUI.RELATION.LEVEL_UP");
        }

        _tagName.ShowText(_cfgNpc._relationTag);
        _level.ShowText("LV" + relationLevel.ToString());
        if(relationLevel >= EMCareerNPC.LEVELUP_RELATION_MAXVALUE)
        {
            _level.ShowText("STRINGS.UI.CAREERUI.RELATION.LEVEL_MAX");
        }

        Utility.SetActive(_getTalent.gameObject, false);
        CfgCareerTalent talent = null;
        CfgCareerAction action = null;
        for (int i=0;i < _cfgNpc._relationTalent.Count;i++)
        {
            if (_cfgNpc._relationTalent[i]._level != relationLevel)
            {
                continue;
            }

            if (_cfgNpc._relationTalent[i]._talent != null)
            {
                uint id = _cfgNpc._relationTalent[i]._talent.ID;
                talent = GameManager.Instance._careerGame._talentManager.GetTalent(id);
                if (talent != null)
                {
                    _titleGetTalent.ShowText("STRINGS.UI.CAREERUI.RELATION.GET_TALENT");
                    Utility.SetActive(_getTalent.gameObject, true);
                    GameManager.Instance._careerGame._player.AddTalent(id);
                    break;
                }
                else
                {
                    CfgCareerTalentSkillEffect effect = GameManager.Instance._careerGame._talentSkillEffectManager.GetSkillEffect(id);
                    if (effect != null)
                    {
                        talent = effect;
                        _titleGetTalent.ShowText("STRINGS.UI.CAREERUI.RELATION.GET_SKILLEFFECT");
                        Utility.SetActive(_getTalent.gameObject, true);
                        GameManager.Instance._careerGame._player.AddSkillEffect(id);
                        break;
                    }
                }
            }
            else if (_cfgNpc._relationTalent[i]._item != null && _cfgNpc._relationTalent[i]._item._type == CareerActionType.GetItem)
            {
                action = _cfgNpc._relationTalent[i]._item;
                EMCareerActionManager.TakeAction(action);
                break;
            }
        }

        if (talent != null)
        {
            Utility.SetActive(_name.gameObject, true);
            Utility.SetActive(_desc.gameObject, true);
            _name.ShowText(talent._name);
            _desc.text = EMCareerUtility.GetTalentDescription(talent);
        }
        else if(action!=null)
        {
            Utility.SetActive(_name.gameObject, false);
            Utility.SetActive(_desc.gameObject, false);
            Utility.SetActive(_getTalent.gameObject, true);
            _titleGetTalent.ShowText(EMCareerActionManager.GetItemActionDesc(action._item, true));
        }

        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.Career_UI_Show, false, 0);
    }
}
