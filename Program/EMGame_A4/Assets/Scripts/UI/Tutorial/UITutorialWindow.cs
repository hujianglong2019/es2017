using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;

public class UITutorialWindow : MonoBehaviour
{
    public RectTransform _highLightArea, _highLightKuang;
    public UITextEffect _dialogContentText;
    public UIStaffHead _secretary;
    public RectTransform _dialog;
    public GameObject _buttonOK, _buttonNext;
    public GameObject _arrowUp, _arrowDown, _arrowLeft, _arrowRight;

    Transform _uiTransform;
    RectTransform _elementRect;
    int _contentTextPage;
    int _elementSiblingIndex;
    Transform _elementParent;
    TutorialWindowType _type;
    bool _elementEnable;
    List<string> _contentText;

    public void StartTutorial(UIBase ui, string element, List<string> content, TutorialWindowType type)
    {
        _highLightArea.anchoredPosition = _highLightKuang.anchoredPosition = new Vector2(0, 10000);
        _dialog.gameObject.SetActive(false);
        _dialogContentText.gameObject.SetActive(false);

        _arrowUp.SetActive(false);
        _arrowDown.SetActive(false);
        _arrowLeft.SetActive(false);
        _arrowRight.SetActive(false);
        gameObject.SetActive(true);
        _contentText = content;
        StartCoroutine(StartTutorialCo(ui, element, type));
    }

    IEnumerator StartTutorialCo(UIBase ui, string element, TutorialWindowType type)
    {
        if (null != _uiTransform)
            DestroyImmediate(_uiTransform.gameObject);

        yield return new WaitForEndOfFrame();

        _secretary.Show(GameManager.Instance._game.Secretary);
        Utility.SetActive(_buttonOK, false);
        Utility.SetActive(_buttonNext, false);
        _dialog.gameObject.SetActive(true);
        _contentTextPage = 1;
        _type = type;

        if (!string.IsNullOrEmpty(element))
        {
            _highLightArea.gameObject.SetActive(true);
            _highLightKuang.gameObject.SetActive(true);

            AnalysisElement(ui, ref element);
            _elementRect = GameObject.Find(element).GetComponent<RectTransform>();
            _elementParent = _elementRect.parent;
            _elementSiblingIndex = _elementRect.GetSiblingIndex();

            //if (null != _elementRect.GetComponent<Graphic>() && !_elementRect.GetComponent<Renderer>().isVisible)
            {
                ScrollRect scroll = _elementRect.GetComponentInParent<ScrollRect>();
                if (null != scroll)
                {
                    Vector2 scrollSize = scroll.GetComponent<RectTransform>().sizeDelta;
                    RectTransform temp = Instantiate(_elementRect);
                    temp.pivot = new Vector2(0.5f, 0.5f);
                    temp.anchorMin = temp.anchorMax = new Vector2(0f, 1f);
                    temp.position = _elementRect.position;
                    temp.SetParent(scroll.transform);
                    if (scroll.horizontal)
                    {
                        if (temp.anchoredPosition.x < scroll.content.anchoredPosition.x)
                            scroll.content.anchoredPosition -= new Vector2(scroll.content.anchoredPosition.x - temp.anchoredPosition.x + temp.sizeDelta.x / 2, 0);
                        else if (scroll.content.anchoredPosition.x + scrollSize.x < temp.anchoredPosition.x)
                            scroll.content.anchoredPosition += new Vector2(0, temp.anchoredPosition.x - (scroll.content.anchoredPosition.x + scrollSize.x) + +temp.sizeDelta.x / 2);
                    }
                    else
                    {
                        if (temp.anchoredPosition.y > scroll.content.anchoredPosition.y)
                            scroll.content.anchoredPosition -= new Vector2(0, temp.anchoredPosition.y - scroll.content.anchoredPosition.y + temp.sizeDelta.y / 2);
                        else if (scroll.content.anchoredPosition.y - scrollSize.y > temp.anchoredPosition.y)
                            scroll.content.anchoredPosition += new Vector2(0, (scroll.content.anchoredPosition.y - scrollSize.y) - temp.anchoredPosition.y + temp.sizeDelta.y / 2);
                    }
                    DestroyImmediate(temp.gameObject);
                }
            }

            _highLightArea.SetParent(_elementRect);
            _highLightKuang.SetParent(_elementRect);
            _highLightArea.localScale = Vector3.one;
            _highLightArea.anchoredPosition = Vector2.zero;
            _highLightArea.sizeDelta = _elementRect.sizeDelta + new Vector2(5, 5);
            _highLightKuang.localScale = Vector3.one;
            _highLightKuang.anchoredPosition = Vector2.zero;
            _highLightKuang.sizeDelta = _elementRect.sizeDelta + new Vector2(5, 5);
            _highLightArea.SetParent(transform);
            _highLightKuang.SetParent(transform);
            _highLightArea.SetAsFirstSibling();
            _highLightKuang.SetSiblingIndex(type == TutorialWindowType.Action ? 3 : 2);

            ResetDialogPosition();

            _uiTransform = Instantiate(ui.transform);
            RectTransform rect = _uiTransform.GetComponent<RectTransform>();
            RectTransform target = ui.GetComponent<RectTransform>();
            Vector2 size = rect.sizeDelta;
            if (size.x < 0) size.x *= -1;
            if (size.y < 0) size.y *= -1;
            rect.sizeDelta = size;
            _uiTransform.SetParent(transform);
            _uiTransform.localScale = Vector3.one;
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            _uiTransform.position = ui.transform.position;
            _uiTransform.SetParent(_highLightArea);
        }
        else
        {
            _highLightArea.gameObject.SetActive(false);
            _highLightKuang.gameObject.SetActive(false);

            _dialog.anchoredPosition = Vector2.zero;
        }
        //_elementRect.SetParent(transform);
        //_elementRect.SetAsLastSibling();
        _elementEnable = false;

        if (type == TutorialWindowType.Action)
        {
            Button button = _elementRect.GetComponentInChildren<Button>();
            if(null == button)
            {
                Debug.LogError("Element doesn't have button to do action !!!");
            }
            button.onClick.AddListener(OnTutorialDone);
        }

        yield return new WaitForSeconds(0.5f);
        _dialogContentText.gameObject.SetActive(true);
        ShowText();
    }

    public void OnTutorialDone()
    {
        if (null != _uiTransform)
        {
            DestroyImmediate(_uiTransform.gameObject);
            _uiTransform = null;
        }
        gameObject.SetActive(false);

        if (_type == TutorialWindowType.Action)
        {
            //还原element
            _elementRect.SetParent(_elementParent);
            _elementRect.SetSiblingIndex(_elementSiblingIndex);
            Button button = _elementRect.GetComponentInChildren<Button>();
            button.onClick.RemoveListener(OnTutorialDone);
        }

        //通知UIManager引导结束
        UIManager.Instance.EndTutorialWindow();
    }

    void LateUpdate()
    {

        if(_contentText.Count > _contentTextPage)
        {
            if(Input.GetMouseButtonDown(0))
            {
                _contentTextPage++;
                ShowText();
            }
        }

        bool dialogOver = _contentText.Count == _contentTextPage;

        //对话说完才能触发Action
        if (_type == TutorialWindowType.Action && !_elementEnable && dialogOver)
        {
            _elementEnable = true;
            _elementRect.SetParent(transform);
            _elementRect.SetSiblingIndex(2);
        }

        Utility.SetActive(_buttonNext, !dialogOver);

        if (dialogOver)
            Utility.SetActive(_buttonOK, _type == TutorialWindowType.Dialog);
        else
            Utility.SetActive(_buttonOK, false);
    }

    void ShowText(bool effect = true)
    {
        _dialogContentText._textStr = Language.Instance.GetText(_contentText[_contentTextPage - 1]);
        _dialogContentText.ShowTypingEffect(effect);
    }

    void ResetDialogPosition()
    {
        Vector2 pos = _highLightArea.anchoredPosition;
        Vector2 horizontal = new Vector2(pos.x - _highLightArea.sizeDelta.x / 2, pos.x + _highLightArea.sizeDelta.x / 2);
        Vector2 vertical = new Vector2(pos.y + _highLightArea.sizeDelta.y / 2, pos.y - _highLightArea.sizeDelta.y / 2);
        if(_dialog.sizeDelta.y + vertical.x > 540 && _dialog.sizeDelta.y - vertical.y > 540) //竖向长
        {
            //尝试左摆
            if(960 + horizontal.x > 960 - horizontal.y && _dialog.sizeDelta.x < 960 + horizontal.x)
            {
                _dialog.anchoredPosition = new Vector2(horizontal.x - _dialog.sizeDelta.x / 2, pos.y);
                _arrowRight.SetActive(true);
            }
            //右摆
            else if(960 + horizontal.x < 960 - horizontal.y && _dialog.sizeDelta.x < 960 - horizontal.y)
            {
                _dialog.anchoredPosition = new Vector2((horizontal.y + _dialog.sizeDelta.x / 2), pos.y);
                _arrowLeft.SetActive(true);
            }
            else
            {
                _dialog.anchoredPosition = _highLightArea.anchoredPosition;
            }
        }
        else
        {
            //上摆
            if (540 - vertical.x > 540 + vertical.y && _dialog.sizeDelta.y < 540 - vertical.x)
            {
                _dialog.anchoredPosition = new Vector2(pos.x, vertical.x + _dialog.sizeDelta.y / 2);
                _arrowDown.SetActive(true);
            }
            //下摆
            else if (540 - vertical.x < 540 + vertical.y && _dialog.sizeDelta.y < 540 + vertical.y)
            {
                _dialog.anchoredPosition = new Vector2(pos.x, vertical.y - _dialog.sizeDelta.y / 2);
                _arrowUp.SetActive(true);
            }
            else
            {
                _dialog.anchoredPosition = _highLightArea.anchoredPosition;
            }
        }
    }

    void AnalysisElement(UIBase ui, ref string element)
    {
        if(ui is UIHeroSkillResearch)
        {
            UIHeroSkillResearch _ui = (UIHeroSkillResearch)ui;
            switch (element)
            {
                case "_uiHeroSkillResearchPlayerElement":
                    element = _ui._uiHeroSkillResearchPlayerElement;
                    break;
                case "_uiHeroSkillResearchHeroElement":
                    element = _ui._uiHeroSkillResearchHeroElement;
                    break;
                case "_uiHeroSkillResearchSkillElement":
                    element = _ui._uiHeroSkillResearchSkillElement;
                    break;
                case "_uiHeroSkillResearchCoachElement":
                    element = _ui._uiHeroSkillResearchCoachElement;
                    break;
            }
        }
    }
}

public enum TutorialWindowType
{
    Action,
    Dialog,
}