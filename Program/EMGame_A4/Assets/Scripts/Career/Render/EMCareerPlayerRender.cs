using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Spine.Unity;

public class EMCareerPlayerRender : MonoBehaviour
{
    public enum MoveType
    {
        Keyborad,
        Mouse,
    }

    public SkeletonAnimation _animation;
    public float _scale = 0.25f;
    public float _normalSpeed = 2.5F;
    public float _moveSpeed = 1;

    protected MoveType _moveType = MoveType.Keyborad;
    protected Vector3 _joystickDirection;
    protected Vector3 _mouseTargetPos;
    protected Vector3 _mouseDirection;
    protected float _mouseMoveTime;

    protected bool _stop;

    void Start()
    {
        //TODO load animation
        _animation.skeletonDataAsset = Resources.Load<SkeletonDataAsset>("Animation/Spine/Player/Player");
        _animation.Initialize(true);

        transform.localScale = new Vector3(_scale, _scale, 1);

    }

    void Update ()
    {
        if(_stop)
            return;

        ProceedInput();
        Move();
    }

    void Move()
    {
        if (_stop)
            return;

        //Vector3 pos = transform.position;
        //if (Mathf.Abs(pos.x - _targetPos.x) < 0.1f) pos.x = _targetPos.x;
        //if (Mathf.Abs(pos.y - _targetPos.y) < 0.1f) pos.y = _targetPos.y;
        //if(pos.x != _targetPos.x || pos.y != _targetPos.y)
        //{
        //    Vector3 dir = (_targetPos - pos).normalized;
        //    pos += dir * _moveSpeed * Time.deltaTime;
        //}

        Vector3 lastPos = transform.position;

        if(_moveType == MoveType.Keyborad)
            transform.position += _joystickDirection * _moveSpeed * Time.deltaTime;
        else
        {
            if (_mouseMoveTime > 0)
            {
                transform.position += _mouseDirection * _moveSpeed * Time.deltaTime;
                _mouseMoveTime -= Time.deltaTime;
                if(_mouseMoveTime <= 0)
                {
                    transform.position = _mouseTargetPos;
                }
            }
        }

        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x, GameManager.Instance._careerGame.CurrentScene._rangeLeft, GameManager.Instance._careerGame.CurrentScene._rangeRight);
        pos.y = Mathf.Clamp(pos.y, GameManager.Instance._careerGame.CurrentScene._rangeBottom, GameManager.Instance._careerGame.CurrentScene._rangeTop);
        if(lastPos == pos)
            PlayAnimation("待机呼吸");

        if (_moveType == MoveType.Keyborad)
            transform.position = Vector3.Lerp(lastPos, pos, 0.8f);
        else
            transform.position = pos;
    }

    void ProceedInput()
    {
        if (_stop)
            return;

        _joystickDirection = new Vector3(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"), 0);

        if (Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.D))
        {
            transform.localScale = new Vector3(_joystickDirection.x < 0 ? -_scale : _scale, _scale, 1);
            _moveType = MoveType.Keyborad;
            PlayAnimation("小跑3",true,_moveSpeed/_normalSpeed);
            return;
        }

        if (Input.GetMouseButtonDown(0))
        {
            //检查是否点击互动ui
            if (!UIManager.Instance.CheckGuiRaycastObjects(UIManager.CanvasType.normal))
            {
                _moveType = MoveType.Mouse;
                _mouseTargetPos = EMCareerGameRender.Instance._camera.ScreenToWorldPoint(Input.mousePosition);
                _mouseTargetPos.z = 0;
                //_mouseTargetPos.x = Mathf.Clamp(_mouseTargetPos.x, GameManager.Instance._careerGame._currentScene._rangeLeft, GameManager.Instance._careerGame._currentScene._rangeRight);
                //_mouseTargetPos.y = Mathf.Clamp(_mouseTargetPos.y, GameManager.Instance._careerGame._currentScene._rangeBottom, GameManager.Instance._careerGame._currentScene._rangeTop);
                _mouseDirection = (_mouseTargetPos - transform.position).normalized;

                _mouseMoveTime = (_mouseTargetPos - transform.position).magnitude / _moveSpeed;

                transform.localScale = new Vector3(_mouseDirection.x < 0 ? -_scale : _scale, _scale, 1);

                PlayAnimation("小跑3");
            }
        }

        if(Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return))
        {
            Interact();
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        EMCareerNPCRenderCollider npc = other.gameObject.GetComponent<EMCareerNPCRenderCollider>();
        if(null != npc)
        {
            EMCareerGameRender.Instance._nearestNPC = npc._render;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        EMCareerNPCRenderCollider npc = other.gameObject.GetComponent<EMCareerNPCRenderCollider>();
        if (null != npc)
        {
            EMCareerGameRender.Instance._nearestNPC = null;
        }
    }

    void PlayAnimation(string animName, bool loop = true,float speed = 1)
    {
        if (_animation == null || _animation.state == null)
            return;

        Spine.TrackEntry entry = _animation.state.GetCurrent(0);
        if (entry == null || entry.animation.Name != animName)
        {
            _animation.state.SetAnimation(0, animName, loop);
            _animation.state.TimeScale = speed;
        }
    }

    public void SetPosition(Vector3 position)
    {
        transform.position = position;

        _mouseTargetPos = position;
        _mouseMoveTime = 0;
    }

    public void StopMove()
    {
        SetPosition(transform.position);
        PlayAnimation("待机呼吸");
        _stop = true;
    }

    public void ResumeMove()
    {
        _stop = false;
    }

    public void Interact()
    {
        if (null != EMCareerGameRender.Instance._nearestNPC)
        {
            EMCareerGameRender.Instance._nearestNPC.OnInteract();
        }
    }
}
