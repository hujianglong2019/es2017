using UnityEngine;
using UnityEngine.UI;

public class UITeamKillEventDetails : MonoBehaviour
{
    public UITeamEconomicDynamic _economicManager;
    public UITeamEventsDetailsItem _eventItem;
    public Transform _parent;
    private Color Blue = new Color(0, 49 / 255f, 65 / 255f, 204 / 255f);
    private Color Red = new Color(178 / 255f, 41 / 255f, 60 / 255f, 204 / 255f);
    // Use this for initialization
    public void Show(int key)
    {
        if (MobaGame.Instance.AllTowers.ContainsKey(key))
        {
            for (int i = 0; i < MobaGame.Instance.AllTowers[key].Count; i++)
            {
                GameObject temp = null;
                temp = Instantiate(_eventItem.gameObject, Vector3.zero, Quaternion.identity) as GameObject;
                temp.transform.SetParent(_parent);
                if (MobaGame.Instance.AllTowers[key][i].IsBlueTeam)
                {
                    temp.GetComponent<Image>().color = Blue;
                }
                else
                {
                    temp.GetComponent<Image>().color = Red;
                }
                temp.transform.localScale = new Vector3(1f, 1f, 1f);
                temp.transform.SetAsLastSibling();
                temp.SetActive(true);
                temp.GetComponent<UITeamEventsDetailsItem>().ShowItemTower(MobaGame.Instance.AllTowers[key][i]);
            }
        }

        if (MobaGame.Instance.AllKills.ContainsKey(key))
        {
            for (int i = 0; i < MobaGame.Instance.AllKills[key].Count; i++)
            {
                GameObject temp = null;
                temp = Instantiate(_eventItem.gameObject, Vector3.zero, Quaternion.identity) as GameObject;
                temp.transform.SetParent(_parent);
                if (MobaGame.Instance.AllKills[key][i].IsBlueTeam)
                {
                    temp.GetComponent<Image>().color = Blue;
                }
                else
                {
                    temp.GetComponent<Image>().color = Red;
                }
                temp.transform.localScale = new Vector3(1f, 1f, 1f);
                temp.transform.SetAsLastSibling();
                temp.SetActive(true);
                temp.GetComponent<UITeamEventsDetailsItem>().ShowItemKill(MobaGame.Instance.AllKills[key][i]);
            }
        }
    }
}
