using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using XL.Game.Language;
using TMPro;

public class UIStaffHead : MonoBehaviour
{
    public Image _icon;
    public Text _name;
    public TextMeshProUGUI _namePro;
    public UIOverallStar _overall;
    public UICustomProgressBarSplit _coachEffect;
    public Text _age, _birth;
    public Image _nationBg;
    public Text _nation, _region;
    public Image _gameType;
    public GameObject _itemBG;
    public GameObject _noCoach;

    public Image _selected;
    public Text _teachNum;

    private int _staffId;

    public void Selected(bool value)
    {
        if (_selected == null)
            return;

        if (value)
            _selected.gameObject.SetActive(true);
        else _selected.gameObject.SetActive(false);
    }

    public void ShowIcon(EMStaffType staff, string sprite)
    {
        if (null != _icon)
        {
            string file = "";
            switch (staff)
            {
                case EMStaffType.Secretary:
                    file = "SecretaryData";
                    break;
                case EMStaffType.Coach:
                    file = "CoachData";
                    break;
                case EMStaffType.Observer:
                    file = "ObserverData";
                    break;
            }

            Sprite sp = ResourceManager.GetPlayerLogo(file, sprite);

            if (null != sp)
            {
                ShowIcon(sp);
            }
        }
    }

    public void ShowIcon(Sprite sp)
    {
        if (null != _icon)
        {
            _icon.sprite = sp;
            _icon.preserveAspect = true;
        }
    }

    public void Show(int staffId)
    {
        EMStaff staff = GameManager.Instance._game.GetStaff(staffId);
        if (null == staff)
        {
            Utility.LogError("Cannot find staff " + staffId);
            return;
        }

        Show(staff);
    }

    public void Show(EMStaff staff)
    {
        _staffId = staff._data.id;

        if (null != _icon)
        {
            string file = "";
            if (staff._data.type == EMStaffType.Secretary)
                file = "SecretaryData";
            else if (staff._data.type == EMStaffType.Observer)
                file = "ObserverData";
            else
                file = "CoachData";

            Sprite sp = ResourceManager.GetPlayerLogo(file,staff._data.head); 


            if (sp != null)
            {
                _icon.sprite = sp;
            }
        }

        if(null != _name)
            _name.text = Language.Instance.GetText(staff._data.name);

        if(null != _namePro)
            _namePro.text = Language.Instance.GetText(staff._data.name);

        if (null != _overall)
            _overall.Show(staff._data.Overall / 100, staff._data.Overall / 100, 5);

        if (null != _age)
            _age.text = staff._data.Age.ToString();

        if (null != _birth)
            _birth.text = staff._data.birth;

        if(null != _nationBg)
        {
            _nationBg.sprite = ResourceManager.FindSprite("UI/nation", staff._data.nation.ToString().ToLower());
            if (_nationBg.sprite == null)
                Utility.SetActive(_nationBg.gameObject, false);
            else Utility.SetActive(_nationBg.gameObject, true);
        }
           

        if(null != _nation)
            _nation.text = LuaManager.Instance.GetNationData(staff._data.nation).name;

        if (null != _region)
            _region.text = staff._data.region;

        if(null != _gameType)
            _gameType.sprite = ResourceManager.FindSprite("UI/common", staff._data.game.ToString());

        if (null != _teachNum)
            _teachNum.text = ((EMStaffCoach)staff)._guideCount.ToString();

        gameObject.SetActive(true);
    }

    public void ShowCoachEffect(EMTeamMember member,int staffId)
    {
        if (null != _coachEffect)
        {
            EMStaff staff = GameManager.Instance._game.GetStaff(staffId);
            if (staff != null)
            {
                int guide = ((EMStaffCoach)staff)._guideCount;

                if (null != _teachNum)
                    _teachNum.text = guide.ToString();

                ShowCoachEffect(member, staff, guide);
            } 
        }
    }

    public void ShowCoachEffect(EMTeamMember member, EMStaff staff, int guideCount)
    {
        if (null != _coachEffect)
        {
            _name.gameObject.SetActive(true);
            _coachEffect.gameObject.SetActive(true);

            float coachEffect = 0;
            float ability = 0;
            if (staff != null)
            {
                if (member._data.game == EMGameType.MOBA)
                    ability = staff._data.ability[(int)member.MobaPosition];
                else
                    ability = staff._data.ability[(int)member.FpsPositon[0]];

                int guide = guideCount;

                if (null != _teachNum)
                    _teachNum.text = guide.ToString();

                coachEffect = ability * 0.003f - (guide > 1 ? 0.06f * (guide - 1) : 0);
                if (coachEffect < 0)
                    coachEffect = 0;
                if (coachEffect > 0.3f)
                    coachEffect = 0.3f;

                _coachEffect.Show(coachEffect / 0.3f);
            }
        }
    }
    
    public void ShowStaffDetail()
    {

        if (null != _itemBG)
        {
            for (int i = 2; i < transform.parent.childCount-2; i++)
            {
                if (transform.parent.GetChild(i).gameObject.activeSelf)
                    transform.parent.GetChild(i).GetComponent<UIStaffHead>()._itemBG.SetActive(false);
            }
            _itemBG.SetActive(true);
        }

        UIManager.Instance.Command(UIOperation.Show, UIModelName.TeamMember, UIManager.CanvasType.normal, _staffId, true);
    }        
}
