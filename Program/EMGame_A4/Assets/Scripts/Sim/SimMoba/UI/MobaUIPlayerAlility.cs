using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using LuaInterface;

 
public class MobaUIPlayerAlility : MonoBehaviour  {

    public Text[] _alility2;
    public Text[] _alility2Name;
    public Image[] _abilityReduceImage;
    public Text[] _abilityReduceText;
    public Image[] _slider;
    public Text _name;
    public Image _bg;
    public Color[] _color;

    public void Show(int teamSide, MobaCorePlayer member)
    {
        _name.text = "[" + member._teamMember._data.nickName + "]";
        _bg.color = _color[teamSide];

        ShowAbility2(member);
    }

    void ShowAbility2(MobaCorePlayer member)
    {
        for(int i = 1;i <(int) (EMGameAblilityMoba.other);i++)
        {
            int it = i - 1;

            EMGameAblilityMoba ablility = (EMGameAblilityMoba)i;
            _alility2Name[it].GetComponent<Text>().ShowText("STRINGS.CONFIG.MOBA_ABILITY." + ablility.ToString() + ":");
            _alility2Name[it].gameObject.SetActive(true);
            float normal = member._teamMember._data.abilityNew[(int)ablility - 1];
            int reduce = (int)(normal - member.GetPlayerAttribute(ablility));
            _alility2[it].text = ((int)normal).ToString();
            float length = member._teamMember._data.abilityNew[(int)ablility - 1] / 100;
            _slider[it].transform.localScale = new Vector3(length,1,1);
            if(reduce >= 1)
            {
                _abilityReduceImage[it].gameObject.SetActive(true);
                _abilityReduceText[it].gameObject.SetActive(true);
                _abilityReduceImage[it].transform.localScale = new Vector3(reduce / normal, 1, 1);
                _abilityReduceImage[it].color = Color.red;
                _abilityReduceText[it].text = "<color=#FF0000>↓" + reduce + "</color>";
            }
            else if(reduce <= -1)
            {
                _abilityReduceImage[it].gameObject.SetActive(true);
                _abilityReduceText[it].gameObject.SetActive(true);
                _abilityReduceImage[it].transform.localScale = new Vector3(reduce / normal, 1, 1);
                _abilityReduceImage[it].color = Color.green;
                _abilityReduceText[it].text = "<color=#00FF00>↑" + -reduce + "</color>";
            }
            else
            {
                _abilityReduceImage[it].gameObject.SetActive(false);
                _abilityReduceText[it].gameObject.SetActive(false);

            }
        }
    }
}
