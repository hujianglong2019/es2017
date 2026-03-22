using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class UICareerNavHero : MonoBehaviour
{
    public GameObject _btnDetail;
    public Button[] _charaterBtns;
    public RectTransform _selectedCharacter;
    public UIScrollViewLayoutGroup _heroes;

    protected EMCharacter _curCharacter = EMCharacter.NONE;
    protected List<uint> _heroData, _currentHeroData;
    protected int _currentIndex;

    void ShowPool()
    {
        _currentHeroData = Utility.Clone(_heroData);

        _currentHeroData.Sort((x, y) => (x.CompareTo(y)));

        if (_curCharacter != EMCharacter.NONE)
        {
            for (int i = _currentHeroData.Count - 1; i >= 0; i--)
            {
                CfgChampionNew cfgHero = GameManager.Instance._careerGame._championManager.GetChampion(_currentHeroData[i]);
                if (null != cfgHero)
                {
                    bool avaliable = false;
                    foreach (var character in cfgHero._role)
                    {
                        if (character._role == _curCharacter)
                        {
                            avaliable = true;
                            break;
                        }
                    }
                    if (!avaliable)
                        _currentHeroData.RemoveAt(i);
                }
                else
                {
                    _currentHeroData.RemoveAt(i);
                }
            }
        }

        _heroes.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnHeroItemUpdate), _currentHeroData.Count);
    }

    bool OnHeroItemUpdate(int index, GameObject item)
    {
        if(index >= _currentHeroData.Count)
            return false;

        item.name = index.ToString();
        item.GetComponent<UICareerChampionItem>().Show(_currentHeroData[index].ToString(), 0);

        return true;
    }

    public void Show()
    {
        _heroData = new List<uint>();
        foreach (var item in GameManager.Instance._careerGame._championManager._Champions)
        {
            _heroData.Add(item.ID);
        }

        for (int i = 0; i < _charaterBtns.Length; i++)
        {
            _charaterBtns[i].interactable = (i != 0);
        }
        _selectedCharacter.anchoredPosition = _charaterBtns[0].GetComponent<RectTransform>().anchoredPosition;

        _curCharacter = EMCharacter.NONE;

        _heroes.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;

        ShowPool();

        Utility.SetActive(gameObject, true);
        _currentIndex = 0;
        this.GetComponent<CanvasGroup>().alpha = 0F;
        this.GetComponent<CanvasGroup>().DOFade(1, 0.5F);
    }

    public void Hide()
    {
        Utility.SetActive(gameObject, false);
    }

    public void OnBtnCharacterClick(GameObject go)
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.Career_UI_HeroTypeClick, false, 0);

        foreach (var btn in _charaterBtns)
        {
            btn.interactable = (btn.name != go.name);
        }

        _selectedCharacter.anchoredPosition = go.GetComponent<RectTransform>().anchoredPosition;

        _curCharacter = (EMCharacter)Enum.Parse(typeof(EMCharacter), go.name);
        ShowPool();
    }

    public void OnHelp()
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.Career_UI_Click, false, 0);
        UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerSkillInfo, UIManager.CanvasType.top);
    }

    //public void OnHeroDetailClick(GameObject go)
    //{
    //    AudioManager.Instance.PlayAudioEffect(AudioNameEnum.Career_UI_HeroClick, false, 0);
    //    int index = int.Parse(go.name);
    //    ShowHeroDetail(index);
    //}

    public void OnHeroPointEnter(GameObject item)
    {
        int index = int.Parse(item.name);
        _heroes.SelectedIndex = index;
    }

    public void OnHeroPointerExit()
    {
        _heroes.SelectedIndex = -1;
    }

    void ShowHeroDetail(int index)
    {
        _currentIndex = index;
        UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerChampion, UIManager.CanvasType.top, _currentHeroData[index]);
    }

    void LateUpdate()
    {
        Utility.SetActive(_btnDetail, _heroes.SelectedIndex >= 0);

        if(Input.GetMouseButtonDown(1) && _heroes.SelectedIndex >= 0 && UIManager.Instance._UIListTop[UIManager.Instance._UIListTop.Count - 1] is UICareerNavigationBar && _btnDetail.activeInHierarchy)
        {
            ShowHeroDetail(_heroes.SelectedIndex);
        }
    }

    void Update()
    {
        if (UIManager.Instance._UIListTop.Count > 0)
        {
            if ((UIManager.Instance._UIListTop[UIManager.Instance._UIListTop.Count - 1] is UICareerChampion))
            {
                if (Input.GetKeyDown(KeyCode.LeftArrow))
                {
                    if (_currentIndex > 0)
                    {
                        _currentIndex--;
                        if (_currentHeroData.Count > _currentIndex)
                        {
                            ShowHeroDetail(_currentIndex);
                        }
                    }
                }
                else if (Input.GetKeyDown(KeyCode.RightArrow))
                {
                    if (_currentIndex < _currentHeroData.Count - 1)
                    {
                        _currentIndex++;
                        if (_currentHeroData.Count > _currentIndex)
                        {
                            ShowHeroDetail(_currentIndex);
                        }
                    }
                }
            }
            else if ((UIManager.Instance._UIListTop[UIManager.Instance._UIListTop.Count - 1] is UICareerNavigationBar))
            {
                if (Input.GetKeyDown(KeyCode.H))
                {
                    OnHelp();
                }
            }
        }
    }
}
