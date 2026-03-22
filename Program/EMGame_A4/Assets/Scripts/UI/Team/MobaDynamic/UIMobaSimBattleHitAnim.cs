using UnityEngine;
using System.Collections;

public class UIMobaSimBattleHitAnim : MonoBehaviour {

	public void OnAnimEnd()
    {
        transform.parent.gameObject.SetActive(false);
    }
}
