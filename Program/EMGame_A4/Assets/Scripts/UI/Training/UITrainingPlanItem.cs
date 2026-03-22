using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using XL.Game.Language;

public class UITrainingPlanItem : UIScrollView2Item
{
    public Text _name;
    public Image _lock;
    public Image _selectedImg;
    public UIOverallStar _star;
 

    public void Show(EMTeamMember member, LuaManager.CfgTrainingData trainingData,bool selected)
    {
        _name.ShowText(trainingData.GetName());
        _lock.gameObject.SetActive(false);

        if (selected)
        {
            _selectedImg.gameObject.SetActive(true);
        }
        else
        {
            _selectedImg.gameObject.SetActive(false);
        }

        if (_star != null)
        {
            //_star.Show(trainingData.level, (float) trainingData.level/ trainingData.level, trainingData.level);
        }
    }
}
