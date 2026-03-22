using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using System.Collections;

public class UITeamTacticFPSDownItem : MonoBehaviour
{
    public Text _experience;
    public Text _name;
    public Image  _bg;

    protected FpsTacticData _tacticData;
    protected int _index;

    public class OnClickTacticItem : UnityEvent<int> { }
    public OnClickTacticItem onClickTacticItem = new OnClickTacticItem();


    void Awake()
    {
        EventTriggerListener.Get(this.gameObject).onClick = OnClick;
    }

    void OnClick(GameObject obj)
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);
        onClickTacticItem.Invoke(_index);
    }

    public void Show(int index,  FpsTacticData data)
    {
        _experience.text = ((int)(data._tacticExperience*100)).ToString() + "%";

        float h = _bg.GetComponent<RectTransform>().sizeDelta.y;
        float dx = this.GetComponent<RectTransform>().sizeDelta.x * data._tacticExperience;
        _bg.GetComponent<RectTransform>().sizeDelta = new Vector2(dx, h);
        _bg.color = new Color(1 - data._tacticExperience, 60f/255f, 0, 1);
        _index = index;
        _name.text = data._name;
        _tacticData = data;
    }


}
