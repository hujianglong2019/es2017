using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using XL.Game.Language;


public class UINetworkWait : UIBase {

    public Text _wait;
    public Image _waitIcon;

    private string _waitStr;

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        _waitStr = Language.Instance.GetText("STRINGS.UI.MOD.MODSUBMIT.WAIT");

        StopCoroutine("ShowWait");
        StartCoroutine("ShowWait");
     }

    protected override void Update()
    {
        Vector3 ang = new Vector3(0, 0, _waitIcon.transform.localEulerAngles.z);
        ang.z -= 5;
        _waitIcon.transform.localEulerAngles = ang;
    }

    IEnumerator ShowWait()
    {
        while(true)
        {
            _wait.text = _waitStr;
            yield return new WaitForSeconds(0.1f);

            string d = _waitStr + ".";
            _wait.text = d;
            yield return new WaitForSeconds(0.1f);

            string d1 = _waitStr + "..";
            _wait.text = d1;
            yield return new WaitForSeconds(0.1f);

            string d2 = _waitStr + "...";
            _wait.text = d2;
            yield return new WaitForSeconds(0.1f);

            string d3 = _waitStr + "....";
            _wait.text = d3;
            yield return new WaitForSeconds(0.1f);
        }
    }
}
