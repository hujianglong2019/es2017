using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;

public class CSPlayerRender : MonoBehaviour  {

    public GameObject _dir;
    public GameObject _bg;
    public GameObject _dead;
    public TextMesh _name;
    public TextMesh _number;
    public SpriteRenderer _numberSprite;
    public Animator _ani;
    public GameObject _shadow;
    public GameObject _light;
    public GameObject _selected;
    public Transform _trajectory;

    public GameObject _shootEffect;

    protected CSPlayer _player;
    protected bool _isInit;

    public int _deadTime = 200;
    public int _currentDeadTime = 0;

    public Vector3 _fromDirect;
    public Vector3 _targetDirect;
    public Vector3 _targetDirectSpeed;

    public void Init(CSPlayer player)
    {
        this._player = player;
        _isInit = true;
        _number.text = player._index.ToString();
        _numberSprite.sprite = ResourceManager.FindSprite("UI/common", (player._index+1).ToString());
        _light.SetActive(true);
        _selected.SetActive(false);

        _shootEffect.SetActive(false);
    }

    public void UISelected(bool value)
    {
        if (value)
            _selected.SetActive(true);
        else _selected.SetActive(false);
    }

    public void TickDirection()
    {
        if (_isInit)
        {
            //角度转换到0-360
            float ang = Vector2.Angle(Vector2.up, _player._direction);
            if (_player._direction.x > 0)
                ang = 360 - Mathf.Abs(ang);

            float currentZ = this._dir.transform.localEulerAngles.z;
            _fromDirect = this._dir.transform.localEulerAngles;

            float targetZ = ang % 360;

            if (targetZ > currentZ && (targetZ - currentZ) > 180)
            {
                _fromDirect = new Vector3(0, 0, currentZ + 360);
            }

            if (targetZ < currentZ && (currentZ - targetZ) > 180)
            {
                ang = targetZ + 360;
            }

            _targetDirect = new Vector3(0, 0, ang);

            Vector3 dis =_targetDirect - _fromDirect;
            if ( CSGameManager.Instance._roundTickTime > 0)
            {
                _targetDirectSpeed = dis / CSGameManager.Instance._roundTickTime * 5;
            }
        }
    }

    void Update()
    {
        if (_isInit)
        {
            if (this._player._playerRoundStat.CurrentHp > 0)
            {
                _bg.SetActive(true);
                _name.gameObject.SetActive(false);
                _name.text = _player.GetPlayerName();
                _number.gameObject.SetActive(false);
                _dead.SetActive(false);
                _currentDeadTime = 0;
                _shadow.SetActive(true);
                _numberSprite.gameObject.SetActive(true);
                int d = 1;


                /*float ang = Vector2.Angle(Vector2.up, _player._direction);
                if (_player._direction.x > 0)
                    ang = -ang;
                this._dir.transform.localEulerAngles = new Vector3(0, 0, ang);*/

                _fromDirect = Vector3.MoveTowards(_fromDirect, _targetDirect, _targetDirectSpeed.magnitude * Time.deltaTime);
                this._dir.transform.localEulerAngles = _fromDirect;


                if (_player.IsCombat())
                {
                    Vector3 s1 = this._player.CurPlayerRender.transform.position;
                    Vector3 s2 = this._player.GetCurrentTarget().CurPlayerRender.transform.position;

                    Vector2 dirc = new Vector2(s2.x - s1.x, s2.y - s1.y);

                    /*float ang = Vector2.Angle(Vector2.up, dirc);

                    if (dirc.y < 0)
                        ang = -ang;

                    this._dir.transform.localEulerAngles = new Vector3(0, 0, ang);*/

                    if (this._player._team._side == CSTeamSide.CT)
                        Debug.DrawLine(this._player.CurPlayerRender.transform.position - new Vector3(0.1f, 0, 0), this._player.GetCurrentTarget().CurPlayerRender.transform.position - new Vector3(0.1f, 0, 0));
                    else
                        Debug.DrawLine(this._player.CurPlayerRender.transform.position, this._player.GetCurrentTarget().CurPlayerRender.transform.position, Color.red);


                    _ani.Play("playerCombat" + d.ToString());
                    _ani.speed = 1.0f;

                    s2.z += 0.2f;
                    _shootEffect.transform.position = s2;
                }
                else
                {
                    d = UnityEngine.Random.Range(1, 3);
                    _ani.Play("playerIdel");

                    Vector3 pos = _player.CurPlayerRender.transform.position;
                    pos.z += 0.2f;
                    _shootEffect.transform.position = pos;
                }
            }
            else
            {
                _bg.SetActive(false);
                _name.gameObject.SetActive(false);
                _number.gameObject.SetActive(false);
                _numberSprite.gameObject.SetActive(false);
                _dead.SetActive(true);
                _shadow.SetActive(false);
                _light.SetActive(false);
#if Unity_5_3
                _ani.Stop();
#endif
                _currentDeadTime++;

                if (_currentDeadTime > _deadTime)
                {
                    _bg.SetActive(false);
                    _dead.SetActive(false);
                }
            }
        }
    }

    public void ShowTrajectory(float dis)
    {
        _trajectory.localScale = new Vector3(dis, 1, 1);
        _trajectory.gameObject.SetActive(false);
        _trajectory.gameObject.SetActive(true);
    }
}
