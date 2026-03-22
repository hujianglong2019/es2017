using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using XL.Game.Language;
 
public class UIFpsRoundTacticSettingAITacticItem : MonoBehaviour
{
    public UIFPSTacticItem _tacticItem;

    public Text _buyEcoOption;

    public void Show(FpsTacticDataPower power, CSRoundEcoType cecType)
    {
        _buyEcoOption.ShowText("STRINGS.UI.SIM_FPS.TACTICSETTING.BUYTENDENC_" + cecType.ToString().ToUpper());
        _tacticItem.Show(power);
    }
 
}
