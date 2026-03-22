using UnityEngine;
using System.Collections;
using System.Collections.Generic;


public class MobaCoreGameRender : MonoBehaviour
{
    /// <summary>
    /// 地图显示
    /// </summary>
    public MobaCoreMapRender _mapRender;

    public MobaCoreTeamRender[] _teamRender;


    /// <summary>
    /// 所在Game
    /// </summary>
    private MobaCoreGame _game;


    /// <summary>
    /// 初始化
    /// </summary>
    public void Init(MobaCoreGame game)
    {
        _game = game;
        _mapRender.Init(_game);

        for(int i=0;i< _teamRender.Length;i++)
        {
            _teamRender[i].Init(_game,i);
        }
    }

    public void Tick(int tickCount)
    {
        _mapRender.Tick(tickCount);

        foreach (var t in _teamRender)
        {
            t.Tick(tickCount);
        }
    }

    void Update ()
    {
#if UNITY_EDITOR
        if(Input.GetKeyDown(KeyCode.F))
        {
            _game._perTickTime = 10000;
        }
#endif
    }
}
