using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EMMobaWarChessBorder : MonoBehaviour
{
    public Vector3 _offset = new Vector3(-0.5f, 0.51f, -0.5f);
    public SpriteRenderer _lineLeft, _lineRight, _lineTop, _lineBot;
	
    public void Show()
    {
        Vector3 startPosition = EMMobaWarChessManager.Instance._render._mapRender._grounds[0, 0].transform.position;
        float width = EMMobaWarChessManager.Instance._map._width;
        float height = EMMobaWarChessManager.Instance._map._height;

        //Left
        _lineLeft.transform.position = startPosition + new Vector3(0, 0, height / 2) + _offset;
        _lineLeft.size = new Vector2(height, 0.05f);
        _lineLeft.transform.GetChild(0).GetComponent<SpriteRenderer>().size = new Vector2(1, height);

        //Right
        _lineRight.transform.position = startPosition + new Vector3(width, 0, height / 2) + _offset;
        _lineRight.size = new Vector2(height, 0.05f);
        _lineRight.transform.GetChild(0).GetComponent<SpriteRenderer>().size = new Vector2(1, height);

        //Top
        _lineTop.transform.position = startPosition + new Vector3(width / 2, 0, height) + _offset;
        _lineTop.size = new Vector2(width + 0.05f, 0.05f);
        _lineTop.transform.GetChild(0).GetComponent<SpriteRenderer>().size = new Vector2(1, width);

        //Bot
        _lineBot.transform.position = startPosition + new Vector3(width / 2, 0, 0) + _offset;
        _lineBot.size = new Vector2(width + 0.05f, 0.05f);
        _lineBot.transform.GetChild(0).GetComponent<SpriteRenderer>().size = new Vector2(1, width);
    }
}
