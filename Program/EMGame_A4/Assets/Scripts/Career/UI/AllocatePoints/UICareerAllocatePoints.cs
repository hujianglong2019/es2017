using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class UICareerAllocatePoints : UICareerBase
{
    public Text _textPoints;
    public UnityEngine.UI.Extensions.UIPolygon _abilityNew, _ability;
    public Text[] _abilityTitle;
    public List<UICareerAllocatePointItem> _items;
    public Image _role, _roleBg;

    private Action _callback;


    public int points
    {
        get;
        set;
    }

    void OnEnable()
    {
        StartCoroutine(PolygonCO());
    }

    void OnDisable()
    {
        StopCoroutine(PolygonCO());
    }

    IEnumerator PolygonCO()
    {
        yield return null;
        _ability.Refresh();
        _abilityNew.Refresh();
        yield break;
    }

    public void RefreshAbility()
    {
        for(int i = 0; i < 5; i ++)
        {
            float abiltiy = GameManager.Instance._careerGame._player._gamerAbility[i];
            _ability.VerticesDistances[i] = Mathf.Sqrt(abiltiy) / 10;
            _abilityNew.VerticesDistances[i] = Mathf.Sqrt(abiltiy + _items[i].AddPoints) / 10;
            _abilityTitle[i].text = LanguageManager.Instance.GetText("STRINGS.CONFIG.MOBA_ABILITY." + ((EMGameAblilityMoba)(i + 1)).ToString().ToUpper()) + "(" + ((int)abiltiy + _items[i].AddPoints).ToString() + ")";
            _items[i].Show();
        }

        _textPoints.text = string.Format(XL.Game.Language.Language.Instance.GetText("STRINGS.UI.CAREERUI.ALLOCATE.AVALIABLEPOINTS"), points.ToString());

        _ability.Refresh();
        _abilityNew.Refresh();
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        points = GameManager.Instance._careerGame._player.gamerPoints;
        for (int i = 0; i < _items.Count; i++)
        {
            _items[i].Init(this, i);
        }

        RefreshAbility();

        _callback = null;
        if (argument.Length > 0 && argument[0]!=null && argument[0] is Action)
            _callback = argument[0] as Action;

        EMCareerPlayer player = GameManager.Instance._careerGame._player;
        if(_role!=null && _roleBg!=null)
            _role.sprite = _roleBg.sprite = player.GetRoleHalfImage();

        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.Career_UI_Show, false, 0);
    }

    public override void Close(params object[] argument)
    {
        base.Close(argument);

        if (_callback != null)
            _callback();
    }

    protected override void ShowBottomBar()
    {
    }

    protected override void HideBottomBar()
    {
    }

    public void OnConfirmClick()
    {
        UIManager.Instance.Command(UIOperation.Hide, this._modleName, this._canvasType);

        for (int i = 0; i < 5; i++)
        {
            GameManager.Instance._careerGame._player.ChangeGamePoint(-_items[i].AddPoints);
            GameManager.Instance._careerGame._player._gamerAbility[i] += _items[i].AddPoints;
        }
    }

    public void OnClickBack()
    {
        UIManager.Instance.Command(UIOperation.Hide, this._modleName, this._canvasType);
    }

    protected override bool UpdateHotKey()
    {
        if (!base.UpdateHotKey())
        {
            return false;
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            OnClickBack();
        }
        else if (Input.GetKeyDown(KeyCode.Return))
        {
            OnConfirmClick();
        }

        return true;
    }
}
