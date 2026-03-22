using UnityEngine;
#if UNITY_5_6_OR_NEWER
using UnityEngine.AI;
#endif
using System.Collections;

public class AgentPlayerAnimator : MonoBehaviour {

    public NavMeshAgent _navAgent;
    private Animator _animtor;
    private Vector3 _lastPostion;
    
	void Start () {
        _animtor = GetComponent<Animator>();
        _lastPostion = this.transform.position;
    }
 
	void Update () {



 

        this.transform.position = Vector3.MoveTowards(this.transform.position, _navAgent.transform.position, Time.deltaTime * 10);


      

        Vector3 dis = this.transform.position - _lastPostion;
        _animtor.SetFloat("Speed", dis.magnitude / Time.deltaTime);

        Vector3 direction = this.transform.position - _lastPostion;
        direction.y = 0;

        Vector3 normalDirection = new Vector3(0, 0, 1);

        this.transform.localRotation = Quaternion.FromToRotation(normalDirection, direction);


        _lastPostion = this.transform.position;
    }
}
