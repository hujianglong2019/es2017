using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;
using LuaInterface;

public class UITeamMemberHead : MonoBehaviour
{
    public Image _head;
    public Image _hair;
    public Image _bread;
    public Image _eyebrow;
    public Image _eye;
    public Image _glass;
    public Image _selected;
    public Text _name;
    public TextMeshProUGUI _namePro;
    public Text _dubugId;
    public UIOverallStar _overall;
    public Text _position;
    public TextMeshProUGUI _positionPro;

    public EMTeamMember member
    {
        get
        {
            return _member;
        }
    }

    private EMTeamMember _member;
    private Image _bg;
    public bool _bSelected;

    void Awake()
    {
        _bSelected = false;
        _bg = GetComponent<Image>();
    }

    public void Show(EMTeamMember member)
    {
        _member = member;

        if (GameManager.Instance._gameMode == GameMode.Club)
        {
            if (_member._data.customfigure.Contains(".png"))
            {
                ShowHeadIcon(_member._data.customfigure);
            }
            else
            {
                ShowHeadIcon(_member._data.figure);
            }
        }
        else if(GameManager.Instance._gameMode == GameMode.Career)
        {
            ShowHeadIcon(_member._role.GetRoleHeadImage());
        }

        Selected(_bSelected);
        if (_name!=null)
        {
            _name.text = member._data.nickName;
        }

        if(_namePro!=null)
        {
            _namePro.text = "<link=\"ai_teammember:" + member._data.id.ToString() + "\">" + member._data.nickName + "</link>";
        }

        if(null != _overall)
        {
            _overall.Show(_member.Potential / 100, _member.Overall / 100);
        }

        if(null != _position)
        {
            if(_member._data.game == EMGameType.MOBA)
                _position.ShowText("STRINGS.CONFIG.POSITION_MOBA." + member._data.position[0]);
            else if (_member._data.game == EMGameType.FPS)
                _position.ShowText("STRINGS.CONFIG.POSITION_FPS." + member._data.position[0].ToUpper());
        }

        if(null != _positionPro)
        {
            if (_member._data.game == EMGameType.MOBA)
                _positionPro.ShowTextMesh("STRINGS.CONFIG.POSITION_MOBA." + member._data.position[0]);
            else if (_member._data.game == EMGameType.FPS)
                _positionPro.ShowTextMesh("STRINGS.CONFIG.POSITION_FPS." + "." + member._data.position[0].ToUpper());
        }

        if(GameManager.Exists && GameManager.Instance._debugMode && _dubugId != null)
        {
            _dubugId.gameObject.SetActive(true);
            _dubugId.text = member._data.dataRandomId.ToString();
        }
        else if (_dubugId != null)
        {
            _dubugId.gameObject.SetActive(false);
        }
    }

    public void Selected(bool value)
    {
        if (_selected == null)
            return;

        if (value)
            _selected.gameObject.SetActive(true);
        else _selected.gameObject.SetActive(false);
    }

    public void ShowHeadIcon(Sprite sp)
    {
        if (_head == null)
            return;

        if (_eyebrow == null)
        {
            _eyebrow = GameObject.Instantiate(_glass);
            _eyebrow.transform.SetParent(_glass.transform.parent);
            _eyebrow.GetComponent<RectTransform>().sizeDelta = _glass.GetComponent<RectTransform>().sizeDelta;
            _eyebrow.GetComponent<RectTransform>().localPosition = _glass.GetComponent<RectTransform>().localPosition;
            _eyebrow.GetComponent<RectTransform>().localScale = Vector3.one;
            _eyebrow.GetComponent<RectTransform>().SetSiblingIndex(2);
        }

        if (_eye == null)
        {
            _eye = GameObject.Instantiate(_glass);
            _eye.transform.SetParent(_glass.transform.parent);
            _eye.GetComponent<RectTransform>().sizeDelta = _glass.GetComponent<RectTransform>().sizeDelta;
            _eye.GetComponent<RectTransform>().localPosition = _glass.GetComponent<RectTransform>().localPosition;
            _eye.GetComponent<RectTransform>().localScale = Vector3.one;
            _eye.GetComponent<RectTransform>().SetSiblingIndex(3);
        }

        _head.gameObject.SetActive(false);
        _hair.gameObject.SetActive(false);
        _bread.gameObject.SetActive(false);
        _glass.gameObject.SetActive(false);
        _eyebrow.gameObject.SetActive(false);
        _eye.gameObject.SetActive(false);


        if (sp != null)
        {
            _head.gameObject.SetActive(true);
            _head.sprite = sp;
            _head.preserveAspect = true;
            return;
        }
    }

    public void ShowHeadIcon(string icon)
    {
        if (_head == null)
            return;

        if (_eyebrow == null)
        {
            _eyebrow = GameObject.Instantiate(_glass);
            _eyebrow.transform.SetParent(_glass.transform.parent);
            _eyebrow.GetComponent<RectTransform>().sizeDelta = _glass.GetComponent<RectTransform>().sizeDelta;
            _eyebrow.GetComponent<RectTransform>().localPosition = _glass.GetComponent<RectTransform>().localPosition;
            _eyebrow.GetComponent<RectTransform>().localScale = Vector3.one;
            _eyebrow.GetComponent<RectTransform>().SetSiblingIndex(2);
        }

        if (_eye == null)
        {
            _eye = GameObject.Instantiate(_glass);
            _eye.transform.SetParent(_glass.transform.parent);
            _eye.GetComponent<RectTransform>().sizeDelta = _glass.GetComponent<RectTransform>().sizeDelta;
            _eye.GetComponent<RectTransform>().localPosition = _glass.GetComponent<RectTransform>().localPosition;
            _eye.GetComponent<RectTransform>().localScale = Vector3.one;
            _eye.GetComponent<RectTransform>().SetSiblingIndex(3);
        }

        _head.gameObject.SetActive(false);
        _hair.gameObject.SetActive(false);
        _bread.gameObject.SetActive(false);
        _glass.gameObject.SetActive(false);
        _eyebrow.gameObject.SetActive(false);
        _eye.gameObject.SetActive(false);


        if (icon.Contains(".png"))
        {
            Sprite sp = ResourceManager.GetPlayerLogo("PlayerData",icon);
            
            if (sp != null)
            {
                _head.gameObject.SetActive(true);
                _head.sprite = sp;
                _head.preserveAspect = true;
                return;
            } 
        }


        Sprite customsp = ResourceManager.GetCustomPlayerIcon(icon);
        if(customsp != null)
        {
            _head.gameObject.SetActive(true);
            _head.sprite = customsp;
            _head.preserveAspect = true;
            return;
        }
           
        string[] figure = icon.Split('_');

        string head = "";
        for (int i = 0; i < figure.Length; i++)
        {
            if (figure[i].Contains("head"))
            {
                Sprite headSprite = ResourceManager.FindSprite("UI/head", figure[i]);

                if (headSprite != null)
                {
                    _head.sprite = headSprite;
                    _head.gameObject.SetActive(true);
                    head = figure[i];

                    for (int j = 0; j < figure.Length; j++)
                    {
                        if (figure[j].Contains("hair"))
                        {
                            Sprite hairSprit = ResourceManager.FindSprite("UI/head", head + "_" + figure[j]);

                            if (hairSprit != null)
                            {
                                _hair.sprite = hairSprit;
                                _hair.gameObject.SetActive(true);
                            }
                        }
                        else if (figure[j].Contains("bread"))
                        {
                            Sprite breadSprit = ResourceManager.FindSprite("UI/head", head + "_" + figure[j]);

                            if (breadSprit != null)
                            {
                                _bread.sprite = breadSprit;
                                _bread.gameObject.SetActive(true);
                            }
                        }
                        else if (figure[j].Contains("glass"))
                        {
                            Sprite glassSprit = ResourceManager.FindSprite("UI/head", head + "_" + figure[j]);

                            if (glassSprit != null)
                            {
                                _glass.sprite = glassSprit;
                                _glass.gameObject.SetActive(true);
                            }
                        }
                        else if (figure[j].Contains("eyebrow"))
                        {
                            Sprite glassSprit = ResourceManager.FindSprite("UI/head", head + "_" + figure[j]);

                            if (glassSprit != null)
                            {
                                _eyebrow.sprite = glassSprit;
                                _eyebrow.gameObject.SetActive(true);
                            }
                        }
                        else if (figure[j].Contains("eyes"))
                        {
                            Sprite glassSprit = ResourceManager.FindSprite("UI/head", head + "_" + figure[j]);

                            if (glassSprit != null)
                            {
                                _eye.sprite = glassSprit;
                                _eye.gameObject.SetActive(true);
                            }
                        }
                    }
                }

                break;
            }
        }
    }

    public void ShowUITeamMember()
    {
        UIManager.Instance.Command(UIOperation.Show, UIModelName.TeamMember, UIManager.CanvasType.normal, _member._data.id);
    }
}
