using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using System;
using UnityEngine.EventSystems;

public class UICareerMapSite : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public uint _sceneID;

    public RectTransform _trans;
    public Image _icon;
    public Image _icon_bg;
    public Text _name;

    public GameObject _selected;
    public GameObject _player;
    public GameObject _into;

    public Action<uint> OnSelectScene;

    protected bool _open;
    protected bool _haveChild;
    protected bool _isSelect;

    private void Awake()
    {
        _selected.GetComponent<CanvasGroup>().alpha = 0.5F;
        _selected.GetComponent<CanvasGroup>().DOFade(1, 1F).SetLoops(-1, LoopType.Yoyo).SetAutoKill(false).Pause();
        Color c = _player.GetComponent<Image>().color;
        c.a = 0.5F;
        _player.GetComponent<Image>().color = c;
        _player.GetComponent<Image>().DOFade(1, 0.8F).SetLoops(-1, LoopType.Yoyo);

        c = _into.GetComponent<Image>().color;
        c.a = 0.5F;
        _into.GetComponent<Image>().color = c;
        _into.GetComponent<Image>().DOFade(1, 0.8F).SetLoops(-1, LoopType.Yoyo);

    }

    public void OnPointerEnter(PointerEventData data)
    {
        Select(true);
    }
    public void OnPointerExit(PointerEventData data)
    {
        Select(false);
    }

    private void OnDisable()
    {
        StopCoroutine("ShowEffcet");
    }

    public void ShowSingle(uint sceneID,CfgCareerScenePosition site)
    {
        _sceneID = site._sceneID;
        CfgCareerScene cfg = GameManager.Instance._careerGame._sceneManager.GetScene(_sceneID);
        _open = sceneID == _sceneID;
        if (!_open)
        {
            Utility.SetActive(gameObject, false);
            return;
        }

        GetComponent<RectTransform>().anchoredPosition = site._position.Vector2;
        _name.ShowText(cfg._name);
        _icon.sprite = cfg._icon;
        _icon.color = Color.black;

        if (cfg._icon_bg != null)
        {
            _icon_bg.sprite = cfg._icon_bg;
        }

        Utility.SetActive(gameObject, true);
        Utility.SetActive(_selected, false);
        _icon.GetComponent<CanvasGroup>().alpha = 0F;
        _icon.GetComponent<RectTransform>().localScale = Vector3.zero;
        _name.transform.parent.GetComponent<CanvasGroup>().alpha = 0F;
        _player.SetActive(false);
        _into.SetActive(false);
        _trans.anchoredPosition = new Vector2(_trans.anchoredPosition.x, 0);

        DelayCallFunctionManager.Instance.StartDelayCallFunction(this.gameObject, ShowEffcet, UnityEngine.Random.Range(0.1F, 0.3F));
    }


    public void Show(uint parentSceneID,CfgCareerScenePosition site)
    {
        _sceneID = site._sceneID;
        CfgCareerScene cfg = GameManager.Instance._careerGame._sceneManager.GetScene(_sceneID);
        _open = IsOpen(_sceneID);
        if (!_open)
        {
            Utility.SetActive(gameObject, false);
            return;
        }

        _haveChild = false;
        if (cfg._parentSceneID == parentSceneID)
        {
            List<CfgCareerScene> childScenes = GameManager.Instance._careerGame._sceneManager.GetChildScene(cfg.ID);
            if(childScenes.Count>0)
            {
                bool allClose = true;
                foreach (var child in childScenes)
                {
                    if (IsOpen(child.ID))
                    {
                        allClose = false;
                        break;
                    }
                }
                if (allClose)
                {
                    _open = false;
                }
                else
                {
                    _haveChild = true;
                }
            }
        }
        else
        {
            _open = false;
        }

        if (!_open)
        {
            Utility.SetActive(gameObject, false);
            return;
        }

        GetComponent<RectTransform>().anchoredPosition = site._position.Vector2;
        _name.ShowText(cfg._name);
        _icon.sprite = cfg._icon;
        _icon.color = Color.black;

        if(cfg._icon_bg!=null)
        {
            _icon_bg.sprite = cfg._icon_bg;
        }

        Utility.SetActive(gameObject, true);
        Utility.SetActive(_selected, false);
        _icon.GetComponent<CanvasGroup>().alpha = 0F;
        _icon.GetComponent<RectTransform>().localScale = Vector3.zero;
        _name.transform.parent.GetComponent<CanvasGroup>().alpha = 0F;
        _player.SetActive(false);
        _into.SetActive(false);
        _trans.anchoredPosition = new Vector2(_trans.anchoredPosition.x, 0);

        DelayCallFunctionManager.Instance.StartDelayCallFunction(this.gameObject,ShowEffcet,UnityEngine.Random.Range(0.1F,0.3F));
    }

    bool IsOpen(uint scenceID)
    {
        CfgCareerScene cfg = GameManager.Instance._careerGame._sceneManager.GetScene(_sceneID);
        foreach (var condition in cfg._activeConditions)
        {
            if (!EMCareerUtility.CheckCondition(condition))
            {
                return false;
            }
        }

        foreach (var condition in cfg._openConditions)
        {
            if (!EMCareerUtility.CheckCondition(condition))
            {
                return false;
            }
        }

        return true;
    }

    void ShowEffcet()
    {
        _icon.GetComponent<CanvasGroup>().DOFade(1, 0.5F);
        _name.transform.parent.gameObject.SetActive(false);
  
        _icon.GetComponent<RectTransform>().DOScale(1, 0.5F).SetEase(Ease.OutBounce).OnComplete(delegate {
            _name.transform.parent.gameObject.SetActive(true);
    
            _name.transform.parent.GetComponent<CanvasGroup>().DOFade(1, 0.2F);

            _isSelect = GameManager.Instance._careerGame.CurrentScene != null && GameManager.Instance._careerGame.CurrentScene.ID == _sceneID;
  
            if (_haveChild)
            {
                _into.SetActive(true);
                _into.GetComponent<Image>().DOPlayForward();
            }
            else
            {
                _player.SetActive(_isSelect);
                _player.GetComponent<Image>().DOPlayForward();
            }
               
            Select(_isSelect);

            if (_isSelect)
            {
                _icon.color = Color.white;
            }
            else
            {
                _icon.color = Color.black;
            }
        });
    }

    public void Select(bool selected)
    {
        if (_isSelect && !selected)
            return;

        Utility.SetActive(_selected, selected);
        if(selected)
        {
            //_trans.DOAnchorPosY(30, 0.5F);
            _selected.GetComponent<CanvasGroup>().DOPlayForward();
        }
        else
        {
            //_trans.DOAnchorPosY(0, 0.5F);
        }
    }

    public void OnSiteClick()
    {
        if(_open)
        {
            AudioManager.Instance.PlayAudioEffect(AudioNameEnum.Career_UI_Scene, false, 0);
            if (OnSelectScene != null)
                OnSelectScene(_sceneID);
        }
    }
}
