using UnityEngine;
using System.Collections.Generic;

public class EMLogManager : SingletonSpawningMonoBehaviour<EMLogManager>
{

    private Queue<string> _logs;

    private string _detail = "";

    public void Init(string buildId, string userId)
    {
        _logs = new Queue<string>();
        if (string.IsNullOrEmpty(userId))
            _detail = "";
        else
            _detail = "  by build_" + buildId + "  uid_" + userId;
    }

    public void Log(string log)
    {
        if(null != _logs)
        {
            _logs.Enqueue(log);
        }

        Debug.LogError(log);
    }

    void Update()
    {
        if(null != _logs)
        {
            if(_logs.Count > 0)
            {
                throw new System.Exception(_logs.Dequeue() + _detail);
            }
        }
    }
}
