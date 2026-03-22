using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using XL.Game.Language;

public class UITeamMemberStatus : MonoBehaviour
{
    public GameObject _endurance, _enduranceUnknown;
    public List<RectTransform> _enduranceItems;
    public float _enduranceItemDeltaX= 15;

    public UIHintCustom _hint;

    public void Show(EMTeamMember member)
    {
        if(member.Knowledge == 1 || member.EnduranceClear)
        {
            _endurance.SetActive(true);
            _enduranceUnknown.SetActive(false);

            if(_hint!=null)
            {
                _hint._content = Language.Instance.GetText("STRINGS.WORD.ENDURANCE") + "(" + member.enduranceCurrent.ToString() + "/" + member._data.endurance.ToString() + ")"; 
            }

            foreach (var item in _enduranceItems)
            {
                item.gameObject.SetActive(false);
            }

            Color enduranceColor = LuaManager.Instance.GetEnduranceCfg(member.enduranceCurrent).GetColor();
            for (int i = 0; i < member._data.endurance; i++)
            {
                if(i < _enduranceItems.Count)
                {
                    _enduranceItems[i].gameObject.SetActive(true);
                    _enduranceItems[i].GetChild(0).gameObject.SetActive(i < member.enduranceCurrent);
                    _enduranceItems[i].GetChild(0).GetComponent<Image>().color = enduranceColor;
                }
                else
                {
                    RectTransform item = Instantiate(_enduranceItems[0]);
                    item.SetParent(_enduranceItems[0].parent);
                    item.localScale = Vector3.one;
                    item.localPosition = Vector3.zero;
                    item.anchoredPosition = _enduranceItems[_enduranceItems.Count - 1].anchoredPosition + new Vector2(_enduranceItemDeltaX, 0);
                    _enduranceItems.Add(item);
                    item.gameObject.SetActive(true);
                    item.GetChild(0).gameObject.SetActive(i < member.enduranceCurrent);
                }
            }
        }
        else
        {
            _endurance.SetActive(false);
            _enduranceUnknown.SetActive(true);
        }

        //TODO Show Emotion
        //TODO Show Status
    }
}
