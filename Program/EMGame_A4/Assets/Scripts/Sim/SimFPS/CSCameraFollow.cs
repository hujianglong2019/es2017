using UnityEngine;
using System.Collections;

public class CSCameraFollow : MonoBehaviour {

    public int _teamId = 0;
    public int _playerId = 0;
    public int _cameraSize = 11;

	// Use this for initialization
	void Start () {

        CSPlayer player = CSGameManager.Instance._teams[_teamId]._players[_playerId];
        if (null != player._playerRender)
            Camera.main.transform.SetParent (player._playerRender.transform);
        Camera.main.orthographicSize = _cameraSize;

    }
	
	// Update is called once per frame
	void LateUpdate () {


      /*  Vector3 pos = Camera.main.transform.position;
        Vector3 targetPos = CSGameManager.Instance._teams[_teamId]._players[_playerId].transform.transform.position;
        targetPos.z -= 10f;
        Camera.main.transform.position = Vector3.MoveTowards(pos, targetPos, 1f);*/

    }
}
