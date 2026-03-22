using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

public class UITeamTacticFPSManagerItem : MonoBehaviour
{
    public static string[] tempoText = new string[] { "word.veryfast", "word.fast", "word.normal", "word.slow", "word.veryslow" };

    public Text _tacticFamiliarity;
    public Text _tacticName;
    public Text _actived;
    public GameObject _activeMark;
    public Color _normalColor;
    public Color _selectColor;

    public Text _tempo;

    public Button _editTacitc;

    public class OnClickTacticItem : UnityEvent<int> { }
    public OnClickTacticItem onClickTacticItem = new OnClickTacticItem();
    protected FpsTacticsData _data;

    private Image _image;

    void Awake()
    {
        if (null == _image)
            _image = GetComponent<Image>();

        _editTacitc.onClick.AddListener(EditTatic);
    }

    void EditTatic()
    {
        UIManager.Instance.Command(UIOperation.Show, UIModelName.FPSTaticEditor, UIManager.CanvasType.top, _data.tactic._id);
    }

    public void Show(int index, FpsTacticsData data, bool select,bool canEdit)
    {
        if(null == _image)
            _image = GetComponent<Image>();

        if (select && canEdit)
        {
            _editTacitc.gameObject.SetActive(true);
        }
        else
        {
            _editTacitc.gameObject.SetActive(false);
        }

        _tacticFamiliarity.text = "";// (data.GetTacticProficiency() * 100).ToString("F2") + "%";
        _tacticName.ShowText(data.tactic._name);
 
        if (null != _activeMark)
        {
            _actived.ShowText("");
            _activeMark.SetActive(select);
        }
        else
        {
            if (data.GetSetting(FpsTacticSeting.Active))
            {
                _actived.ShowText("word.active");
            }
            else
            {
                _actived.ShowText("");
            }
        }

        _data = data;

        if (null != _tempo)
            _tempo.ShowText(tempoText[data.tactic._tempo]);

        if (select)
            _image.color = _selectColor;
        else _image.color = _normalColor;
    }

    public void OnClick()
    {
        onClickTacticItem.Invoke(_data.tactic._id);
    }

    public bool IsSelect { get { return _image.color == _selectColor; } }
}
