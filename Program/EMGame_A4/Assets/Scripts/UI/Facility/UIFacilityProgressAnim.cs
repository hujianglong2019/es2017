using UnityEngine;
using System.Collections;

public class UIFacilityProgressAnim : MonoBehaviour {

    public float _speed = 10;
    public Vector2 _endPos;
    public Vector2 _resetPos;

    private RectTransform _rect;

	void Awake()
    {
        _rect = GetComponent<RectTransform>();
    }

    public void MyReset()
    {
        _rect.anchoredPosition = _resetPos;
    }

    void Update()
    {
        _rect.anchoredPosition += Vector2.right * _speed * Time.deltaTime;
        if(_rect.anchoredPosition.x >= _endPos.x)
        {
            MyReset();
        }
    }
}
