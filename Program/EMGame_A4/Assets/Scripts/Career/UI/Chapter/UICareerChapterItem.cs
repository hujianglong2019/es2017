using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UICareerChapterItem : MonoBehaviour
{
    public GameObject _lock;
    public GameObject _btnSelect, _btnBuyAndInstall, _txtTBC;
	
    public void Show(bool locked, bool installed)
    {
        Utility.SetActive(_lock, locked);
        Utility.SetActive(_txtTBC, locked);
        Utility.SetActive(_btnSelect, installed && !locked);
        Utility.SetActive(_btnBuyAndInstall, !installed && !locked);
    }
}
