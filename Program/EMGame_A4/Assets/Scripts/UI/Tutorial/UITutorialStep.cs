using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;


public class UITutorialStep : MonoBehaviour {

    private Animation _animation;
    private Image _head;
    [HideInInspector]
    public GameObject _sourceParent;

    public UnityAction OnTutorialStepEnd;
    public UITutorialSequence.TutorialStepType _gameType;
    public RectTransform _targetRect;
    private Image _targetRectImage;
    public Image _cover;
    public RectTransform[] _covers;

    [HideInInspector]
    public UITextEffect _textContentEffect;
    [HideInInspector]
    public TextScript _textContent;

    [HideInInspector]
    public Text _textContent2;

    public bool _mustClickTargetRect;

    public List<string> _stepWords;//多句话提示
    public int _stepWordsIndex;

    public List<string> _words;//有对话显示对话
    public string _wordFinishedFunction;//对话结束后的调用函数

    public string _stepEndFunction;//这一步引导结束后的调用函数
    public string _nextTutorialSequence;//这一步引导结束后的跳转的引导（强制打开）

    private Canvas _canvas;

    void Awake()
    {
        _animation = GetComponent<Animation>();
        _targetRectImage = _targetRect.gameObject.GetComponent<Image>();
        Transform head = this.transform.Find("Animation/bg/Head");
        if (head != null)
        {
            _head = head.gameObject.GetComponent<Image>();
        }

        Transform contentText = this.transform.Find("Animation/bg/TextContent");
        if(contentText!=null)
        {
            _textContent = contentText.gameObject.GetComponent<TextScript>();
            _textContentEffect = contentText.gameObject.GetComponent<UITextEffect>();
        }

        Transform contentText2 = this.transform.Find("Animation/bg/TextContent2");
        if (contentText2 != null)
        {
            _textContent2 = contentText2.GetComponent<Text>();
        }

        if (GameManager.Instance._gameMode == GameMode.Club)
        {
            for (int i = 0; i < _targetRect.childCount; i++)
            {
                Image shan = _targetRect.GetChild(i).GetComponent<Image>();
                if (shan != null)
                {
                    if (_mustClickTargetRect)
                        shan.raycastTarget = false;
                    else shan.raycastTarget = true;
                }
            }
        }
    }

    public void Show()
    {
        gameObject.SetActive(true);

        _canvas = this.transform.GetComponentInParent<Canvas>();

        if (!string.IsNullOrEmpty(_nextTutorialSequence))
        {
            GameManager.Instance.GetTutorialManager()._tutorialCheck[_nextTutorialSequence] = false;
        }

        //if(_head!=null)
        //    _head.sprite = ResourceManager.GetPlayerLogo("SecretaryData", GameManager.Instance._game.Secretary._data.head);

        if (GameManager.Instance._gameMode == GameMode.Club)
        {
            int extensionIndex = GameManager.Instance._game.Secretary._data.head.LastIndexOf('.');
            if (extensionIndex > 0)
            {
                string half = GameManager.Instance._game.Secretary._data.head.Substring(0, extensionIndex);
                half += "_halflength.png";
                _head.sprite = ResourceManager.GetPlayerLogo("SecretaryData", half);
            }

            if (_head.sprite == null)
            {
                _head.sprite = ResourceManager.GetPlayerLogo("SecretaryData", "secretary_1_halflength.png");
            }
        }
        else if(GameManager.Instance._gameMode == GameMode.Career)
        {
            CfgCareerNPC coach = GameManager.Instance._careerGame._npcManager.GetNpc(GameManager.Instance._careerGame._player._cocahID);
            if (null != coach)
                _head.sprite = coach._roleData._imageHead;
        }

        if (_textContentEffect != null)
        {
            _textContentEffect._textStr = Language.Instance.GetText(_textContent._textKey);
            _textContentEffect.ShowTypingEffect();
        }

        if(_stepWords.Count>0)
        {
            _stepWordsIndex = 0;
            _textContentEffect._textStr = Language.Instance.GetText(_stepWords[_stepWordsIndex]);
            _textContentEffect.ShowTypingEffect();
        }
            
        if (_words.Count>0)
        {
            foreach(var item in _covers)
            {
                Utility.SetActive(item.gameObject, false);
            }

            Utility.SetActive(_animation.gameObject, false);

            UIManager.Instance.Command(UIOperation.Show, UIModelName.TutoriaDialog, UIManager.CanvasType.top, _words, new UnityAction(OnCloseTutoriaDialog), _wordFinishedFunction, _sourceParent);
        }

        float x1 = _cover.GetComponent<RectTransform>().rect.x + _cover.GetComponent<RectTransform>().anchoredPosition.x;

        float y1 = _targetRect.rect.y + _targetRect.anchoredPosition.y + _targetRect.rect.height;

        float w1 = _cover.GetComponent<RectTransform>().rect.width;
        float h1 = _cover.GetComponent<RectTransform>().rect.y + _cover.GetComponent<RectTransform>().anchoredPosition.y + _cover.GetComponent<RectTransform>().rect.height - y1;

        _covers[0].sizeDelta = new Vector2(w1,h1);
        _covers[0].anchoredPosition = new Vector2(x1+ w1/2,y1 +h1/2);
        _covers[0].gameObject.SetActive(true);


        float x2 = _cover.GetComponent<RectTransform>().rect.x + _cover.GetComponent<RectTransform>().anchoredPosition.x;
        float y2 = _cover.GetComponent<RectTransform>().rect.y + _cover.GetComponent<RectTransform>().anchoredPosition.y;
        float w2 = _cover.GetComponent<RectTransform>().rect.width;
        float h2 = _targetRect.rect.y + _targetRect.anchoredPosition.y - y2;

        _covers[1].sizeDelta = new Vector2(w2, h2);
        _covers[1].anchoredPosition = new Vector2(x2 + w2 / 2, y2 + h2 / 2);
        _covers[1].gameObject.SetActive(true);


        float x3 = 0 - _cover.GetComponent<RectTransform>().rect.width/2;
        float y3 = _targetRect.anchoredPosition.y - _targetRect.rect.height / 2;

        float w3 = _targetRect.anchoredPosition.x - _targetRect.rect.width / 2 + _cover.GetComponent<RectTransform>().rect.width / 2;
        float h3 = _targetRect.rect.height;

        _covers[2].sizeDelta = new Vector2(w3, h3);
        _covers[2].anchoredPosition = new Vector2(x3 + w3 / 2, y3 + h3 / 2);
        _covers[2].gameObject.SetActive(true);

        float x4 = _targetRect.anchoredPosition.x + _targetRect.rect.width / 2;
        float y4 = y3;

        float w4 = _cover.GetComponent<RectTransform>().rect.width - w3 - _targetRect.rect.width;
        float h4 = _targetRect.rect.height;

        _covers[3].sizeDelta = new Vector2(w4, h4);
        _covers[3].anchoredPosition = new Vector2(x4 + w4 / 2, y4 + h4 / 2);
        _covers[3].gameObject.SetActive(true);

        Utility.SetActive(_animation.gameObject, true);

        if (_animation != null)
            _animation.Play("DialogOpen");
    }

    void Update()
    {
        if (_stepWords.Count <= 0)
            return;

        if (!_textContentEffect.IsEnd)
        {
            _textContent2.color = new Color(_textContent2.color.r, _textContent2.color.g, _textContent2.color.b, 0f);
            return;
        }

        _textContent2.color = new Color(_textContent2.color.r, _textContent2.color.g, _textContent2.color.b, 1f);

        if (_mustClickTargetRect)
        {
            if (Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1))
            {
                if(_canvas!=null)
                {
                    Vector2 localPos = Vector2.zero;
                    RectTransformUtility.ScreenPointToLocalPointInRectangle(_targetRect, Input.mousePosition, _canvas.worldCamera, out localPos);
                    if(localPos.x > _targetRect.rect.x && localPos.y > _targetRect.rect.y && localPos.x < _targetRect.rect.x+ _targetRect.rect.width&& localPos.y < _targetRect.rect.y + _targetRect.rect.height)
                    {
                        NextWord();
                    }
                }
            }
        }
        else if (Input.anyKeyDown)
        {
            NextWord();
        }
        else if (Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1))
        {
            NextWord();
        }
    }

    void NextWord()
    {
        _stepWordsIndex++;

        if (_stepWordsIndex < _stepWords.Count)
        {
            _textContentEffect._textStr = Language.Instance.GetText(_stepWords[_stepWordsIndex]);
            _textContentEffect.ShowTypingEffect();
        }
        else
        {
            Close();
        }
    }

    public void OnCloseTutoriaDialog()
    {
        gameObject.SetActive(false);

        if (OnTutorialStepEnd != null)
            OnTutorialStepEnd();

        if (_sourceParent != null && _stepEndFunction != "")
            _sourceParent.gameObject.SendMessage(_stepEndFunction);
    }

    public void Close()
    {
        if (_animation != null)
            _animation.Play("DialogClose");

        StartCoroutine("DelayClose");
    }

    IEnumerator DelayClose()
    {
        yield return new WaitForSeconds(0.5f);
        gameObject.SetActive(false);

        if (OnTutorialStepEnd != null)
            OnTutorialStepEnd();

        if (_sourceParent != null && _stepEndFunction != "")
            _sourceParent.gameObject.SendMessage(_stepEndFunction);
    }
}
