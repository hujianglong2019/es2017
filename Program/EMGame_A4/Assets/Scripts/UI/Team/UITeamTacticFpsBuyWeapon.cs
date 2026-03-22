using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

public class UITeamTacticFpsBuyWeapon : UIBase
{
    public Button _btnClose;
    public Toggle[] _weaponToggle;

    public UIScrollView2 _weaponScrollView;
 

    protected override void Awake()
    {
        base.Awake();

        for (int i = 0; i < _weaponToggle.Length; i++)
        {
            _weaponToggle[i].onValueChanged.AddListener(OnWeaponToggleChanged);
        }
        _btnClose.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnBtnClose);
        _weaponScrollView.Init(new UIScrollView2.ItemUpdateDeleget(OnWeaponItemUpdate));
    }

    void OnWeaponToggleChanged(bool value)
    {
        for (int i = 0; i < _weaponToggle.Length; i++)
        {
            if (_weaponToggle[i].isOn)
            {
            }
        }
    }

    bool OnWeaponItemUpdate(bool init, int index, GameObject item)
    {
        if (init)
            return false;
        return true;
    }

    void OnBtnClose()
    {
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.TeamTacticFPSManager, UIManager.CanvasType.top);
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);
    }

}
