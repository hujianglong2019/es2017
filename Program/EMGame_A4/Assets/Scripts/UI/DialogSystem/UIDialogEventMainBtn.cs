using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;


public class UIDialogEventMainBtn : MonoBehaviour,IPointerEnterHandler,IPointerExitHandler
{
    public UIDialogEvent _dialogEventUI;
    public GameObject _redPoint;
    public Text _redNumText;

    void Awake()
    {
        _dialogEventUI.gameObject.SetActive(false);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        _dialogEventUI.Open();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        _dialogEventUI.Close();
    }

    public void RefreshRedPoint()
    {
        for(int i = GameManager.Instance._game._dialogEventManager._dialogEvents.Count - 1; i >= 0; i --)
        {
            EMTeamMember member = GameManager.Instance._game.GetTeamMember(GameManager.Instance._game._dialogEventManager._dialogEvents[i].senderID);
            if (null == member || !member.IsPlayerMember())
            {
                GameManager.Instance._game._dialogEventManager._dialogEvents.RemoveAt(i);
            }
        }

        int count = GameManager.Instance._game._dialogEventManager._dialogEvents.Count;
        _redPoint.SetActive(count > 0);
        _redNumText.text = count.ToString();
    }
}
