using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;

 
public class MobaUIRecordItem : UIScrollView2Item
{
    public Text _filename;
    public Button _deleteBtn;
    private MobaGameRecordFileInfo _fileInfo;

    public void Show(MobaGameRecordFileInfo saveFile)
    {
        _fileInfo = saveFile;
        _filename.text = saveFile.fileName;
    }
}
