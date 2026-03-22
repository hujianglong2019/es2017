using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class UIHeroBanPickSelectHero : MonoBehaviour
{
    public UIHeroPoolItem _hero;
    public Button _ban, _pick;
    public GameObject _versionStrong, _commonUse, _lastUse;

    public void Show(EMTeamMember.MemberSkillData data)
    {
        Utility.SetActive(gameObject, true);

        _hero.Show(data);

        UIHeroBanPick.BPState state = UIHeroBanPick.BPManagerInstance.state;

        if (state == UIHeroBanPick.BPState.Ban)
        {
            Utility.SetActive(_ban.gameObject, true);
            if (UIHeroBanPick.BPManagerInstance.isAutoBP || !UIHeroBanPick.BPManagerInstance.currentBanIsBlue || UIHeroBanPick.BPManagerInstance.isHeroPicked(data.id))
                _ban.interactable = false;
            else
                _ban.interactable = true;
        }
        else
        {
            Utility.SetActive(_ban.gameObject, false);
        }

        if (state == UIHeroBanPick.BPState.Pick)
        {
            Utility.SetActive(_pick.gameObject, true);
            if (UIHeroBanPick.BPManagerInstance.isAutoBP || !UIHeroBanPick.BPManagerInstance.currentMemberIsBlue || UIHeroBanPick.BPManagerInstance.isHeroPicked(data.id))
                _pick.interactable = false;
            else
                _pick.interactable = true;
        }
        else
        {
            Utility.SetActive(_pick.gameObject, false);
        }

        //TODO 显示版本强势 / 常用英雄 / 上次使用英雄
        Utility.SetActive(_versionStrong, false);
        Utility.SetActive(_commonUse, false);
        Utility.SetActive(_lastUse, false);
    }
    
    public void Hide()
    {
        Utility.SetActive(gameObject, false);
    }
}
