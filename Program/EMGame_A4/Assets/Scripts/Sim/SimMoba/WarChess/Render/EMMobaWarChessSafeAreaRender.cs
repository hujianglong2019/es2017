using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EMMobaWarChessSafeAreaRender : MonoBehaviour
{
    public SpriteRenderer _sprite;

    protected int _number;

    public void Show()
    {
        if (EMMobaWarChessManager.Instance.MobaEvent._type == MobaEventController.EventType.Combat)
        {
            gameObject.SetActive(false);
        }
        else
        {
            _sprite.size = new Vector2(2, EMMobaWarChessManager.Instance._render._mapRender._mapHeight);

            Position2Float position = new Position2Float(0, EMMobaWarChessManager.Instance._render._mapRender._mapHeight / 2f - 0.5f);
            if (EMMobaWarChessManager.Instance.MobaEvent._team == 1)
            {
                position.x = 0.5f;
                _number = 1;
            }
            else
            {
                position.x = EMMobaWarChessManager.Instance._render._mapRender._mapWidth - 1.5f;
                _number = -1;
            }

            transform.localPosition = new Vector3(position.x, 0.01f, position.y);
            gameObject.SetActive(true);
        }

    }

    void Update()
    {
        //transform.localEulerAngles = new Vector3(270, EMMobaWarChessManager.Instance._render._gameCamera.transform.localRotation.y * _number >= 0 ? 0 : 180, 0);
    }
}
