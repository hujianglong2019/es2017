using UnityEngine;
using UnityEngine.UI;
using XL.Game.Language;

public class UIFacilityNavItem : MonoBehaviour {

    public TMPro.TextMeshProUGUI _namePro;
    public TextScript _name;
    public GameObject _level;
    public GameObject[] _levels;
    public MyTween[] _levelTweens;
    public Color _normal, _notAvailable;
    public GameObject _select;
    public Image _image;

    public GameObject _build;
    public UITipsElement _tips;

    public void Show(int id, int level)
    {
        _name.ShowText(LuaManager.Instance._cfgRoomData[id][1].name);
        //_namePro.ShowTextMesh(LuaManager.Instance._cfgRoomData[id][1].name);

        bool upgrading = GameManager.Instance._game._roomBuilding == id;

        if (upgrading || level > 0 || LuaManager.Instance.GetRoomIsAvailable(id))
        {
            _tips.gameObject.SetActive(false);
            _level.SetActive(true);
            _build.SetActive(upgrading);

            bool isHome = id == (int)EMRoomType.Home;
            int num = isHome ? UIFacility.MaxHomeLevel : UIFacility.MaxLevel;

            for (int i = 0; i < _levels.Length; i++)
            {
                bool matched = upgrading && level == i;
                _levelTweens[i].SetEnable(matched ? true : false);
                _levels[i].SetActive(matched || level > i);

                _levels[i].transform.parent.gameObject.SetActive(i < num);
            }
            
            _image.color = _normal;
        }
        else
        {
            _level.SetActive(false);
            _build.SetActive(false);

            //if (LuaManager.Instance.GetRoomIsAvailable(id))
            //{
            //    _tips.gameObject.SetActive(false);
            //    _image.color = _nobuild;
            //}
            //else
            {
                _tips.gameObject.SetActive(true);
                _tips._tip.title = "STRINGS.UI.FACILITY.LOCKED";
                _tips._tip.content = string.Format(Language.Instance.GetText("STRINGS.UI.FACILITY.BUILDERROR"), LuaManager.Instance.GetLevelWhereRoomAvailable(id).ToString());
                _image.color = _notAvailable;
            }
        }
    }

    public void SetSelect(bool selected)
    {
        _select.SetActive(selected);
    }
}
