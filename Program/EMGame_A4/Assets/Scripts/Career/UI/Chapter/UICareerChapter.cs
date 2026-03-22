using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UICareerChapter : UIBase
{
    public UICareerChapterItem _chapter1, _chapter2, _chapter3;

    protected override void Update()
    {
        base.Update();

        if(Input.GetKeyDown(KeyCode.Escape))
        {
            OnBackClick();
        }
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);

#if UNITY_EDITOR
        _chapter1.Show(false, true);
#else

        if(SteamManager.Exists)
        {
            _chapter1.Show(false, SteamManager.Instance.IsCareerDLCOwn());
        }
        else if(WeGameManager.Exists)
        {
            _chapter1.Show(false, WeGameManager.Instance.IsCareerDLCOwn());
        }
        else
        {
            _chapter1.Show(true, false);
        }
#endif

        if(!_chapter1._lock.gameObject.activeSelf)
        {
            if(GameConst.CareerUnlock)
            {
                _chapter1._btnSelect.GetComponent<Button>().interactable = true;
                _chapter1._btnSelect.transform.Find("Warning").gameObject.SetActive(false);
            }
            else
            {
                _chapter1._btnSelect.GetComponent<Button>().interactable = false;
                _chapter1._btnSelect.transform.Find("Warning").gameObject.SetActive(true);
            }
        }

        _chapter2.Show(true, false);
        _chapter3.Show(true, false);
    }

    public void OnSelectClick()
    {
        UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerLoadingGame, UIManager.CanvasType.top, true);
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.Login, UIManager.CanvasType.normal);
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.CareerChapter, UIManager.CanvasType.top);
    }

    public void OnUnlockClick()
    {
        if (SteamManager.Exists)
            SteamManager.Instance.JumpToCareerDLCStore();
        else if (WeGameManager.Exists)
            WeGameManager.Instance.JumpToCareerDLCStore();

        OnBackClick();
    }

    public void OnBackClick()
    {
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.CareerChapter, UIManager.CanvasType.top);
    }

    public void PlayAudioEffect()
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.Career_UI_Click, false, 0);
    }
}
