using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class UITeamTacticSlider : MonoBehaviour
{
    public Text[] _names;

    protected Slider _slider;
 
    void Awake()
    {
        _slider = this.GetComponent<Slider>();
        _slider.onValueChanged.AddListener(OnValueChanged);

        foreach (var t in _names)
        {
            t.gameObject.SetActive(false);
        }

        _slider.value = 0f;
        _names[0].gameObject.SetActive(true);
    }

    void OnValueChanged(float value)
    {
        float d = 1f / _names.Length;

        int index = (int)((value) / d);

        foreach(var t in _names)
        {
            t.gameObject.SetActive(false);
        }

        if (index >= _names.Length)
            index = _names.Length-1;

        _names[index].gameObject.SetActive(true);
    }

}
