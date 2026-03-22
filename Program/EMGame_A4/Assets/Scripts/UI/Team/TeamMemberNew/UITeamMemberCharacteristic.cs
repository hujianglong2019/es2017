using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class UITeamMemberCharacteristic : MonoBehaviour
{
    public List<UIHintCustom> _items;
    public GameObject _characteristicUnknown;
    public UIScalePanel _scaleBtn;
    public RectTransform _content;

    public void Show(EMTeamMember member)
    {
        foreach (var item in _items)
        {
            item.gameObject.SetActive(false);
        }

        if(member.Knowledge == 1 || member.CharacteristicClear)
        {
            _characteristicUnknown.SetActive(false);
            for (int i = 0; i < member._data.characteristic.Length; i++)
            {
                LuaManager.CfgTeamMemberCharacteristic characteristic = LuaManager.Instance.GetTeamMemberCharacteristic(member._data.characteristic[i]);
                if (null == characteristic)
                    continue;
                UIHintCustom item = GetItem();
                item._content = characteristic.description;
                item.transform.GetComponentInChildren<Text>().ShowText(characteristic.name);
                item.gameObject.SetActive(true);
            }

            _items[0].transform.parent.GetComponent<UIContentResize>().Init();
        }
        else
        {
            _characteristicUnknown.SetActive(true);
        }
    }

    void Update()
    {
        if (_scaleBtn._heightShow != 37 + (int)_content.sizeDelta.y)
        {
            _scaleBtn._heightShow = 37 + (int)_content.sizeDelta.y;
            _scaleBtn.ReSetPanel();
        }
    }

    UIHintCustom GetItem()
    {
        for (int i = 0; i < _items.Count; i++)
        {
            if(!_items[i].gameObject.activeSelf)
            {
                return _items[i];
            }
        }

        UIHintCustom item = Instantiate(_items[0]);
        item.transform.SetParent(_items[0].transform.parent);
        item.transform.localPosition = Vector3.zero;
        item.transform.localScale = Vector3.one;
        _items.Add(item);
        return item;
    }
}
