using UnityEngine;
using System.Collections;
using DG.Tweening;


public class SelfDestruct : MonoBehaviour {
	public float selfdestruct_in = 4; // Setting this to 0 means no selfdestruct.

	void Start () {
		if ( selfdestruct_in != 0){
            //Destroy (gameObject, selfdestruct_in);
            StopCoroutine("Hide");
            StartCoroutine("Hide");
		}
	}

    IEnumerator Hide()
    {
        yield return new WaitForSeconds(selfdestruct_in);
        Utility.SetActive(this.gameObject, false);

        if(EMMobaWarChessEffectManager.Exists)
        {
            this.transform.SetParent(EMMobaWarChessEffectManager.Instance.transform);
        }
    }
}
