using System.Collections.Generic;
using UnityEngine;
using ParadoxNotion.Design;
using NodeCanvas.Framework;
using NodeCanvas.DialogueTrees;

namespace NodeCanvas.Tasks.Actions
{

    public enum ConditionType
    {
        Game,
        NPC,
        Creature,
    }

    [Category("Game")]
    [Name("Condition Check")]
    [Icon("Dialogue")]
    public class CustomCondition : ConditionTask
    {

        protected override string info
        {
            get
            {
                if(null != _gameRequirement)
                {
                    //return (_gameRequirementSatisfy ? "" : "<color=red>NOT</color> ") + GetRequirementDecs(_gameRequirement);
                    return GetRequirementDecs(_gameRequirement);
                }
                return "<color=red>NULL Check</color>";
            }
        }

        public CfgCareerCondition _gameRequirement;

        string GetRequirementDecs(CfgCareerCondition requirement)
        {
            string result = requirement._type.ToString();
#if UNITY_EDITOR
            switch(requirement._type)
            {
                case CareerConditionType.RelationLevel:
                    CfgCareerNPC cfgNpc = ModCfgManager.GetCfgNPC(requirement._relationNPC);
                    if(null != cfgNpc)
                        result = "与 " + cfgNpc._roleData._nickName + " 好感达到 " + requirement._quantity ;
                    else
                        result = "与 <color=red>Null</color> 好感达到 " + requirement._quantity;
                    break;
            }
#endif
            return result;
        }

        protected override bool OnCheck()
        {
            bool result = EMCareerUtility.CheckCondition(_gameRequirement);

            if(_gameRequirement._type == CareerConditionType.MoneyCheck && _gameRequirement._moenyShortageDialog && !result)
            {
                List<UICareerDialogueCustom.DialogData> dialogData = new List<UICareerDialogueCustom.DialogData>();
                dialogData.Add(new UICareerDialogueCustom.DialogData() { _type = UICareerDialogueCustom.DialogDataType.Subtitles, _content = XL.Game.Language.Language.Instance.GetText("STRINGS.UI.CAREERUI.NEWDIR.MONEYSHORTAGE") });
                UICareerDialogueCustom.Show(dialogData, null);
            }

            return result;
        }
    }
}
