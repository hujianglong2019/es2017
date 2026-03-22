using UnityEngine;
using System.Collections;

public enum CSLogType
{
    Combat          = 0,
    Stimulation     = 1,
    Buff            = 2,
    Style           = 3,
    Missile         = 4,
}

public class CSLogManager : MonoBehaviour {

    public static CSLogManager Instance;

    public bool _combatLog = true;
    public bool _stimulationLog = false;
    public bool _buffLog = false;
    public bool _styleLog = false;
    public bool _missileLog = true;

    private bool[] _settings;

	void Awake()
    {
        Instance = this;

        _settings = new bool[5] { false, false, false, false ,false };
    }

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.L))
        {
            if(Time.timeScale == 1)
            {
                Time.timeScale = 0.1f;
            }
            else
            {
                Time.timeScale = 1f;
            }
        }

        if(Input.GetKeyDown(KeyCode.Keypad1))
        {
            _combatLog = !_combatLog;
        }
        else if (Input.GetKeyDown(KeyCode.Keypad2))
        {
            _stimulationLog = !_stimulationLog;
        }
        else if (Input.GetKeyDown(KeyCode.Keypad3))
        {
            _buffLog = !_buffLog;
        }
        else if (Input.GetKeyDown(KeyCode.Keypad4))
        {
            _styleLog = !_styleLog;
        }
        else if(Input.GetKeyDown(KeyCode.Keypad5))
        {
            _missileLog = !_missileLog;
        }

        if (_settings[0] != _combatLog)
        {
            _settings[0] = _combatLog;
        }
        if (_settings[1] != _stimulationLog)
        {
            _settings[1] = _stimulationLog;
        }
        if (_settings[2] != _buffLog)
        {
            _settings[2] = _buffLog;
        }
        if (_settings[3] != _styleLog)
        {
            _settings[3] = _styleLog;
        }
        if(_settings[4] != _missileLog)
        {
            _settings[4] = _missileLog;
        }
    }
	
	public void Log(CSLogType type, string content)
    {
        if(_settings[(int)type])
        {
            Debug.Log(type.ToString() + "Log : " + content);
        }
    }

}
