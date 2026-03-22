using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class UIBlack : MonoBehaviour
{
    public float _a;
    public float _speed;
    private Image _img;

    void Awake()
    {
        _img = GetComponent<Image>();
    }

    void OnEnable()
    {
        _img.color = Color.clear;
    }

    void Update()
    {
        _img.color = Color.Lerp(_img.color, new Color(0, 0, 0, _a), Time.deltaTime* _speed);
    }
         
}
