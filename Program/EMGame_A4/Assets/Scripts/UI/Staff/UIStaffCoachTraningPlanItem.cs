using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class UIStaffCoachTraningPlanItem : MonoBehaviour
{
    public Image _icon;
    public Text _name;
    public UIMultilayerTag _position;

    private EMStaff _coach;

    private LuaManager.CfgTrainingData _data;

    public void Show(EMStaff coach, int id)
    {
        _coach = coach;
        _data = LuaManager.Instance.GetTrainingPlanData(id);

        _icon.sprite = ResourceManager.FindSprite("UI/UITrainingLogo/TrainingLogo", _data.icon);
        _name.ShowText(_data.GetName());

        string gameType = "STRINGS.CONFIG.POSITION_" + coach._data.game.ToString().ToUpper() + ".";
        string[] ps = new string[_data.position.Length];
        for (int i = 0; i < _data.position.Length; i++)
        {
            ps[i] = gameType + _data.position[i].ToUpper();
        }
        _position.text = ps;


        string[] hint = new string[_data.position.Length];
        for (int i = 0; i < _data.position.Length; i++)
        {
            hint[i] = gameType + _data.position[i].ToUpper() + "DES";
        }

        _position._bShowHint = true;
        _position.hint = hint;

        gameObject.SetActive(true);
    }

    public UIStaffCoachTraningPlanPanel _detailPanel;
    public RectTransform _infoRect;

    public void OnInfoEnter()
    {
        if (null != _detailPanel)
        {
            _detailPanel.Show(_coach, _infoRect, _data);
        }
    }

    public void OnInfoExit()
    {
        if (null != _detailPanel)
        {
            _detailPanel.Hide();
        }
    }
}
