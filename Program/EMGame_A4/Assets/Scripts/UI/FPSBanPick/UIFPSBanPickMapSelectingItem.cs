using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

public class UIFPSBanPickMapSelectingItem : MonoBehaviour
{
    public Image _map;
    public Text _mapName;
    public Image _randomSelect;
    public UIClubIcon _clubIcon;
    public GameObject _baned;
    public GameObject _picked;
    public Button _btnBan;
    public Button _btnPick;
    public Button _btnTacticVS;

    public Image _team1TacticOverall;
    public Image _team2TacticOverall;

    private UIFPSBanPick _uiBanPick;
    private UIFPSBanPick.FPSMapBanPick _banPickData;

    private void Awake()
    {
        _btnBan.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickBan);
        _btnPick.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickPick);
        _btnTacticVS.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickTacticVS);
    }

    private void Update()
    {
        Utility.SetActive(_btnBan.gameObject, false);
        Utility.SetActive(_btnPick.gameObject, false);

        if (_uiBanPick != null && _uiBanPick._currentBanPickOrder!=null)
        {
            if (_banPickData._ban == true || _banPickData._pick == true)
            {
                return;
            }

            if (_uiBanPick._currentBanPickOrder._team != null && _uiBanPick._currentBanPickOrder._team.IsPlayerTeam())
            {
                if (_uiBanPick._currentBanPickOrder._ban && _uiBanPick._banPickWaitTime > 0)
                {
                    Utility.SetActive(_btnBan.gameObject, true);
                }
                else if (_uiBanPick._currentBanPickOrder._pick && _uiBanPick._banPickWaitTime > 0)
                {
                    Utility.SetActive(_btnPick.gameObject, true);
                }
            }
        }

    }

    public void Show(UIFPSBanPick.FPSMapBanPick banPickData,UIFPSBanPick uiBanPick,EMTeam team1,EMTeam team2)
    {
        _uiBanPick = uiBanPick;
        _banPickData = banPickData;

        if(_team1TacticOverall!=null)
        {
            List<FpsTacticDataPower> allPowers = team1.GetAllFpsMapTacticDataPower(banPickData._map.mapID);
            float value = 0;
            foreach(var item in allPowers)
            {
                value += item.power;
            }

            if (value > 10)
                value = 10;

            _team1TacticOverall.transform.localScale = new Vector3(value/ 10, 1,1);
        }

        if (_team2TacticOverall != null)
        {
            List<FpsTacticDataPower> allPowers = team2.GetAllFpsMapTacticDataPower(banPickData._map.mapID);
            float value = 0;
            foreach (var item in allPowers)
            {
                value += item.power;
            }

            if (value > 10)
                value = 10;

            _team2TacticOverall.transform.localScale = new Vector3(value / 10, 1, 1);
        }

        Utility.SetActive(_clubIcon.gameObject, false);
        Utility.SetActive(_baned.gameObject, false);
        Utility.SetActive(_picked.gameObject, false);
        Utility.SetActive(_btnBan.gameObject, false);
        Utility.SetActive(_btnPick.gameObject, false);
        Utility.SetActive(_randomSelect.gameObject, false);

        _map.sprite = banPickData._map.mapSprite;
        _mapName.ShowText(banPickData._map.mapName);

        if (banPickData._team != null)
        {
            Utility.SetActive(_clubIcon.gameObject, true);
            _clubIcon.ShowIcon(banPickData._team.GetClub());
        }

        if (banPickData._ban)
        {
            Utility.SetActive(_baned.gameObject, true);
            if(banPickData._randomSelect)
            {
                Utility.SetActive(_randomSelect.gameObject,true);
            }
        }
        else if (banPickData._pick)
        {
            Utility.SetActive(_picked.gameObject, true);

            if (banPickData._randomSelect)
            {
                Utility.SetActive(_randomSelect.gameObject, true);
            }
        }

        Update();
    }

    void OnClickBan()
    {
        if(_uiBanPick._banPickWaitTime>0)
        {
            _uiBanPick.BanMap(_banPickData, _uiBanPick._currentBanPickOrder);
            _uiBanPick._banPickWaitTime = 0;
        }
    }

    void OnClickPick()
    {
        if (_uiBanPick._banPickWaitTime > 0)
        {
            _uiBanPick.PickMap(_banPickData, _uiBanPick._currentBanPickOrder);
            _uiBanPick._banPickWaitTime = 0;
        }
    }

    void OnClickTacticVS()
    {
        _uiBanPick.TacticVS(_banPickData._map);
    }

}
