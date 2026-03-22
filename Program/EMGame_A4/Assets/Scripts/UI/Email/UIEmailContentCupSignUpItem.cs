using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;

public class UIEmailContentCupSignUpItem : MonoBehaviour
{
    //public UIEmailContentCupSignUpDetail _detail;
    public UIEmailContentCupSignUpDetail _detailBtn;
    public UICupIcon _cupIcon;
    public Image _selectButton;
    public GameObject _no, _lock;
    public GameObject _selectBg;
    public GameObject _noQulifier;
    public Color _select, _normal;
    public Button _btnSelect;

    private EMCup _cup;
    public int cupID { get { return _cup.cupID; } }

    private EventTriggerListener _triggerListener;

    public void Register(EventTriggerListener.VoidDelegate select, Transform parent, UICupIcon cupDetail)
    {
        _triggerListener = EventTriggerListener.Get(_selectBg);
        _triggerListener.onClick = select;
        //_detail.Init(parent, cupDetail, this);
        _detailBtn.Init(parent, cupDetail, this);
    }

    public void Show(EMCup cup, bool selected, bool conflict)
    {
        _cup = cup;

        _cupIcon.Show(cup.cupID);
        _noQulifier.SetActive(false);
        if (cup.mustJoin)
        {
            _no.SetActive(false);
            _selectButton.gameObject.SetActive(true);
            _btnSelect.interactable = false;
            _triggerListener.enabled = false;
            _selectButton.color = _select;
            _lock.SetActive(true);
        }
        else
        {
            bool full = true;
            for (int i = 0; i < cup.Const.phase[0].Length; i++)
            {
                if(cup.phases[0]._group[i]._team.Count < cup.PhaseConst(cup.Const.phase[0][i]).teamCount)
                {
                    full = false;
                    break;
                }
            }

            if (full)
            {
                _no.SetActive(false);
                _selectButton.gameObject.SetActive(true);
                _btnSelect.interactable = false;
                _triggerListener.enabled = false;
                _selectButton.color = _normal;
                _lock.SetActive(true);
                _noQulifier.SetActive(true);
            }
            else
            { 
                if (!conflict)
                {
                    _no.SetActive(false);
                    _selectButton.gameObject.SetActive(true);
                    _btnSelect.interactable = true;
                    _triggerListener.enabled = true;
                    _selectButton.color = selected ? _select : _normal;
                    _lock.SetActive(false);
                }
                else
                {
                    _no.SetActive(true);
                    _selectButton.gameObject.SetActive(false);
                }
            }
        }
    }
}
