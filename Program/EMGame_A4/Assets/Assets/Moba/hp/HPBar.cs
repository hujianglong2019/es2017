using UnityEngine;
using System.Collections;

public class HPBar : MonoBehaviour {

    public GameObject hp;
    public float _value;
    private Animator _animControl;
    protected Vector3 _localScale;

    void Awake()
    {
        _localScale = hp.transform.localScale;
    }

	void Start () {
        //hp.SetActive(true);
    }
	
	void Update () {
        SetHPBar(_value);
    }

    //--0<= value <= 1
    public void SetHPBar(float value)
    {
        _value = value;

        if (!hp)
        {
            Debug.LogError("---game object hp can't find.");
            return;
        }

        Vector3 newLocalScale = hp.transform.localScale;
        if (_value > 1)
            _value = 1;
        else if (_value < 0)
        {
            _value = 0;
            hp.transform.parent.gameObject.SetActive(false);
        }
        else
        {
            if (hp.transform.parent.gameObject.activeSelf == false)
            {
                hp.transform.parent.gameObject.SetActive(true);
            }
        }
        newLocalScale.x = _value * _localScale.x;
        hp.transform.localScale = newLocalScale;
    }

    //闪红，并放大，忍者受伤时使用
    public void BlinkRed()
    {
        if (_animControl == null)
            _animControl = this.GetComponent<Animator>();

        _animControl.Rebind();
        _animControl.Play("hpbarblink");
    }
}
