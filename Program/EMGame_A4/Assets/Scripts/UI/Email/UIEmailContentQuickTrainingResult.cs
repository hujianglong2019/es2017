using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using XL.Game.Language;

public class UIEmailContentQuickTrainingResult : UIEmailContentItem
{
    public UIClubIcon _clubIcon;
    public Text _quickTrainingTitle;

    public UIScalePanel _scalePanelExp, _scalePanelSkill;
    public UIContentResize _contentResizeExp, _contentResizeSkill;

    public UIClubGameEndExpItem _expTemplate;
    private List<UIClubGameEndExpItem> _expItems;
    public List<UIClubGameEndSkillItem> _skillItems;

    public override void ShowContent(UIEmailContent baseContent, EmailData data)
    {
        base.ShowContent(baseContent, data);

        List<QuickTrainingData> trainingData = data.data as List<QuickTrainingData>;

        //bool success = false;
        //foreach (var item in trainingData)
        //{
        //    if(item.expAdd > 0 || item.skillItems.Count > 0)
        //    {
        //        success = true;
        //        break;
        //    }
        //}

        //if (success)
        //    _quickTrainingTitle.text = string.Format(Language.Instance.GetText("email.quicktrainingenddesc{0:S}{1:S}"), GameManager.Instance._game.GetClub(trainingData[0].targetClub)._data.name, trainingData[0].totalTime.ToString());
        //else
        //    _quickTrainingTitle.text = Language.Instance.GetText("email.quicktrainingendfailed");

        if(trainingData.Count > 0)
        {
            EMClub club = GameManager.Instance._game.GetClub(trainingData[0].targetClub);
            if(null != club)
            {
                _clubIcon.ShowIcon(club);
                _quickTrainingTitle.text = string.Format(Language.Instance.GetText("STRINGS.UI.EMAIL.TRAIN.TITLE"), club._data.name);
            }
        }

        if (null == _expItems) _expItems = new List<UIClubGameEndExpItem>();

        for (int i = 0; i < trainingData.Count; i ++)
        {
            EMTeamMember member = GameManager.Instance._game.GetTeamMember(trainingData[i].member);

            if(i >= _expItems.Count)
            {
                UIClubGameEndExpItem item = Instantiate(_expTemplate);
                item.transform.SetParent(_expTemplate.transform.parent);
                item.transform.localScale = Vector3.one;
                item.transform.localPosition = Vector3.zero;
                _expItems.Add(item);
            }
            _expItems[i].Show(member, trainingData[i].expAdd, "STRINGS.WORD.EMPTY");

            if(i >= _skillItems.Count)
            {
                UIClubGameEndSkillItem item = Instantiate(_skillItems[0]);
                item.transform.SetParent(_skillItems[0].transform.parent);
                item.transform.localScale = Vector3.one;
                item.transform.localPosition = Vector3.zero;
                _skillItems.Add(item);
            }
            _skillItems[i].Show(member, trainingData[i].understands);

            for (int j = trainingData.Count; j < _expItems.Count; j++)
            {
                Utility.SetActive(_expItems[j].gameObject, false);
            }

            for (int j = trainingData.Count; j < _skillItems.Count; j++)
            {
                Utility.SetActive(_skillItems[j].gameObject, false);
            }

            _contentResizeExp.Init();
            _contentResizeSkill.Init();

            _scalePanelExp._heightShow = 36 + (int)_expItems[0].GetComponent<RectTransform>().sizeDelta.y * trainingData.Count;
            _scalePanelExp.ReSetPanel();

            _scalePanelSkill._heightShow = 36 + (int)_skillItems[0].GetComponent<RectTransform>().sizeDelta.y * trainingData.Count;
            _scalePanelSkill.ReSetPanel();
        }
    }
}
