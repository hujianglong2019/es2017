using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class EMMobaWarChessProgressItem : MonoBehaviour
{
    public Image _icon;

    public GameObject _blueSide;
    public Text _bluePosition;
    public GameObject _redSide;
    public Text _redPosition;
    public Image _attack;

    private float _maxProgress;
    private RectTransform _rect;

    protected bool _dead;

    public void Init(EMMobaWarChessRole role)
    {
        _dead = false;

        if(role._player._side == 0)
        {
            Utility.SetActive(_blueSide, true);
            Utility.SetActive(_redSide, false);
            _bluePosition.text = role._player._playerPositionStr;
        }
        else
        {
            Utility.SetActive(_blueSide, false);
            Utility.SetActive(_redSide, true);
            _redPosition.text = role._player._playerPositionStr;
        }

        _icon.sprite = role._player._mobaPlayerChampionNew._champion._simImage;
        _attack.gameObject.SetActive(false);
        GetComponent<CanvasGroup>().DOFade(1, 1);

        OnProgressChange(role.actValue);
        role.OnActValueSet = OnProgressChange;
        role.OnActValueReset = OnProgressReset;
        role.OnDamage = OnDamage;
        role.OnDead = OnDead;
    }

    public void Init(EMMobaWarChessTower tower)
    {
        _dead = false;

        if (tower._team == 0)
        {
            Utility.SetActive(_blueSide, true);
            Utility.SetActive(_redSide, false);
            _bluePosition.text = XL.Game.Language.Language.Instance.GetText("STRINGS.UI.CAREERUI.BATTLE.TOWER");
            _icon.sprite = ResourceManager.FindSprite("UI/CareerUI2", "icon_tower1");
        }
        else
        {
            Utility.SetActive(_blueSide, false);
            Utility.SetActive(_redSide, true);
            _redPosition.text = XL.Game.Language.Language.Instance.GetText("STRINGS.UI.CAREERUI.BATTLE.TOWER");
            _icon.sprite = ResourceManager.FindSprite("UI/CareerUI2", "icon_tower2");
        }

        _attack.gameObject.SetActive(false);
        GetComponent<CanvasGroup>().DOFade(1, 1);

        OnProgressChange(0);
        tower.OnActValueSet = OnProgressChange;
        tower.OnTargertChange = Show;
    }

    void OnProgressReset(float value)
    {
        if (_dead)
            return;

        float progress = (value - EMMobaWarChessManager.MIN_ACTVALUE) / (EMMobaWarChessManager.MAX_ACTVALUE - EMMobaWarChessManager.MIN_ACTVALUE);

        Tweener tweener = GetComponent<CanvasGroup>().DOFade(0, 0.5F);
        tweener.OnComplete(delegate {
            Tweener tweener2 = GetComponent<CanvasGroup>().DOFade(1, 0.2F);
            tweener2.SetEase(Ease.Linear);
            Vector2 pos = SetProgress(progress);
            GetComponent<RectTransform>().anchoredPosition = new Vector2(pos.x - 10, pos.y);
            tweener2 = GetComponent<RectTransform>().DOAnchorPosX(pos.x, 0.2F);
            tweener2.SetEase(Ease.Linear);
            tweener2.OnComplete(delegate {
                EMMobaWarChessManager.Instance._pause = false;
            });
        });
    }

    void OnProgressChange(float value)
    {
        if (_dead)
            return;

        GetComponent<CanvasGroup>().DOFade(1, 1);
        float progress = (value - EMMobaWarChessManager.MIN_ACTVALUE) / (EMMobaWarChessManager.MAX_ACTVALUE - EMMobaWarChessManager.MIN_ACTVALUE);
        SetProgress(progress);

        if (value >= EMMobaWarChessManager.MAX_ACTVALUE)
        {
            RectTransform end = EMMobaWarChessManager.Instance._render._ui._progressEnd;
            Tweener tweener = GetComponent<RectTransform>().DOAnchorPosX(end.anchoredPosition.x, 0.2F);
            tweener.SetEase(Ease.Linear);
            tweener.OnComplete(delegate {
                EMMobaWarChessManager.Instance._pause = false;
                end.GetComponent<CanvasGroup>().alpha = 1F;
                Tweener tweener2 = end.GetComponent<CanvasGroup>().DOFade(0.5F, 0.1F).SetLoops(5);
                tweener2.SetEase(Ease.Linear);
            });
        }
    }

    public Vector2 SetProgress(float progress)
    {
        if (progress > 1)
            progress = 1;

        if (null == _rect)
        {
            _rect = GetComponent<RectTransform>();
            _maxProgress = _rect.parent.GetComponent<RectTransform>().sizeDelta.x;
        }

        _rect.anchoredPosition = new Vector2(_maxProgress * progress , 0);
        return _rect.anchoredPosition;
    }

    void OnDamage(float value)
    {
        if (_dead)
            return;

        _attack.gameObject.SetActive(true);
        _attack.color = new Color(1, 0, 0, 0);
        Tweener tweener = _attack.DOFade(0.5F, 0.1F).SetLoops(5, LoopType.Yoyo).OnComplete(delegate { _attack.gameObject.SetActive(false); }) ;
    }

    void OnDead()
    {
        _dead = true;
        GetComponent<CanvasGroup>().DOFade(0, 1);
    }

    void Show(bool show)
    {
        Utility.SetActive(gameObject, show);
    }
}
