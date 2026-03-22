using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;

 
public class UIDialogEditorSent : MonoBehaviour {

    /// <summary>
    /// 0为玩家，1为其他
    /// </summary>
    public int personId;

    /// <summary>
    /// 最后的提示信息
    /// </summary>
    public bool isHint;

    /// <summary>
    /// 对话内容 多条可以随机选择
    /// </summary>
    public List<string> msg;

    /// <summary>
    /// 对话选择内容
    /// </summary>
    public List<string> option;

}
