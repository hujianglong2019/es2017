using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;
using XL.Game.Language;

public class UIEmailContentItemEvent : UIEmailContentItem
{
    public Text _content;

    public GameObject _cover;
    public List<Button> _selections;

    //protected List<Button> _btns;

    private LuaManager.CfgEvent _eventData;
    private System.Random _rand;
    private EMTeamMember _member;
    private int _seed;

    public override void ShowContent(UIEmailContent baseContent, EmailData data)
    {
        base.ShowContent(baseContent,data);

        object[] dataEvents = _data.data as object[];
        _eventData = dataEvents[0] as LuaManager.CfgEvent;
        _seed = (int)dataEvents[1];
        _rand = new System.Random(_seed);
        _member = dataEvents[2] == null ? null : dataEvents[2] as EMTeamMember;
 
        if (_eventData.option.Length == 0)
            _data.Responed = true;

        ShowEventDetail();

        Utility.SetActive(_baseContent.GetButton(0).gameObject, false);

        ShowSelections();

        //if (!_data.Responed)
        //{
        //    foreach (var btn in _btns)
        //    {
        //        btn.interactable = true;
        //    }
        //}
        //else
        //{
        //    foreach (var btn in _btns)
        //    {
        //        btn.interactable = false;
        //    }
        //}

    }

    void ShowEventDetail()
    { 
        switch(_eventData.id)
        {
            case EMEventID.TeamMemberBadRelation:
            case EMEventID.TeamMemberPoorRelation:
                _content.text = (string.Format(Language.Instance.GetText(_eventData.content), _member._data.nickName, GameManager.Instance._game.GetTeamMember(_member._badRelationTarget)._data.nickName));
                break;
            case EMEventID.MemberDiscontentMorale:
            case EMEventID.MemberAngryMorale:
            case EMEventID.MemberDiligentEvent:
            case EMEventID.MemberFashionInsiderEvent:
            case EMEventID.MemberNightClubGuestChooseEvent:
            case EMEventID.MemberNightClubGuestNoticeEvent:
            case EMEventID.MemberNoAmbitionChooseEvent:
            case EMEventID.MemberNoAmbitionNoticeEvent:
            case EMEventID.MemberTrainingMasterEvent:
            case EMEventID.MemberRomanticSexuallyHarass:
            case EMEventID.MemberRAPFanBattleEvent:
            case EMEventID.MemberRAPSongTooMuchEvent:
            case EMEventID.MemberSquraDancingLeaderRedLadyEvent:
            case EMEventID.MemberSquraDancingLeaderSNSVedioEvent:
            case EMEventID.MemberBaiScientistSadEvent:
            case EMEventID.MemberBaiScientistHappyEvent:
            case EMEventID.MemberSoulSingerKTVEvent:
            case EMEventID.MemberinstantNoodleFanEatVedioEvent:
            case EMEventID.MemberinstantNoodleFanHealthEvent:
                _content.text = (string.Format(Language.Instance.GetText(_eventData.content), _member._data.nickName));
                break;
            case EMEventID.TeamMemberCupBigTalkerBadEvent:
            case EMEventID.TeamMemberCupBigTalkerGoodEvent:
                string cupBigTalkerContent = "";
                foreach (var m in GameManager.Instance._game.GetPlayerTeam()._data.members)
                {
                    EMTeamMember member = GameManager.Instance._game.GetTeamMember(m);
                    if (member.IsHaveTargetCharacteristic(int.Parse(_eventData.conditions[0].para[0])))
                    {
                        cupBigTalkerContent += member._data.nickName + " , ";
                    }
                }
                if (!string.IsNullOrEmpty(cupBigTalkerContent))
                    cupBigTalkerContent = cupBigTalkerContent.Substring(0, cupBigTalkerContent.Length - 2);
                _content.text = (string.Format(Language.Instance.GetText(_eventData.content), cupBigTalkerContent));
                break;
            case EMEventID.Team_CharityInvinteESPlayerEvent:    //随机选手名字
            case EMEventID.Team_CommercialActivityInvitationEvent:
                string[] memberNames = GetRandomMemberTakeEffectName();
                string memberContent = String.Format(Language.Instance.GetText(_eventData.content), memberNames);
                _content.text = (memberContent);
                break;
            case EMEventID.Team_MediaShowAnESPlayerEvent:       //随机选手名字 + 随机媒体名字
            case EMEventID.Team_MediaAskAboutAnESPlayerWorkEvent:
                string[] mediaMembersName = GetRandomMemberTakeEffectName();
                string memberName = mediaMembersName.Length > 0 ? mediaMembersName[0] : "";
                string media = Language.Instance.GetText(LuaManager.Instance.GetMediaName(_seed));
                string mediaMembercontent = String.Format(Language.Instance.GetText(_eventData.content), memberName, media);
                _content.text = (mediaMembercontent);
                break;
            default:
                _content.ShowText(_eventData.content);
                break;
        }

        //TODO 显示事件对应的内容/图片/板式
    }

    string[] GetRandomMemberTakeEffectName()
    {
        foreach(var effects in _eventData.effects)
        {
            if(effects.Count > 0 && effects[0].effect == EMEventEffect.RandomMemberTakeEffect)
            {
                System.Random random = new System.Random(_seed); ;

                int randomCount = Utility.Random(random, int.Parse(effects[0].para[0]), int.Parse(effects[0].para[1]) + 1);
                List<int> randomMembers = new List<int>();

                EMTeam team = GameManager.Instance._game.GetPlayerTeam();

                randomMembers.AddRange(team._data.members);

                for (int i = randomCount; i < team._data.members.Count; i++)
                {
                    randomMembers.RemoveAt(Utility.Random(random, 0, randomMembers.Count));
                }

                string[] names = new string[randomMembers.Count];
                for (int i = 0; i < names.Length; i++)
                {
                    names[i] = GameManager.Instance._game.GetTeamMember(randomMembers[i])._data.nickName;
                }

                return names;
            }
        }

        return new string[0];
    }

    void ShowSelections()
    {
        Utility.SetActive(_cover, _data.Responed);

        int optionSize = _eventData.option.Length;

        object[] dataEvents = _data.data as object[];
        int selectIndex = (dataEvents.Length == 4 && null != dataEvents[3])? (int)dataEvents[3] : -1;

        System.Random random = new System.Random((int)dataEvents[1]);

        for (int i = 0; i < optionSize; i++)
        {
            _selections[i].transform.Find("Title").GetComponent<Text>().ShowText(_eventData.option[i]);
            Text selectionContentText = _selections[i].transform.Find("Content").GetComponent<Text>();
            string selectionContent = "";

            for (int j = 0; j < _eventData.effects[i].Count; j++)
            {
                if (_eventData.effects[i][j].effect == EMEventEffect.RandomMemberTakeEffect)
                    random = new System.Random(_seed);

                string content = EMEventManager.GetEffectDesc(_eventData, _eventData.effects[i][j], random, _member);
                if(!string.IsNullOrEmpty(content))
                {
                    if(null != _member)
                    {
                        selectionContent += string.Format(content, _member._data.nickName) + "\n";
                    }
                    else
                    {
                        selectionContent += content + "\n";
                    }
                }
            }

            if(optionSize == 1 && _eventData.effects[0].Count == 0)
            {
                for (int j = 0; j < _eventData.immediateEffects.Count; j++)
                {
                    string content = EMEventManager.GetEffectDesc(_eventData, _eventData.immediateEffects[j], random, _member);
                    if (!string.IsNullOrEmpty(content))
                    {
                        if (null != _member)
                        {
                            selectionContent += string.Format(content, _member._data.nickName) + "\n";
                        }
                        else
                        {
                            selectionContent += content + "\n";
                        }
                    }
                }
            }

            //selectionContent.Replace("\\n\\n", "\\n");

            if (string.IsNullOrEmpty(selectionContent))
                selectionContent = Language.Instance.GetText("STRINGS.UI.LEAGUE.NONE");

            selectionContentText.text = selectionContent;
            Utility.SetActive(_selections[i].gameObject, true);

            Utility.SetActive(_selections[i].transform.Find("Select").gameObject, i == selectIndex);
            _selections[i].interactable = !(i == selectIndex);
            _selections[i].transform.Find("ShineBG").gameObject.SetActive(!_data.Responed);
        }

        for (int i = optionSize; i < _selections.Count; i++)
        {
            Utility.SetActive(_selections[i].gameObject, false);
        }
    }

    public void OnClickBtn(GameObject obj)
    {

        int index = int.Parse(obj.name);

        if (_eventData.effects.Count <= index)
        {
            Utility.LogError("事件的效果数量与选项数量不一致!!!");
            return;
        }

        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);

        for (int i = 0; i < _eventData.effects[index].Count; i ++)
        {
            if (_eventData.effects[index][i].effect == EMEventEffect.RandomMemberTakeEffect)
                _rand = new System.Random(_seed);
            GameManager.Instance._game._worldEventManager.TakeEffect(_eventData, _eventData.effects[index][i], _rand, _member);
        }

        _data.Responed = true;

        if(((object[])_data.data).Length == 4)
        {
            ((object[])_data.data)[3] = index;
        }

        ShowSelections();
        UIManager.Instance.RefreshActiveUI();
    }
}
