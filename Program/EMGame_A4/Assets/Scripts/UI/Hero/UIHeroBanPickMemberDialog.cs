using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using XL.Game.Language;

public class UIHeroBanPickMemberDialog : MonoBehaviour
{
    public Image _face;
    public Text _dialogText;

    public void Show(UIHeroBanPickMember self)
    {
        Utility.SetActive(gameObject, true);

        UIHeroBanPick.BPState state = UIHeroBanPick.BPManagerInstance.state;

        UIHeroBanPick.BPData selfData = self.bpData;
        UIHeroBanPick.BPData opData = UIHeroBanPick.BPManagerInstance.GetOpponentData(self._blueTeam, self._index);
        if (state == UIHeroBanPick.BPState.Ban && opData.hero <= 0) //敌方未选择
        {
            ShowDialogContent(0, "STRINGS.UI.MOBA_BP.BPDIALOG1");
        }
        else
        {
            if(state == UIHeroBanPick.BPState.Pick)// selfData.hero <= 0) //玩家未选择
            {
                ShowDialogContent(0, "STRINGS.UI.MOBA_BP.BPDIALOG2");
            }
            else
            {
                bool leveldown = selfData.member.moraleState == MoraleState.Poor;
                bool skilldown = selfData.member.moraleState == MoraleState.Bad;

                int opHeroSkillLevel = opData.member.GetHeroSkillLevel(opData.hero);
                int selfHeroSkillLevel = selfData.member.GetHeroSkillLevel(selfData.hero);

                if(leveldown)
                {
                    selfHeroSkillLevel--;
                    if (selfHeroSkillLevel < 0) selfHeroSkillLevel = 0;
                }

                if(opHeroSkillLevel < selfHeroSkillLevel) //玩家英雄技巧等级高于对手
                {
                    ShowDialogContent(1, "STRINGS.UI.MOBA_BP.BPDIALOG3");
                }
                else if(opHeroSkillLevel > selfHeroSkillLevel) //玩家英雄技巧等级低于对手
                {
                    ShowDialogContent(-1, "STRINGS.UI.MOBA_BP.BPDIALOG4");
                }
                else //双方英雄技巧等级相同
                {
                    if(selfData.skill <= 0) //未选择技巧
                    {
                        ShowDialogContent(0, "STRINGS.UI.MOBA_BP.BPDIALOG5");
                    }
                    else
                    {
                        EMMobaSkillType selfType = selfData.member.GetSkill(selfData.skill).type;
                        EMMobaSkillType opType = opData.member.GetSkill(opData.skill).type;

                        if (skilldown)
                            selfType = EMMobaSkillType.Common;

                        HeroSkillCounter counterState = EMDataFunctionTeamMember.GetHeroSkillCounter(selfType, opType);
                        
                        if(counterState == HeroSkillCounter.Win)//技巧克制对面
                        {
                            ShowDialogContent(1, "STRINGS.UI.MOBA_BP.BPDIALOG6");
                        }
                        else if(counterState == HeroSkillCounter.Lose)//技巧被对面克制
                        {
                            ShowDialogContent(-1, "STRINGS.UI.MOBA_BP.BPDIALOG7");
                        }
                        else//无克制关系
                        {
                            ShowDialogContent(0, "STRINGS.UI.MOBA_BP.BPDIALOG8");
                        }
                    }
                }

                if(skilldown)
                {
                    if (null != _dialogText)
                        _dialogText.text = Language.Instance.GetText("STRINGS.UI.MOBA_BP.MORALEEFFECT_BAD") + "\n" + _dialogText.text;
                }

                if(leveldown)
                {
                    if (null != _dialogText)
                        _dialogText.text = Language.Instance.GetText("STRINGS.UI.MOBA_BP.MORALEEFFECT_POOR") + "\n" + _dialogText.text;
                }
            }
        }
    }

    private void ShowDialogContent(int face, string content)
    {
        if (null != _face)
        {
            switch (face)
            {
                case -1:
                    _face.sprite = ResourceManager.FindSprite("UI/common", "face_3");
                    break;
                case 0:
                    _face.sprite = ResourceManager.FindSprite("UI/common", "face_2");
                    break;
                case 1:
                    _face.sprite = ResourceManager.FindSprite("UI/common", "face_1");
                    break;
            }
        }

        if(null != _dialogText)
            _dialogText.text = Language.Instance.GetText(content);
    }
}
