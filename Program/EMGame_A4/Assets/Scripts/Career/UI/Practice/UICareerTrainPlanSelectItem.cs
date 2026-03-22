using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UICareerTrainPlanSelectItem : MonoBehaviour
{
    public Image _icon;
    public Text _level;
    public Text _name;

    public void Show(uint trainPlan)
    {
        CfgCareerTrainPlan cfg = GameManager.Instance._careerGame._trainPlanManager.GetTrainPlan(trainPlan);
        _icon.sprite = cfg._icon;
        _level.text = "Lv " + cfg._level;
        _name.text = XL.Game.Language.Language.Instance.GetText(cfg._name);
    }
}
