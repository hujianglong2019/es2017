using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class EMMobaWarChessRoleRender : MonoBehaviour
{
    public int x, y, range;

    public Transform _hero, _effectPoint;
    public Vector3 _heroLocalPosition = new Vector3(0, 0.515f, 0);
    public SpriteRenderer _heroSprite, _heroKuang, _blueSprite, _redSprite;
    public Transform _attack, _select;
    public GameObject _blueBg;
    public GameObject _redBg;
    public GameObject _hpPoint;
    public GameObject _shadow;
    public GameObject _skillEffect;
    public GameObject _roundTip;

    [HideInInspector]
    public EMMobaWarChessRole _roleData;

    public bool _canAttack;

    public Position2Int mapPosition
    {
        get
        {
            return new Position2Int(x, y);
        }
    }

    [HideInInspector]
    public EMMobaWarChessHeroHud _hud;

    [ContextMenu("Respwan")]
    void Respwan()
    {
        Spwan(x, y);
    }

    private void Awake()
    {
        _attack.localScale = Vector3.zero;
        _select.localScale = Vector3.zero;
    }

    void OnDisable()
    {
        DOTween.Kill(_hero);
        DOTween.Kill(_attack);
        DOTween.Kill(_select);
        DOTween.Kill(_heroSprite);
        DOTween.Kill(_heroKuang);
        DOTween.Kill(_blueSprite);
        DOTween.Kill(_redSprite);
        _attack.localScale = Vector3.zero;
        _select.localScale = Vector3.zero;
        _heroSprite.color = _blueSprite.color = _redSprite.color = _heroKuang.color = Color.white;
    }

    void ShowRoundTip(bool show)
    {
        _roundTip.SetActive(show);
    }

    public void ShowCanAttack()
    {
        _canAttack = true;
        //_attack.localScale = new Vector3(0.7f, 0.7f, 0.7f);
        //if (null != _hud)
        //    _hud.ShowTip(_roleData._player._side != EMMobaWarChessManager.Instance._currentPlayer._player._side);
        //Tween tween = _attack.GetComponent<Transform>().DOScale(0.7F, 0.3F);
        //tween.SetEase(Ease.OutBounce);

        //_heroSprite.color = _blueSprite.color = _redSprite.color = _heroKuang.color = Color.white;
        //_heroSprite.DOFade(0.5f, 0.6f).SetLoops(-1, LoopType.Yoyo);
        //_blueSprite.DOFade(0.5f, 0.6f).SetLoops(-1, LoopType.Yoyo);
        //_redSprite.DOFade(0.5f, 0.6f).SetLoops(-1, LoopType.Yoyo);
    }

    public void ShowCannotAttack()
    {
        _heroSprite.color = _blueSprite.color = _redSprite.color = _heroKuang.color = new Color(0.4f, 0.4f, 0.4f);
    }

    public void HideCanAttack()
    {
        _canAttack = false;
        _heroSprite.color = _blueSprite.color = _redSprite.color = _heroKuang.color = Color.white;
        //_attack.localScale = Vector3.zero;
        //if (null != _hud)
        //    _hud.HideTip();
        //Tween tween = _attack.GetComponent<Transform>().DOScale(0, 0.3F);
        //tween.SetEase(Ease.Linear);
        //_heroSprite.color = _blueSprite.color = _redSprite.color = _heroKuang.color = Color.white;
        //DOTween.Kill(_heroSprite);
        //DOTween.Kill(_blueSprite);
        //DOTween.Kill(_redSprite);
        //DOTween.Kill(_heroKuang);

        _attack.localScale = Vector3.zero;
        if (null != _hud)
            _hud.HideTip();

        _select.DOScale(Vector3.zero, 0.1f);
    }

    public void MouseDown()
    {
        if(_canAttack)
            EMMobaWarChessManager.Instance.UseSkill(this.x, this.y);
    }

    public void MouseEnter()
    {
        Vector3 screenPosition = EMMobaWarChessManager.Instance._render._gameCamera.WorldToScreenPoint(transform.position);
        float num = 1920f / Screen.width;
        screenPosition.x *= num;
        screenPosition.y *= num;

        EMMobaWarChessManager.Instance._render._ui.ShowDetailWindow(_roleData, screenPosition);

        if(_canAttack)
        {
            _attack.localScale = new Vector3(0.7f, 0.7f, 0.7f);
            if (null != _hud)
                _hud.ShowTip(_roleData._player._side != EMMobaWarChessManager.Instance._currentPlayer._player._side);

            _select.DOScale(new Vector3(0.1f, 0.1f, 0.1f), 0.1f);

            CfgCareerTalent cfg = EMMobaWarChessManager.Instance.GetCfgTalent(EMMobaWarChessManager.Instance._currentSkill);
            if(null != cfg && cfg._targetCount == CfgCareerTalent.TalentTargetCount.Multiple && cfg._area > 0)
            {
                EMMobaWarChessManager.Instance._render._mapRender.ShowSkillAreaRange(_roleData.position, cfg._area);
                int side = EMMobaWarChessManager.Instance._currentPlayer._player._side;
                foreach (var item in EMMobaWarChessManager.Instance._render.GetRolesInArea(transform.position, cfg._area))
                {
                    if (cfg._target == CfgCareerTalent.TalentTarget.Enemy && item._roleData._player._side == side)
                        continue;
                    if (cfg._target == CfgCareerTalent.TalentTarget.Friend && item._roleData._player._side != side)
                        continue;

                    if (null != item._hud)
                        item._hud.ShowTip(item._roleData._player._side != side);
                }
            }
        }
    }

    public void MouseExit()
    {
        EMMobaWarChessManager.Instance._render._ui.HideDetailWindow();

        if(_canAttack)
        {
            _attack.localScale = Vector3.zero;
            if (null != _hud)
                _hud.HideTip();

            _select.DOScale(Vector3.zero, 0.1f);

            EMMobaWarChessManager.Instance._render._mapRender.HideSkillAreaRange();
            foreach (var item in EMMobaWarChessManager.Instance._render._activedRoles)
            {
                if (null != item._hud)
                    item._hud.HideTip();
            }
        }
    }

    void LateUpdate()
    {
        _hero.localEulerAngles = EMMobaWarChessManager.Instance._render._gameCamera.transform.localEulerAngles;
    }

    public void Show(EMMobaWarChessRole roleData)
    {
        _hero.localPosition = _heroLocalPosition;
        _roleData = roleData;
        _roleData.OnRoundStart = () => { ShowRoundTip(true); };
        _roleData.OnRoundEnd = () => { ShowRoundTip(false); };
        _heroSprite.sprite = roleData._player._mobaPlayerChampionNew._champion._simImage;

        if (roleData._player._side == 0)
        {
            Utility.SetActive(_blueBg, true);
            Utility.SetActive(_redBg, false);
        }
        else
        {
            Utility.SetActive(_blueBg, false);
            Utility.SetActive(_redBg, true);
        }

        _shadow.SetActive(true);
        _skillEffect.SetActive(false);
        ShowRoundTip(false);
    }

    public void Spwan(int x, int y)
    {
        this.x = x;
        this.y = y;
        transform.position = EMMobaWarChessManager.Instance._render._mapRender.GetPosition(x, y) + new Vector3(0, 0.01f, 0f);
    }

    //public void ShowRange(int range)
    //{
    //    EMMobaWarChessManager.Instance._render._mapRender.ShowActionRange(x, y, range, 1);
    //}

    //public void Move(int x, int y)
    //{
    //    EMMobaWarChessManager.Instance._render._mapRender.HideActionRange();

    //    //TODO : Play animation
    //    Spwan(x, y);
    //}

    public void Escape()
    {
        _shadow.SetActive(false);
        _blueSprite.DOFade(0f, 1f);
        _redSprite.DOFade(0f, 1f);
        _heroKuang.DOFade(0, 1f);
        _heroSprite.DOFade(0f, 1f);
    }

    public void Destory()
    {
        _shadow.SetActive(false);
        _blueSprite.DOFade(0f, 0.5f);
        _redSprite.DOFade(0f, 0.5f);
        _heroKuang.DOFade(0, 0.5f);
        _heroSprite.DOFade(0f, 0.5f).OnComplete(delegate 
        {
            //死亡特效
            EMMobaWarChessEffectManager.Instance.ShowEffect(_roleData._player._side == 0 ? "Die_Blue" : "Die_Red", new Vector3(0, 0.5f, 0), transform);
            gameObject.SetActive(false);
        });

        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.Career_Battle_Die, false, 0);
    }

    public float PlayAttack(Position2Int target, bool isSkill = false)
    {
        float effectTime = 0;

        if(isSkill)
        {
            _skillEffect.SetActive(false);
            _skillEffect.SetActive(true);
            effectTime = 0.8f;
        }

        Vector3 dir = new Vector3(target.x - x, 0, target.y - y).normalized / 2;
        dir.y = _heroLocalPosition.y;
        _hero.DOLocalPath(new Vector3[] { dir, _heroLocalPosition }, 0.5f).SetDelay(effectTime);

        return effectTime;
    }
}

