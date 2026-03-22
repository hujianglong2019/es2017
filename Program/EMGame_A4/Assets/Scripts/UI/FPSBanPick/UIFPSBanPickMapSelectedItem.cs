using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class UIFPSBanPickMapSelectedItem : MonoBehaviour
{
    public Image _map;
    public Text _mapName;
    public Image _randomSelect;
    public UIClubIcon _clubIcon;
    public GameObject _notSelect;

    public void Show(UIFPSBanPick.FPSMapBanPick banPickData)
    {
        Utility.SetActive(_map.gameObject, false);
        Utility.SetActive(_mapName.gameObject, false);
        Utility.SetActive(_clubIcon.gameObject, false);
        Utility.SetActive(_randomSelect.gameObject, false);
        Utility.SetActive(_notSelect.gameObject, false);

        if (banPickData._map != null)
        {
            Utility.SetActive(_map.gameObject, true);
            Utility.SetActive(_mapName.gameObject, true);
            if(banPickData._randomSelect)
            {
                Utility.SetActive(_randomSelect.gameObject, true);
            }
            else
            {
                Utility.SetActive(_clubIcon.gameObject, true);
                _clubIcon.ShowIcon(banPickData._team.GetClub());
            }
    
            _map.sprite = banPickData._map.mapSprite;
            _mapName.ShowText(banPickData._map.mapName);
        }
        else
        {
            Utility.SetActive(_notSelect.gameObject, true);
        }
    }
}
