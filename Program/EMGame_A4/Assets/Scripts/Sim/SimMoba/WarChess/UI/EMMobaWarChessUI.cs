using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

public class EMMobaWarChessUI : MonoBehaviour
{
    public GameObject _blackBg, _deepBlackBg;
    public EMMobaWarChessUIResult _result;

    public RectTransform _progressDebuffer, _progressLine;
    public List<EMMobaWarChessProgressItem> _progressItems;
    public RectTransform _progressEnd;

    public EMMobaWarChessUIPlayerDetail _detailFloating;
    public EMMobaWarChessUIPlayerDetail _detail;
    public EMMobaWarChessUISkillDetail _skillFloating;
    public GameObject _buttonPanel;
    public Button _btnMove;
    public Button _btnAttack;
    public Button _btnWait;
    public Button[] _btnTalents;
    public RectTransform _btnSelect;
    public Button _btnEscape;
    public Button _btnUndo;
    public UIHintCustom _hintEscape;

    public RectTransform _turn;
    public Text _turnText;

    public CanvasGroup _advantage;
    public Text _advantageText;

    public List<EMMobaWarChessPopText> _texts;
    public List<EMMobaWarChessHeroHud> _heroHud;

    private bool _isShow;
    protected EMMobaWarChessRole _role;

    protected RectTransform _selectTarget;

    void Awake()
    {
        _btnMove.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnMoveClick);
        _btnAttack.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnAttackClick);
        _btnWait.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnWaitClick);
        _btnEscape.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnEscapeClick);
        _btnUndo.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnUndoClick);
    }

    void Update()
    {
        _heroHud.Sort((x, y) => y.GetDistanceToCamera().CompareTo(x.GetDistanceToCamera()));
        for (int i = 0; i < _heroHud.Count; i++)
        {
            _heroHud[i].transform.SetAsLastSibling();
        }

        if (null != _selectTarget)
            _btnSelect.anchoredPosition = _selectTarget.anchoredPosition;
    }

    void OnDisable()
    {
        //DOTween.KillAll();
    }

    public void Init(List<EMMobaWarChessRole> roles, EMMobaWarChessTower tower)
    {
        gameObject.SetActive(true);
        _progressDebuffer.anchoredPosition = Vector2.zero;

        float len = EMMobaWarChessManager.MAX_ACTVALUE - EMMobaWarChessManager.MIN_ACTVALUE;
        float width = _progressLine.sizeDelta.x * Mathf.Abs( EMMobaWarChessManager.MIN_ACTVALUE)/ len;
        _progressDebuffer.sizeDelta = new Vector2(width, _progressDebuffer.sizeDelta.y);

        for (int i = 0; i < _progressItems.Count; i++)
        {
            _progressItems[i].gameObject.SetActive(false);
        }

        for (int i = 0; i < _heroHud.Count; i++)
        {
            _heroHud[i].gameObject.SetActive(false);
        }

        for (int i = 0; i < roles.Count; i++)
        {
            if (i >= _progressItems.Count)
            {
                EMMobaWarChessProgressItem item = Instantiate(_progressItems[0]);
                Utility.SetParent(item.transform, _progressItems[0].transform.parent);
                _progressItems.Add(item);
            }

            _progressItems[i].Init(roles[i]);
            _progressItems[i].gameObject.SetActive(true);


            if (i >= _heroHud.Count)
            {
                EMMobaWarChessHeroHud item = Instantiate(_heroHud[0]);
                Utility.SetParent(item.transform, _heroHud[0].transform.parent);
                _heroHud.Add(item);
            }

            _heroHud[i].Init(roles[i]);
            _heroHud[i].gameObject.SetActive(true);
        }

        //Tower
        if (null != tower)
        {
            EMMobaWarChessProgressItem itemTower = Instantiate(_progressItems[0]);
            Utility.SetParent(itemTower.transform, _progressItems[0].transform.parent);
            _progressItems.Add(itemTower);
            itemTower.Init(tower);
            itemTower.SetProgress(1);
            itemTower.gameObject.SetActive(false);
        }

        _isShow = false;
        _buttonPanel.GetComponent<RectTransform>().anchoredPosition = new Vector2(-1200, 0);
        _detail.GetComponent<RectTransform>().anchoredPosition = new Vector2(-1380, -337);

        //Utility.SetActive(_btnEscape.gameObject, false);
        Utility.SetActive(_turn.gameObject, false);

        if(!EMMobaWarChessManager.Instance.QuickPass && EMMobaWarChessManager.Instance.MobaEvent._type == MobaEventController.EventType.Combat)
        {
            Utility.SetActive(_advantage.gameObject, true);
            if(EMMobaWarChessManager.Instance.isInferiority)
            {
                _advantageText.ShowText("<color=#FF1C57>" + XL.Game.Language.Language.Instance.GetText("STRINGS.UI.CAREERUI.BATTLE.COMBAT_IN" + EMMobaWarChessManager.Instance.state) + "</color>");
                _advantageText.color = new Color(1, 28f/255, 97f/255);
            }
            else
            {
                _advantageText.ShowText("<color=#FFE21C>" + XL.Game.Language.Language.Instance.GetText("STRINGS.UI.CAREERUI.BATTLE.COMBAT_" + EMMobaWarChessManager.Instance.state) + "</color>");
                _advantageText.color = new Color(1, 226f/255, 28f/255);
            }
            _advantage.alpha = 1;
            _advantage.DOFade(0, 2).SetDelay(2).OnComplete(() => { Utility.SetActive(_advantage.gameObject, false); });
        }
        else
        {
            Utility.SetActive(_advantage.gameObject, false);
        }

        //HideDetailWindow();
        _detailFloating._rectTransform.anchoredPosition = new Vector2(1380, -337);
        HideSkillWindow();

        _result.Hide();
    }

    public void ShowResult()
    {
        EMMobaWarChessManager.Instance.UIPause = true;
        _result.Show();
        EMMobaWarChessManager.Instance._render.ShowBlurEffect(true);
        gameObject.SetActive(false);
    }

    public void ShowOperate(EMMobaWarChessRole role)
    {
        _role = role;
        ShowOperate();
    }

    public void ShowOperate()
    {
        ShowTurn(_role);
        //if(MobaGame.Exists)
        _detail.Show(_role._player);

        _btnUndo.interactable = false;
        foreach (var image in _btnUndo.GetComponentsInChildren<Image>())
        {
            image.color = new Color(1, 1, 1, 0.2f);
        }

        _detail.GetComponent<RectTransform>().anchoredPosition = new Vector2(-1380, -337);
        _detail.GetComponent<RectTransform>().DOAnchorPosX(-703, 0.5f);

        if (_role.IsAuto)
        {
            return;
        }
           
        if (_isShow)
            return;

        //可撤退
        int escapeValue = EMMobaWarChessManager.Instance.CanEscape(_role._player._side);
        if (escapeValue == 0)
        {
            _btnEscape.interactable = true;
            foreach(var image in _btnEscape.GetComponentsInChildren<Image>())
            {
                image.color = new Color(1, 1, 1, 204f / 255);
            }

            _hintEscape._content = "STRINGS.UI.CAREERUI.BATTLE.RETREAT";
        }
        else
        {
            _btnEscape.interactable = false;
            foreach (var image in _btnEscape.GetComponentsInChildren<Image>())
            {
                image.color = new Color(1, 1, 1, 0.2f);
            }

            switch(escapeValue)
            {
                case 1:
                    _hintEscape._content = "STRINGS.UI.CAREERUI.BATTLE.ESCAPE_DESC_COMBAT";
                    break;
                case 2:
                    _hintEscape._content = "STRINGS.UI.CAREERUI.BATTLE.ESCAPE_DESC_ATTACK";
                    break;
                case 3:
                    _hintEscape._content = "STRINGS.UI.CAREERUI.BATTLE.ESCAPE_DESC_TIME";
                    break;
            }
        }

        _isShow = true;

        _buttonPanel.GetComponent<RectTransform>().anchoredPosition = new Vector2(-1200, 0);
        Tweener tweener =  _buttonPanel.GetComponent<RectTransform>().DOAnchorPosX(0, 0.5f);

        SetTalentButton(_btnAttack, _role._player._mobaPlayerChampionNew._skillAttack);
        CfgCareerTalent cfgEffect = EMMobaWarChessManager.Instance.GetCfgTalent(_role._player._mobaPlayerChampionNew._skillEffectID);
        if (null != cfgEffect && null != cfgEffect._effects.Find((n) => (n._type == CfgCareerTalent.TalentEffectType.Burst_InSim)) && _role.IsBurst)
        {
            _btnAttack.transform.Find("Mark").gameObject.SetActive(true);
        }
        else
        {
            Utility.SetActive(_btnAttack.transform.Find("Mark").gameObject, false);
        }

        for (int i=0;i< _role._player._talents.Count;i++)
        {
            if(i< _btnTalents.Length)
                SetTalentButton(_btnTalents[i], _role._player._talents[i]);
        }

        int talentCount = EMCareerRole.HERO_TALENT_LIMIT[_role._player._mobaPlayerChampionNew._skillStarLevel];

        for (int i = _role._player._talents.Count; i < talentCount; i++)
        {
            SetTalentButton(_btnTalents[i], 0);
        }
        for (int i = talentCount; i < _btnTalents.Length; i++)
        {
            Utility.SetActive(_btnTalents[i].gameObject, false);
        }

        if(_role.LockMove)
        {
            _btnMove.interactable = false;
            Utility.SetActive(_btnMove.transform.Find("Lock").gameObject, true);
        }
        else
        {
            _btnMove.interactable = true;
            Utility.SetActive(_btnMove.transform.Find("Lock").gameObject, false);
        }

        if (_role.LockAttack)
        {
            _btnAttack.interactable = false;
            Utility.SetActive(_btnAttack.transform.Find("Lock").gameObject, true);
        }
        else
        {
            _btnAttack.interactable = true;
            Utility.SetActive(_btnAttack.transform.Find("Lock").gameObject, false);
        }

        if (_role.LockSkill)
        {
            _btnTalents[0].interactable = false;
            Utility.SetActive(_btnTalents[0].transform.Find("Lock").gameObject, true);
        }
        else
        {
            //_btnTalents[0].interactable = true;
            Utility.SetActive(_btnTalents[0].transform.Find("Lock").gameObject, false);
        }

        if (!_role.LockMove)
            OnMoveClick();
        else if (!_role.LockAttack)
            OnAttackClick();
    }

    CfgCareerTalent SetTalentButton(Button btn,uint skillID)
    {
        Transform Text_None = btn.transform.Find("Text_None");
        Transform Text_NAME = btn.transform.Find("Text_NAME");
        Transform Text_SP = btn.transform.Find("Text_SP");
        Transform icon = btn.transform.Find("icon");
        Transform Red = btn.transform.Find("Red");

        CfgCareerTalent cfgTalent = EMMobaWarChessManager.Instance.GetCfgTalent(skillID);
        if (null == cfgTalent)
        {
            Utility.SetActive(Text_None.gameObject,true);
            Utility.SetActive(Text_NAME.gameObject, false);
            Utility.SetActive(Text_SP.gameObject, false);
            Utility.SetActive(icon.gameObject, false);
            Utility.SetActive(Red.gameObject, false);
            btn.interactable = false;
        }
        else
        {
            Utility.SetActive(Text_None.gameObject, false);
            Utility.SetActive(Text_NAME.gameObject, true);
            Utility.SetActive(Text_SP.gameObject, true);
            Utility.SetActive(icon.gameObject, true);

            if (_role != null)
            {
                if (cfgTalent._cost <= _role._player._spirit)
                {
                    btn.interactable = true;
                    Text_SP.GetComponent<Text>().color = new Color(1, 207f / 255, 57f / 255);
                }
                else
                {
                    btn.interactable = false;
                    Text_SP.GetComponent<Text>().color = Color.red;
                }
            }
            else
            {
                btn.interactable = true;
                Text_SP.GetComponent<Text>().color = new Color(1, 207f / 255, 57f / 255);
            }

            Text_NAME.GetComponent<Text>().text = XL.Game.Language.Language.Instance.GetText(cfgTalent._name);
            Text_SP.GetComponent<Text>().text = cfgTalent._cost == 0 ? "" : cfgTalent._cost.ToString();
            icon.GetComponent<Image>().sprite = cfgTalent._imageIcon;
        }

        btn.name = skillID.ToString();

        Utility.SetActive(btn.gameObject, true);

        return cfgTalent;
    }

    public void HideOperate()
    {
        Utility.SetActive(_turn.gameObject, false);

         _btnEscape.interactable = false;

        //_buttonPanel.GetComponent<RectTransform>().anchoredPosition = new Vector2(264, -492);
        Tweener tweener = _buttonPanel.GetComponent<RectTransform>().DOAnchorPosX(-1200, 0.5f);
        tweener.SetEase(Ease.Linear);

        //_detail.GetComponent<RectTransform>().anchoredPosition = new Vector2(-701, -337);
        tweener = _detail.GetComponent<RectTransform>().DOAnchorPosX(-1380, 0.5f);
        tweener.SetEase(Ease.Linear);

        _isShow = false;
        EMMobaWarChessManager.Instance._pause = true;
        tweener.OnComplete(delegate { EMMobaWarChessManager.Instance._pause = false; });
    }

    public void RefreshPlayerDeatil()
    {
        _detail.Refresh();
        _detailFloating.Refresh();
    }

    public void ShowDetailWindow(EMMobaWarChessRole role, Vector3 position)
    {
        //_detailFloating.GetComponent<RectTransform>().anchoredPosition = position;
        _detailFloating.Show(role._player);
        _detailFloating._rectTransform.DOAnchorPosX(703, 0.5f);
        StopCoroutine("ToHideDetailWindow");
    }

    public void HideDetailWindow()
    {
        //Utility.SetActive(_detailFloating.gameObject, false);
        StopCoroutine("ToHideDetailWindow");
        StartCoroutine("ToHideDetailWindow");
    }

    IEnumerator ToHideDetailWindow()
    {
        yield return new WaitForSeconds(3F);
        _detailFloating._rectTransform.DOAnchorPosX(1380, 0.5f);
    }

    void OnMoveClick()
    {
        _selectTarget = _btnMove.GetComponent<RectTransform>();
        EMMobaWarChessManager.Instance.ShowMove(EMMobaWarChessManager.Instance._currentPlayer._moveStep);
    }

    public void OnAttackClick()
    {
        _selectTarget = _btnAttack.GetComponent<RectTransform>();
        EMMobaWarChessManager.Instance.ShowSkill(0); 
    }

    public void OnSkillClick(GameObject button)
    {
        uint skill = uint.Parse(button.name);
        if (skill <= 0)
            return;

        _selectTarget = button.GetComponent<RectTransform>();
        EMMobaWarChessManager.Instance.ShowSkill(skill);
    }

    void OnWaitClick()
    {
        EMMobaWarChessManager.Instance._render._mapRender.HideActionRange();
        //if(EMMobaWarChessManager.Instance._debugMode)
            EMMobaWarChessManager.Instance.EndRound();
        //else
        //    UIManager.Instance.Command(UIOperation.Show, UIModelName.Dialog, UIManager.CanvasType.moba_warchess, "", "STRINGS.UI.CAREERUI.BATTLE.CONFIRM_TO_FINISH_TURN", UIDialogBtnStat.ok_cancel, new UIDialog.UIDialogCallBack(OnWaitDialog));
    }

    void OnWaitDialog(UIDialogBtnStat stat)
    {
        if (stat == UIDialogBtnStat.ok)
        {
            EMMobaWarChessManager.Instance.EndRound();
        }
        else
        {
            OnMoveClick();
        }
    }

    void OnEscapeClick()
    {
        EMMobaWarChessManager.Instance.EscapeFromBattle();
    }

    void OnUndoClick()
    {
        if(null != EMMobaWarChessManager.Instance._currentPlayer)
        {
            EMMobaWarChessManager.Instance._currentPlayer.ResetPosition();
            OnMoveClick();
            _btnUndo.interactable = false;
            foreach (var image in _btnUndo.GetComponentsInChildren<Image>())
            {
                image.color = new Color(1, 1, 1, 0.2f);
            }
        }
    }

    public void ActiveUndo()
    {
        _btnUndo.interactable = true;
        foreach (var image in _btnUndo.GetComponentsInChildren<Image>())
        {
            image.color = new Color(1, 1, 1, 204f / 255);
        }
    }

    public void PopText(string str,float time, Vector3 worldPosition)
    {
        EMMobaWarChessPopText text = null;

        int index = 0;

        foreach (var t in _texts)
        {
            if (!t.gameObject.activeSelf)
            {
                if (null == text)
                {
                    text = t;
                }
            }
            else
            {
                if(t.WorldPosition == worldPosition)
                    index++;
            }
        }

        if(text == null)
        {
            text = GameObject.Instantiate(_texts[0]);
            text.transform.SetParent(_texts[0].transform.parent);
            text.transform.localPosition = Vector3.zero;
            text.transform.localScale = Vector3.one;
            text.gameObject.name = _texts.Count.ToString();
            text.Reset();
            _texts.Add(text);
        }

        text.gameObject.SetActive(true);
        text.Show(str, worldPosition,time, index);
    }

    void ShowTurn(EMMobaWarChessRole role)
    {
        //Debug.Log("ShowTurn");

        Utility.SetActive(_turn.gameObject, true);
        if(role._player._side == 1)
            _turnText.ShowText("STRINGS.UI.CAREERUI.BATTLE.TURN_OPPONENT");
        else if(role.IsPlayer)
            _turnText.ShowText("STRINGS.UI.CAREERUI.BATTLE.TURN_PLAYER");
        else
        {
            _turnText.ShowText("STRINGS.UI.CAREERUI.BATTLE.TURN_TEAMMATE");
        }

        _turn.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -216);
        _turn.GetComponent<RectTransform>().localScale = Vector3.zero;

        Tweener tweener = _turn.GetComponent<RectTransform>().DOScale(1, 0.5F);
        tweener.SetEase(Ease.OutBounce);
        tweener.OnComplete(delegate {

            Tweener tweener1 = _turn.GetComponent<RectTransform>().DOScale(0.8F, 0.5F);
            tweener1.SetEase(Ease.Linear);

            Tweener tweener2 = _turn.GetComponent<RectTransform>().DOAnchorPosY(-395, 0.5F);
            tweener2.SetEase(Ease.Linear);

        });
    }

    public void ShowCurrentPlayerDetail()
    {
        if (null != _role)
            ShowPlayerDetail(_role);
    }

    public void ShowPlayerDetail(EMMobaWarChessRole role)
    {
        if (null != role)
        {
            int teamIndex = role._player._side;
            List<int> ids = new List<int>();
            List<int> idsOppent = new List<int>();
            //MobaEvent mobaEvent = EMMobaWarChessManager.Instance.MobaEvent;
            //if (null != mobaEvent && mobaEvent._state == MobaEvent.State.Ready)
            {
                foreach (var r in EMMobaWarChessManager.Instance._roles)
                {
                    if (r._player._side == teamIndex)
                        ids.Add(r._player._teamMember._data.id);
                    else
                        idsOppent.Add(r._player._teamMember._data.id);
                }

                UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerTeamMember, UIManager.CanvasType.moba_warchess_top, role._player._teamMember._data.id, ids,idsOppent, true,null);
                (UIManager.Instance.GetUI(UIModelName.CareerTeamMember, UIManager.CanvasType.moba_warchess_top) as UICareerTeamMember).OnChangeToHeroClick();
                EMMobaWarChessManager.Instance._render.ShowBlurEffect(true);
                EMMobaWarChessManager.Instance.UIPause = true;
            }
        }
    }

    public void ShowAllDetail()
    {
        int teamIndex = 0;
        List<int> ids = new List<int>();
        List<int> idsOppent = new List<int>();
        //MobaEvent mobaEvent = EMMobaWarChessManager.Instance.MobaEvent;
        //if (null != mobaEvent && mobaEvent._state == MobaEvent.State.Ready)
        {
            foreach (var r in EMMobaWarChessManager.Instance._roles)
            {
                if (r._player._side == teamIndex)
                    ids.Add(r._player._teamMember._data.id);
                else
                    idsOppent.Add(r._player._teamMember._data.id);
            }

            UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerTeamMember, UIManager.CanvasType.moba_warchess_top, ids[0], ids, idsOppent, true, null);
            (UIManager.Instance.GetUI(UIModelName.CareerTeamMember, UIManager.CanvasType.moba_warchess_top) as UICareerTeamMember).OnChangeToHeroClick();
            EMMobaWarChessManager.Instance._render.ShowBlurEffect(true);
            EMMobaWarChessManager.Instance.UIPause = true;
        }
    }

    public void ShowSkillWindow(Button target)
    {
        if (null == _role)
            return;

        _skillFloating.Show(target.GetComponent<RectTransform>(), _role);
    }

    public void HideSkillWindow()
    {
        _skillFloating.gameObject.SetActive(false);
    }

    public void ShowBlackBg(bool show)
    {
        Utility.SetActive(_blackBg, show);
    }
}
