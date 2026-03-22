using UnityEngine;
using System.Collections;

public class UITeamBPSettingMobaHeroItem : MonoBehaviour
{
    public GameObject _empty;
    public HeroIcon _hero;

    public int _currentPlayerIndex;

    public void Show(int heroID)
    {
        if(heroID == 0 || !LuaManager.Instance._champions.ContainsKey(heroID))
        {
            Utility.SetActive(_empty, true);
            Utility.SetActive(_hero.gameObject, false);
        }
        else
        {
            Utility.SetActive(_empty, false);
            Utility.SetActive(_hero.gameObject, true);

            _hero.Show(heroID);
        }
    }

    public void Pickorder()
    {
        if(_currentPlayerIndex >= 0)
            UIManager.Instance.Command(UIOperation.Show, UIModelName.HeroSelectPick, UIManager.CanvasType.top, false, _currentPlayerIndex);
        else
            UIManager.Instance.Command(UIOperation.Show, UIModelName.HeroSelect, UIManager.CanvasType.top, true, 0);
    }
}
