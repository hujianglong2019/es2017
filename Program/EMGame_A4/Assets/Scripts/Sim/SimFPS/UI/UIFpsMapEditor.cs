using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;

public class UIFpsMapEditor : UIBase {

    public UIFpsMapEditorMapBuild _mapBuild;

    private UIFpsMapEditorSelect.CfgFpsMap _cfgFpsMap;

    public override void Open(params object[] argument)
    {
        if (argument.Length <= 0)
            return;

        if (!(argument[0] is UIFpsMapEditorSelect.CfgFpsMap))
            return;

        _cfgFpsMap = argument[0] as UIFpsMapEditorSelect.CfgFpsMap;

        _mapBuild.Show(_cfgFpsMap);

        base.Open(argument);

        UIManager.Instance.Command(UIOperation.Hide, UIModelName.NetworkWait, UIManager.CanvasType.top);
    }

}
