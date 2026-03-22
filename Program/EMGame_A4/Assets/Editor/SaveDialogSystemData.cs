using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEditor;

public class SaveDialogSystemData
{

	[MenuItem("Tools/BuildDialogData")]
    public static void BuildDialogData()
    {

        UIDialogEditor[] objs = Resources.LoadAll<UIDialogEditor>("DialogData");
        if(null != objs)
        {
            EMDialogSystem system = new EMDialogSystem();

            for(int i = 0; i < objs.Length; i ++)
            {
                UIDialogEditor editor = objs[i];
                EMDialogData dialog = new EMDialogData();
                dialog.type = editor._type;
                dialog.startSentsId = new List<int>();
                dialog.allSents = new Dictionary<int, EMDialogSent>();

                List<EMDialogSent> allSents = new List<EMDialogSent>();

                for (int j=0;j< editor.transform.childCount;j++)
                {
                    Transform s = editor.transform.GetChild(j);
                    if(s.GetComponent<UIDialogEditorSent>()!=null)
                    {
                        List<EMDialogSent> nextSent = GetDialogSent(s.GetComponent<UIDialogEditorSent>(), 0, j);
                        dialog.startSentsId.Add(nextSent[0].id);
                        allSents.AddRange(nextSent);
                    }
                }

                foreach(var sent in allSents)
                {
                    dialog.allSents.Add(sent.id, sent);
                }

                system.dialogs.Add(dialog.type, dialog);
            }

            EMDialogSystem.Save(system);
        }

        Debug.Log("BuildDialogData Succeed!");
        System.GC.Collect();
 
    }

    public  static List<EMDialogSent> GetDialogSent(UIDialogEditorSent sent, int treeLevel,int leafNumber)
    {
        List<EMDialogSent> datas = new List<EMDialogSent>();

        EMDialogSent sentData = new EMDialogSent();
        sentData.id = treeLevel * 1000000 + leafNumber;
        sentData.personId = sent.personId;
        sentData.msg = sent.msg;
        sentData.option = sent.option;
        sentData.isHint = sent.isHint;
        sentData.nextSent = new List<int>();
        datas.Add(sentData);

        for (int i=0;i<sent.transform.childCount;i++)
        {
            Transform t = sent.transform.GetChild(i);
            if(t.GetComponent<UIDialogEditorSent>()!=null)
            {
                List<EMDialogSent> nextSent = GetDialogSent(t.GetComponent<UIDialogEditorSent>(), treeLevel + 1, leafNumber*1000 + i);
                sentData.nextSent.Add(nextSent[0].id);
                datas.AddRange(nextSent);
            }
        }

        return datas;
    }

}
