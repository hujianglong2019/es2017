using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;

public class UICareerLoadingMatch : UICareerBase
{
    public UIClubIcon _clubBlue, _clubRed;
    public Text _tip;
    public RectTransform _loadingIcon;

    private EMMatch matchData;

    protected override void Awake()
    {
        base.Awake();
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);
        matchData = null;
        if (argument.Length>0)
        {
            if (argument[0] is EMMatch)
                matchData = argument[0] as EMMatch;
        }

        this.GetComponent<CanvasGroup>().alpha = 0F;
        this.GetComponent<CanvasGroup>().DOFade(1, 0.5F);
        _clubBlue.ShowIcon(matchData.Team1.GetClub());
        _clubRed.ShowIcon(matchData.Team2.GetClub());

        _tip.ShowText("STRINGS.CONFIG.MOBA_TIP_CAREER.TIPS" + UnityEngine.Random.Range(1, 11));
        StartCoroutine("Loading");
    }

    protected override void Update()
    {
        base.Update();
        _loadingIcon.Rotate(new Vector3(0, 0, 1), -10f);
    }

    IEnumerator Loading()
    {
        yield return new WaitForSeconds(3f);

        SceneManager.LoadScene("SimMOBANew", LoadSceneMode.Additive);
        yield return new WaitForSeconds(0.01f);

        BtnClose();
        MobaGame.Instance.StartGame_Normal(GameManager.Instance.GetCurrentMatch());
        UIManager.Instance.ClearAllUI();
        UIManager.Instance._eventSystem.gameObject.SetActive(false);

        UIManager.Instance.ResetCareerSkillWindow();
    }

    protected override void ShowBottomBar()
    {
    }

    protected override void ShowExtroBottomButtons()
    {
    }

    void OnDisable()
    {
        BtnClose();
    }

    public void BtnClose()
    {
        UIManager.Instance.Command(UIOperation.Hide, this._modleName, this._canvasType);
    }

}
