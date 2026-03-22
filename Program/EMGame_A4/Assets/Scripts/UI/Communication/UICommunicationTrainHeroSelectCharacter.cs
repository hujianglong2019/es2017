using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using System.Collections;

public class UICommunicationTrainHeroSelectCharacter : MonoBehaviour, IPointerClickHandler
{
    public Image _icon;
    public Text _name;

    private UnityAction<int> _clickCallback;

    public void Show(string character)
    {
        _icon.sprite = ResourceManager.FindSprite("skill", "icon_character_" + character);
        _name.ShowText("STRINGS.UI.MOBA_BP.MCM_" + character.ToUpper());
    }

    public void RegisterClickCallback(UnityAction<int> callback)
    {
        _clickCallback = callback;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        int index = 0;
        if (null != _clickCallback && int.TryParse(gameObject.name, out index))
        {
            _clickCallback(index);
        }
    }
}
