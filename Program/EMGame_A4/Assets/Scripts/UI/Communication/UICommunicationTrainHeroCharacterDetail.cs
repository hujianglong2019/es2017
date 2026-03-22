using UnityEngine;
using System.Collections;

public class UICommunicationTrainHeroCharacterDetail : MonoBehaviour
{
    public UICommunicationTrainHeroSelectCharacter _icon;

    public void Show(string character)
    {
        Utility.SetActive(gameObject, true);

        _icon.Show(character);
    }

    public void Hide()
    {
        Utility.SetActive(gameObject, false);
    }
}
