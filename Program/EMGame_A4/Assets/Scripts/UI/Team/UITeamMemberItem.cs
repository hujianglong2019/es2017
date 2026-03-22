using UnityEngine;
using UnityEngine.UI;
using System.Collections;

using LuaInterface;

public class UITeamMemberItem : MonoBehaviour
{
    public UITeamMemberItemUpgrade _upgradeInfo;
    public UITeamMemberItemBaseinfo _baseinfo;
    public UITeamMemberItemAttribute _attribute;
    public UITeamMemberItemAbilityAndStates _abilityAndStates;
    public UITeamMemberItemContract _contract;
    public UITeamMemberItemContractSelf _contractSelf;
    public UITeamMemberItemInjury _injury;
    public UITeamMemberEvaluation _evalution;
    public UITeamMemberInvestigate _investigate;
    public UITeamMemberStatus _status;
    public UITeamMemberCharacteristic _characteristic;
    public UITeamMemberClaim _claim;
    public UITeamMemberExperience _experience;
    public UITeamMemberHeroPool _heroPool;
    public UITeamMemberFPSMapPool _mapPool;

    public UIScrollView2 _awardList;
    public UIScrollView2 _statisticsList;
    public Text _mobaPosition;
    public Button _overviewBtn, _abilityBtn;

    public GameObject _investigateGO, _contractGO, _evaluationGO, _statusGO, _characteristicGO, _claimGO, _expGO, _abilitiesandstatesGO, _heroPoolGO,_mapPoolGO;

    private EMTeamMember _member;

    void Awake()
    {
        if (_overviewBtn != null)
            _overviewBtn.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, ShowOverview);
        if (_abilityBtn != null)
            _abilityBtn.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, ShowAbility);
    }

    public void Show(EMTeamMember member)
    {
        _member = member;

        if (_upgradeInfo != null)
            _upgradeInfo.Show(member);

        if (_baseinfo!=null)
            _baseinfo.Show(member);

        if (_attribute != null)
            _attribute.Show(_member);

        if (_abilityAndStates != null)
            _abilityAndStates.Show(_member);

        if (null != _investigate)
            _investigate.Show(_member);

        if (null != _injury)
        {
            _injury.Show(_member);
        }

        if (null != _status)
            _status.Show(_member);

        if (null != _characteristic)
            _characteristic.Show(_member);

        if (null != _claim)
            _claim.Show(_member);

        if (null != _experience)
            _experience.Show(_member);

        if (null != _heroPool )
        {
            if(_member._data.game == EMGameType.MOBA)
            {
                //Utility.SetActive(_heroPool.gameObject, true);
                _heroPool.Show(_member);
            }
            else
            {
                Utility.SetActive(_heroPool.gameObject, false);
            }

            if (_member._data.game == EMGameType.FPS)
            {
                //_mapPool.Show(_member);
                Utility.SetActive(_mapPool.gameObject, false);
            }
            else
            {
                Utility.SetActive(_mapPool.gameObject, false);
            }
        }

        if (null != _evalution)
            _evalution.Show(_member);

        if (_member.IsPlayerMember())
        {
            if (_contractSelf != null)
            {
                _contract.gameObject.SetActive(false);
                _contractSelf.gameObject.SetActive(true);
                _contractSelf.Show(_member);
            }
        }
        else
        {
            if (_contract != null)
            {
                _contractSelf.gameObject.SetActive(false);
                _contract.gameObject.SetActive(true);
                _contract.Show(_member);
            }
        }

        if(null != _investigateGO)
        {
            _investigateGO.SetActive(!_member.IsPlayerMember());
        }
    }

    void ShowOverview()
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);

        _overviewBtn.interactable = false;
        _abilityBtn.interactable = true;

        _contractGO.SetActive(true);
        _evaluationGO.SetActive(true);
        _statusGO.SetActive(true);
        _characteristicGO.SetActive(true);
        Utility.SetActive(_claimGO, true);

        _abilitiesandstatesGO.SetActive(false);
        _expGO.SetActive(false);
        _heroPoolGO.SetActive(false);
        _mapPoolGO.SetActive(false);
    }

    void ShowAbility()
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);

        _overviewBtn.interactable = true;
        _abilityBtn.interactable = false;

        _contractGO.SetActive(false);
        _evaluationGO.SetActive(false);
        _statusGO.SetActive(false);
        _characteristicGO.SetActive(false);
        Utility.SetActive(_claimGO,false);

        _expGO.SetActive(true);
        _abilitiesandstatesGO.SetActive(true);

        if(_member._data.game == EMGameType.MOBA)
            _heroPoolGO.SetActive(true);

        if(_member._data.game == EMGameType.FPS)
            _mapPoolGO.SetActive(false);
    }
}
