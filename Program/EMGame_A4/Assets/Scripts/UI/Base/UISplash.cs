using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using System.Collections;
 
public class UISplash : UIBase
{
    public Image _splash;
    protected Animator _animatior;
    public UnityAction OnAnimationEnd;

    protected override void Awake()
    {
        _animatior = _splash.GetComponent<Animator>();
    }

    void Start()
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.craftsman, false, 1f);
    }

    protected override void Update()
    {
        if(_animatior.GetCurrentAnimatorStateInfo(0).normalizedTime >=1)
        {
            this.gameObject.SetActive(false);

            if (OnAnimationEnd != null)
                OnAnimationEnd();
        }
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        OnAnimationEnd = argument[0] as UnityAction;
    }

}
