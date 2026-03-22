using UnityEngine;
using UnityEngine.Events;
using System.Collections;

public class UICommunicationTrainHeroSelectItem : MonoBehaviour
{
    public UIHeroPoolItem _heroItem;
    public UICommunicationTrainHeroSelectCharacter _characterItem;
    public GameObject _notAvaliable, _select;

    private UnityAction<int> _callback;

    public void Show(EMTeamMember.MemberSkillData hero, EMTeamMember member, string character, bool notAvaliable, bool select)
    {
        _heroItem.Show(hero, false, member, character, true);

        if (string.IsNullOrEmpty(character))
        {
            Utility.SetActive(_characterItem.gameObject, false);
        }
        else
        {
            _characterItem.Show(character);
            Utility.SetActive(_characterItem.gameObject, true);
        }

        Utility.SetActive(_notAvaliable, notAvaliable);
        Utility.SetActive(_select, select);
    }

    public void RegisterClickCallback(UnityAction<int> callback)
    {
        _callback = callback;
    }

    public void OnClick(GameObject obj)
    {
        int index = int.Parse(obj.name);
        if(null != _callback)
        {
            _callback(index);
        }
    }
}
