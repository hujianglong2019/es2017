using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;

public class UIFpsMapTacticEditorMapPlayerRender : MonoBehaviour
{
    public GameObject _dir;
    public Text _number;

    protected Vector3 _fromDirect;
    protected Vector3 _targetDirect;
    protected Vector3 _targetDirectSpeed;
    protected UIFpsMapTacticEditorMapPlayer _player;
    protected bool _isInit;

    public void Init(UIFpsMapTacticEditorMapPlayer player)
    {
        this._player = player;
        _number.text = (player._playerIndex+1).ToString();
        _isInit = true;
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

            Vector3 dis = _targetDirect - _fromDirect;
            if (UIFpsMapTacticEditorMap._roundTickTime > 0)
            {
                _targetDirectSpeed = dis / (UIFpsMapTacticEditorMap._roundTickTime / UIFpsMapTacticEditorMap._roundTickSpeed) * 5;
            }
        }
    }

    void Update()
    {
        if (_isInit)
        {
            _fromDirect = Vector3.MoveTowards(_fromDirect, _targetDirect, _targetDirectSpeed.magnitude * Time.deltaTime);
            this._dir.transform.localEulerAngles = _fromDirect;
        }
    }
}
