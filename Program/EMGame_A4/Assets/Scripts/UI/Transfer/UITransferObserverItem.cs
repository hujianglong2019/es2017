using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class UITransferObserverItem : MonoBehaviour
{
    public int _index;
    public GameObject _locked, _empty;
    public UIStaffHead _staffInfo;
    public Text _claim, _unlocked;

    public void Show(bool unlock = false)
    {
        if (null != _unlocked)
            _unlocked.gameObject.SetActive(unlock);

        if(GameManager.Instance._game._staffManager.IsObserverPositionUnlocked(_index))
        {
            if (unlock)
            {
                LuaManager.CfgTeamMemberClaim claim = LuaManager.Instance.GetTeamMemberClaim(LuaManager.Instance.GetStaffPositionUnlockClaim(EMStaffType.Observer).claim[_index]);
                _unlocked.text = claim.GetDesc();
            }

            _locked.SetActive(false);
            int realIndex = GameManager.Instance._game._staffManager.GetRealObserverIndex(_index);
            if (realIndex >= GameManager.Instance._game._staffManager.observers.Count)
            {
                _staffInfo.gameObject.SetActive(false);
                _empty.SetActive(true);
            }
            else
            {
                _empty.SetActive(false);
                _staffInfo.Show(GameManager.Instance._game._staffManager.observers[realIndex]);
            }
        }
        else
        {
            LuaManager.CfgTeamMemberClaim claim = LuaManager.Instance.GetTeamMemberClaim(LuaManager.Instance.GetStaffPositionUnlockClaim(EMStaffType.Observer).claim[_index]);

            _claim.text = claim.GetDesc();
            _staffInfo.gameObject.SetActive(false);
            _empty.SetActive(false);
            _locked.SetActive(true);
        }
    }
}
