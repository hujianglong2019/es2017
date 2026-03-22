using UnityEngine;
using UnityEngine.UI;
using System;
using UnityEngine.SceneManagement;
using System.Collections;
using XL.Game.Language;


public class UISaveLoadProgress : UIBase
{
    public RectTransform _bg;
    public Text _text;
    public RectTransform _processSaveGame;

    public int _moveSpeed = 20;

    public Action _onSaveComplete;

    private int _moveToTarget = -539;

    private bool _showProgress = false;

    private float _processTotalWidth = 1920f;

    protected override void Awake()
    {
        base.Awake();
    }

    protected override void Update()
    {
        if (!_showProgress)
        {
            _processSaveGame.sizeDelta = new Vector2(0, _processSaveGame.sizeDelta.y);
        }
        else
        {
            _processSaveGame.sizeDelta = new Vector2(_processTotalWidth * GameManager.Instance._saveSystem.CurrentOperationProgress, _processSaveGame.sizeDelta.y);
        }

        Vector2 moveY = Vector2.MoveTowards(_bg.anchoredPosition, new Vector2(_bg.anchoredPosition.x, _moveToTarget), _moveSpeed);
        _bg.anchoredPosition = moveY;
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        _onSaveComplete = null;

        GameManager.Instance._saveSystem.OnSaveComplete = (Action)Action.Combine(GameManager.Instance._saveSystem.OnSaveComplete, new Action(OnSaveComplete));

        _processSaveGame.sizeDelta = new Vector2(0, _processSaveGame.sizeDelta.y);

        _bg.anchoredPosition = new Vector2(_bg.anchoredPosition.x, -209);

        _text.ShowText("STRINGS.UI.SAVELOAD.SAVING");

        if (argument.Length > 0 && null != argument[0])
            StartCoroutine(StartSave(argument[0].ToString()));
        else
            StartCoroutine(StartSave());
    }

    IEnumerator StartSave()
    {
        _showProgress = false;
        yield return new WaitForSeconds(0.45f);
        _showProgress = true;
        GameManager.Instance._saveSystem.Save();
    }

    IEnumerator StartSave(string saveName)
    {
        _showProgress = false;
        yield return new WaitForSeconds(0.45f);
        _showProgress = true;
        GameManager.Instance._saveSystem.SaveAs(saveName, SaveType.Normal, true);
    }

    IEnumerator CloseSave()
    {
        yield return new WaitForSeconds(0.3f);

        UIManager.Instance.Command(UIOperation.Hide, UIModelName.SaveLoadProgress, UIManager.CanvasType.top);

        if (null != _onSaveComplete)
        {
            _onSaveComplete();
            _onSaveComplete = null;
        }
    }

    public override void Close(params object[] argument)
    {
        base.Close(argument);

        GameManager.Instance._saveSystem.OnSaveComplete = (Action)Action.Remove(GameManager.Instance._saveSystem.OnSaveComplete, new Action(OnSaveComplete));
    }

    void OnSaveComplete()
    {
        StartCoroutine(CloseSave());
    }

    void OnLoadComplete()
    {

    }

}
