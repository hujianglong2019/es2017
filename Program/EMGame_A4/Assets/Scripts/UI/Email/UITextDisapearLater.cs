using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class UITextDisapearLater : MonoBehaviour
{
    class DisappearItem
    {
        public string _content;
        public bool _isPositive;
        public DisappearItem(string content, bool isPositive)
        {
            _content = content;
            _isPositive = isPositive;
        }
    }

    public Color UpColor = Color.red;
    public Color DownColor = Color.green;
    private Color OriginalColor = Color.white;
    public float _reshowTime = 1f;

    private List<GameObject> fly = new List<GameObject>();
    private List<DisappearItem> _disappearItems = new List<DisappearItem>();
    private float _timer = 0;

    void Awake()
    {
        fly.Add(transform.GetChild(0).gameObject);
        for (int i = 0; i < 5; i++)
        {
            fly.Add(Instantiate(fly[0]) as GameObject);
            fly[i + 1].transform.SetParent(transform);
            fly[i + 1].transform.localScale = new Vector3(1,1,1);
            fly[i + 1].transform.localPosition = fly[0].transform.localPosition;
            fly[i + 1].name = fly[0].name + i.ToString();
        }
    }

    void Update()
    {
        if (_disappearItems.Count <= 0) return;

        _timer += Time.deltaTime;
        if(_timer >= _reshowTime)
        {
            ShowText(_disappearItems[0]);
            _disappearItems.RemoveAt(0);
            _timer = 0;
        }
    }

    public void ShowText(string Value,bool isPositive)
    {
        _disappearItems.Add(new DisappearItem(Value, isPositive));
    }

    private void ShowText(DisappearItem item)
    {
        GameObject free = whoIsFree();
        Text text = free.GetComponent<Text>();
        text.text = item._content.ToString();

        MyTween[] _tween = free.GetComponents<MyTween>();

        if (item._isPositive)
        {
            text.color = new Color(UpColor.r, UpColor.g, UpColor.b, 1);
            for (int i = 0; i < _tween.Length; i++)
            {
                _tween[i]._color = UpColor;
            }
        }
        else
        {
            text.color = new Color(DownColor.r, DownColor.g, DownColor.b, 1);
            for (int i = 0; i < _tween.Length; i++)
            {
                _tween[i]._color = DownColor;
            }
        }

        free.SetActive(true);
    }

    int a = 0;
    GameObject whoIsFree()
    {
        for (int i = 0; i < fly.Count; i++)
        {
            if (!fly[i].activeSelf)
                return fly[i];
        }
        a++;
        GameObject newFly = Instantiate(fly[0]) as GameObject;
        newFly.transform.SetParent(transform);
        newFly.transform.localScale = new Vector3(1, 1, 1);
        newFly.transform.localPosition = fly[0].transform.localPosition;
        newFly.GetComponent<Text>().color = OriginalColor;
        newFly.name = "newfly" + fly[0].name + a.ToString();
        iTween.Stop(newFly);
        fly.Add(newFly);
        return newFly;
    }
}
