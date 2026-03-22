using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using XL.Game.Language;

public class UICupKnockOutRoundTitle : MonoBehaviour
{
    public Text[] _titles;

    private float _posY;

    private bool _init;

    void Init()
    {
        if (!_init)
        {
            _posY = transform.position.y;
            _init = true;
        }
    }

    void Awake()
    {
        Init();
    }

    void LateUpdate()
    {
        transform.position = new Vector3(transform.position.x, _posY, 0);
    }

    public void Show(LuaManager.CfgCupPhase cfgPhase, int rounds, int total, bool isDET = false)
    {
        Init();

        for (int i = 0; i < _titles.Length; i++)
        {
            if(i < rounds)
            {
                _titles[i].ShowText(Language.Instance.GetText("STRINGS.UI.CHAMPION.ROUND1_" + Mathf.Pow(2, total - i)) + "(" + cfgPhase.system[i].ToString() + ")");
            }
            else if(i == rounds)
            {
                _titles[i].ShowText("STRINGS.UI.CHAMPION.ROUND1_" + Mathf.Pow(2, total - i));
            }
            else
            {
                _titles[i].ShowText("");
            }
        }
    }
}
