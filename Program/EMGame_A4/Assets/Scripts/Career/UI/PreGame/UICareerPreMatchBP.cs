using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class UICareerPreMatchBP : MonoBehaviour
{
    public Button _fullAuto, _customAuto, _hand;
    public Text _desc;
    public UIScrollViewLayoutGroup _banList, _pickList;
    public RectTransform _banGroup, _pickGroup;
    public GameObject _cover;

    void Awake()
    {
        _fullAuto.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnAutoButtonClick);
        _customAuto.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnCustomAutoButtonClick);
        _hand.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnHandButtonClick);
    }

    void OnAutoButtonClick()
    {
        GameManager.Instance._careerGame._bpStep = BPStepType.FullAuto;

        _fullAuto.interactable = false;
        _customAuto.interactable = _hand.interactable = true;

        _desc.text = XL.Game.Language.Language.Instance.GetText("STRINGS.UI.MOBA_BP.FULLAUTOHINT");
        _banGroup.GetComponent<CanvasGroup>().DOFade(0.2F, 0.5F);
        _pickGroup.GetComponent<CanvasGroup>().DOFade(0.2F, 0.5F);
        Utility.SetActive(_cover, true);
    }

    void OnCustomAutoButtonClick()
    {
        GameManager.Instance._careerGame._bpStep = BPStepType.CustomAuto;

        _customAuto.interactable = false;
        _fullAuto.interactable = _hand.interactable = true;

        _desc.text = XL.Game.Language.Language.Instance.GetText("STRINGS.UI.MOBA_BP.CUSTOMAUTOHINT");

        _banGroup.GetComponent<CanvasGroup>().DOFade(1F, 0.5F);
        _pickGroup.GetComponent<CanvasGroup>().DOFade(1F, 0.5F);
        Utility.SetActive(_cover, false);
    }

    void OnHandButtonClick()
    {
        GameManager.Instance._careerGame._bpStep = BPStepType.Hand;

        _hand.interactable = false;
        _fullAuto.interactable = _customAuto.interactable = true;

        _desc.text = XL.Game.Language.Language.Instance.GetText("STRINGS.UI.MOBA_BP.MANUALHINT");

        _banGroup.GetComponent<CanvasGroup>().DOFade(0.2F, 0.5F);
        _pickGroup.GetComponent<CanvasGroup>().DOFade(0.2F, 0.5F);
        Utility.SetActive(_cover, true);
    }

    bool OnBanListUpdate(int index, GameObject item)
    {
        if (index >= 6)
            return false;

        if(index >= GameManager.Instance._careerGame._player._banList.Count)
        {
            item.transform.Find("Icon").gameObject.SetActive(false);
            item.transform.Find("Ban").gameObject.SetActive(true);
        }
        else
        {
            item.transform.Find("Icon").gameObject.SetActive(true);
            item.transform.Find("Ban").gameObject.SetActive(false);

            item.transform.Find("Icon").GetComponent<Image>().sprite = GameManager.Instance._careerGame._championManager.GetChampion(GameManager.Instance._careerGame._player._banList[index])._image;
        }

        return true;
    }

    bool OnPickListUpdate(int index, GameObject item)
    {
        if (index >= 5)
            return false;

        EMCareerRole role;
        if (GameManager.Instance._careerGame._playerTeamMembers[index] == 0)
            role = GameManager.Instance._careerGame._player;
        else
            role = GameManager.Instance._careerGame.GetNPC(GameManager.Instance._careerGame._playerTeamMembers[index]);

        item.GetComponentInChildren<UICareerPreMatchPlayerItem>().Show(role);
        for (int i = 0; i < 6; i++)
        {
            Transform target = item.transform.Find("Pick").GetChild(i);
            if(role._pickList == null || role._pickList.Count <= i)
            {
                target.Find("Icon").gameObject.SetActive(false);
                target.Find("Ban").gameObject.SetActive(true);
            }
            else
            {
                target.Find("Icon").gameObject.SetActive(true);
                target.Find("Ban").gameObject.SetActive(false);

                target.Find("Icon").GetComponent<Image>().sprite = GameManager.Instance._careerGame._championManager.GetChampion(role._pickList[i])._image;
            }
        }

        item.transform.GetChild(2).gameObject.name = index.ToString();

        return true;
    }

    public void Show()
    {
        if (GameManager.Instance._careerGame._bpStep == BPStepType.FullAuto)
        {
            OnAutoButtonClick();
        }
        else if (GameManager.Instance._careerGame._bpStep == BPStepType.CustomAuto)
        {
            OnCustomAutoButtonClick();
        }
        else
        {
            OnHandButtonClick();
        }

        _banList.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnBanListUpdate), 6);
        _pickList.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnPickListUpdate), 5);

        Utility.SetActive(gameObject, true);

        this.GetComponent<CanvasGroup>().alpha = 0F;
        this.GetComponent<CanvasGroup>().DOFade(1, 0.5F);
    }

    public void Hide()
    {
        Utility.SetActive(gameObject, false);
    }

    public void OnBanClick()
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.Career_UI_Click, false, 0);

        UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerHeroSelect, UIManager.CanvasType.top, GameManager.Instance._careerGame._player, UICareerHeroSelectPanel.SelectType.Ban);
    }

    public void OnPickClick(GameObject btn)
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.Career_UI_Click, false, 0);

        int index = int.Parse(btn.name);

        if(GameManager.Instance._careerGame._playerTeamMembers[index] == 0)
            UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerHeroSelect, UIManager.CanvasType.top, GameManager.Instance._careerGame._player, UICareerHeroSelectPanel.SelectType.Pick);
        else
            UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerHeroSelect, UIManager.CanvasType.top, GameManager.Instance._careerGame.GetNPC(GameManager.Instance._careerGame._playerTeamMembers[index]), UICareerHeroSelectPanel.SelectType.Pick);
    }
}
