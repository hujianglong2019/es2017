using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class UITeamEconomicPlayerItem : MonoBehaviour
{
    public HeroIcon _icon;
    public Text _position;
    public Transform _slider;
    public Text _goldNum;
    private Color Blue = new Color(41 / 255, 192 / 255f, 207 / 255f, 255 / 255f);
    private Color Red = new Color(203 / 255f, 48 / 255f, 79 / 255f, 255 / 255f);

    public void ShowPlayerItem(MobaCorePlayer player,float multiple)
    {
        if (MobaUIController.Instance._careerMode)
        {
            _icon.Show(player._mobaPlayerChampionNew._champion.ID);
            _slider.GetComponent<RectTransform>().sizeDelta = new Vector2(player._mobaPlayerChampionNew.GoldHave / 10000 * 295f / multiple, 30.6f);
        }
        else
        {
            _icon.Show(player._mobaPlayerChampion._champion.id);
            _slider.GetComponent<RectTransform>().sizeDelta = new Vector2(player._mobaPlayerChampion.GoldHave / 10000 * 295f / multiple, 30.6f);
        }
        _position.ShowText("STRINGS.CONFIG.POSITION_MOBA." + player._teamMember._data.position[0]);
        //_goldNum.transform.GetComponent<RectTransform>().localPosition = new Vector3(_slider.GetComponent<RectTransform>().sizeDelta.x,0,0);
        _goldNum.text = ((int)player.GoldHave).ToString();
        if (player.Team._team.IsPlayerTeam())
            _slider.GetComponent<Image>().color = Blue;
        else
            _slider.GetComponent<Image>().color = Red;

    }
}
