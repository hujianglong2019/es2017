using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class UICareerStartMatchTactic : MonoBehaviour
{
    public UIMobaTacticSetting _setting;

    protected bool _inited;

    public void Reset()
    {
        _inited = false;
    }

    void Init()
    {
        _inited = true;
    }

    public void Show()
    {
        if (!_inited)
        {
            Init();
        }

        Utility.SetActive(gameObject, true);
        _setting.Show(GameManager.Instance.GetTeam(0));

        this.GetComponent<CanvasGroup>().alpha = 0F;
        this.GetComponent<CanvasGroup>().DOFade(1, 0.5F);
    }

    public void Hide()
    {

        Utility.SetActive(gameObject, false);
    }

    public void PlayClickSound()
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.Career_UI_Click, false, 0);
    }
}
