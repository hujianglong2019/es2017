using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class UITeamTacticFPSInstructionPlayer : MonoBehaviour
{
    //protected EMTeamMember _player;
    protected EMGamePositionFPS _positionIngame;
    protected FpsPositionSetting _settings;

    public Toggle[] _mentality;
    public Toggle[] _fireStyle;
    public Toggle[] _pushStyle;

    private bool _toggleEnable;

    void Awake()
    {
        
        for (int i = 0; i < _mentality.Length; i++)
        {
            _mentality[i].isOn = false;
            _mentality[i].onValueChanged.AddListener(OnToggleMentalityChanged);
        }

        for (int i = 0; i < _fireStyle.Length; i++)
        {
            _fireStyle[i].isOn = false;
            _fireStyle[i].onValueChanged.AddListener(OnToggleFireStyleChanged);
        }

        for (int i = 0; i < _pushStyle.Length; i++)
        {
            _pushStyle[i].isOn = false;
            _pushStyle[i].onValueChanged.AddListener(OnTogglePushStyleChanged);
        }
    }

    void OnToggleMentalityChanged(bool value)
    {
        if (!_toggleEnable)
        {
            return;
        }
        for (int i = 0; i < _mentality.Length; i++)
        {
            if (_mentality[i].isOn)
            {
                _settings.posSetting[0] = i;
                break;
            }
        }
    }
    void OnToggleFireStyleChanged(bool value)
    {
        if (!_toggleEnable)
        {
            return;
        }
        for (int i = 0; i < _fireStyle.Length; i++)
        {
            if (_fireStyle[i].isOn)
            {
                _settings.posSetting[1] = i;
                break;
            }
        }
    }

    void OnTogglePushStyleChanged(bool value)
    {
        if (!_toggleEnable)
        {
            return;
        }
        for (int i = 0; i < _pushStyle.Length; i++)
        {
            if (_pushStyle[i].isOn)
            {
                _settings.posSetting[2] = i;
                break;
            }
        }
    }


    public void Show(FpsPositionSetting settings)
    {
        //_player = player;
        _positionIngame = settings.pos;
        _settings = settings;

        _toggleEnable = false;

        for (int i = 0; i < _mentality.Length; i++)
        {
            _mentality[i].isOn = false;
        }

        for (int i = 0; i < _fireStyle.Length; i++)
        {
            _fireStyle[i].isOn = false;
        }

        for (int i = 0; i < _pushStyle.Length; i++)
        {
            _pushStyle[i].isOn = false;
        }

        _mentality[_settings.posSetting[0]].isOn = true;
        _fireStyle[_settings.posSetting[1]].isOn = true;
        _pushStyle[_settings.posSetting[2]].isOn = true;

        _toggleEnable = true;
    }
}
