using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
 

public class MobaCoreCreepWaveRenderManager : MonoBehaviour
{
    public MobaCoreCreepWaveRender _waveRender;
    public MobaCoreCreepManager _creepWaveManager;
    public Dictionary<MobaCoreCreepWave, MobaCoreCreepWaveRender> _renderObject;
    
    public void Init(MobaCoreCreepManager creepManager)
    {
        _creepWaveManager = creepManager;
        _creepWaveManager.OnCreepWavePoolAddNew = OnAddNewCreepWave;
        _renderObject = new Dictionary<MobaCoreCreepWave, MobaCoreCreepWaveRender>();
    }

    void OnAddNewCreepWave(MobaCoreCreepWave wave)
    {
        MobaCoreCreepWaveRender render = GameObject.Instantiate(_waveRender);
        render.transform.SetParent(this.transform);
        render.transform.localPosition = Vector3.zero;
        render.transform.localScale = Vector3.one;
        render.Init(wave);
        Utility.SetActive(render.gameObject, true);
        _renderObject.Add(wave, render);
    }

    public void Tick(int tickCount)
    {
        foreach(var m in _renderObject)
        {
            m.Value.Tick(tickCount);
        }
    }

}
