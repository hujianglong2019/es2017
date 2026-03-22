using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using System.Collections;
 
public class UIStartGame : UIBase {

    public Animator _steamAnimatior;
    public Animator _weGameAnimator;
    private Animator _animator;
    public UnityAction OnAnimationEnd;

    void Start()
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.gamelogo, false, 1f);
        if (GameManager.Instance._isSteam)
        {
            _animator = _steamAnimatior;
            _steamAnimatior.gameObject.SetActive(true);
        } else
        {
            _animator = _weGameAnimator;
            _weGameAnimator.gameObject.transform.parent.gameObject.SetActive(true);
        }
    }

    protected override void Update()
    {
        if(_animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
        {
            gameObject.SetActive(false);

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
