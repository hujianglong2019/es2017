using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using XL.Game.Language;

public class UIContractPlayerShow : UIBase
{ 
    protected UICenter _center;

    public UITeamMemberHead _head;
    public Text _value;
    public Text _salary;

    //contract
    public UIClubIcon _club;
    public UITeamMemberHead _player;
    public Dropdown _offerSalary;
    public Dropdown _offerYears;
    public Dropdown _offerPenalty;

    public Button _btnOffer;
    public Button _btnCancel;

    protected EMTeamMember _member;
    protected ContractPlayerData _playerContractData;

    protected override void Awake()
    {
        base.Awake();

        _center = GameObject.Instantiate(Resources.Load("UIPrefabs/Base/UICenter") as GameObject).GetComponent<UICenter>();
        _center.GetComponent<RectTransform>().SetParent(this.GetComponent<RectTransform>(), false);
        _center.GetComponent<RectTransform>().SetAsFirstSibling();
        _center.GetComponent<RectTransform>().localPosition = Vector3.zero;

        _center._close.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, BtnClose);
        _center._title.text = "word.playercontract";
        _center.ShowTime(false);

        _btnOffer.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickOffer);
        _btnCancel.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickCancel);
    }
 
    void OnClickOffer()
    {
       bool isAccept =  _member.IsAcceptContract(_playerContractData);
    }

    void OnClickCancel()
    {

    }

    public void BtnClose()
    {
        UIManager.Instance.Command(UIOperation.HideStack, UIModelName.ContractPlayer, UIManager.CanvasType.normal);
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);
    }
}
