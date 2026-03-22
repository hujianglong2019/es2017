using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class UITeamCoachItem : MonoBehaviour
{
    public int _index;
    public GameObject _lock, _empty, _detail;
    public UIStaffHead _head;
    public Text _claim, _unlocked;

    private EMStaffCoach _coach;

    public void Show(bool unlock = false)
    {
        if (null != _unlocked)
            _unlocked.gameObject.SetActive(unlock);

        if (!GameManager.Instance._game._staffManager.IsCoachPositionUnlocked(_index))
        {
            LuaManager.CfgTeamMemberClaim claim = LuaManager.Instance.GetTeamMemberClaim(LuaManager.Instance.GetStaffPositionUnlockClaim(EMStaffType.Coach).claim[_index]);

            _claim.text = claim.GetDesc();
            _lock.SetActive(true);
            _empty.SetActive(false);
            //_recruiting.SetActive(false);
            _detail.SetActive(false);
        }
        else
        {
            if (unlock)
            {
                LuaManager.CfgTeamMemberClaim claim = LuaManager.Instance.GetTeamMemberClaim(LuaManager.Instance.GetStaffPositionUnlockClaim(EMStaffType.Coach).claim[_index]);
                _unlocked.text = claim.GetDesc();
            }
            
            _lock.SetActive(false);
            if (_index >= GameManager.Instance._game._staffManager.coaches.Count)
            {
                _empty.SetActive(true);
                //_recruiting.SetActive(false);
                _detail.SetActive(false);
            }
            else
            {
                _lock.SetActive(false);
                _empty.SetActive(false);
                //_recruiting.SetActive(false);
                _detail.SetActive(true);

                _head.Show(GameManager.Instance._game._staffManager.coaches[_index]);
            }
        }
    }
}
