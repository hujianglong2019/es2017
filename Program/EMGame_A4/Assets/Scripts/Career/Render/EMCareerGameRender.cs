using System;
using System.Collections.Generic;
using UnityEngine;


public class EMCareerGameRender : SingletonMonoBehaviour<EMCareerGameRender>
{
    public Camera _camera;

    public bool _stop
    {
        get;
        private set;
    }

    public EMCareerSceneRender _scene;

    public EMCareerPlayerRender _player;

    public float _interactDis = 3;

    [HideInInspector]
    public EMCareerNPCRender _nearestNPC;

    public GameObject _defaultNPCPrefab;

    public GameObject _npcContainer;

    public List<EMCareerNPCRender> _npcs;

    public Action<List<EMCareerNPCRender>> OnRefreshNpcs;

    //public List<EMCareerAccessRender> _accesses;

    private uint _lastNPCID;

    void Start()
    {
        Hide();
        UICareerDialogue dialogueUI = UIManager.Instance.GetUI(UIModelName.CareerDialogue, UIManager.CanvasType.normal) as UICareerDialogue;
        dialogueUI.InitListen();
    }

    void Update()
    {
        if (!_stop)
        {
            if (UIManager.Instance._careerUICount > 0)
            {
                _stop = true;

                _player.StopMove();
            }
        }

        if (_stop)
        {
            if (UIManager.Instance._careerUICount == 0)
            {
                _stop = false;

                _player.ResumeMove();

                //_nearestNPC = null;
                _lastNPCID = 0;
            }
        }
    }

    void LateUpdate()
    {
        if (GameManager.Instance._careerGame.CurrentScene == null)
            return;

        //float distance = float.MaxValue;
        //_nearestNPC = null;
        //foreach (var npc in _npcs)
        //{
        //    if(npc.gameObject.activeSelf)
        //    {
        //        float dis = Vector3.Distance(npc.gameObject.transform.position, _player.transform.position);
        //        if(dis < distance && dis <= _interactDis)
        //        {
        //            distance = dis;
        //            _nearestNPC = npc;
        //        }
        //    }
        //}

        uint npcID = 0;
        if(null != _nearestNPC)
        {
            npcID = _nearestNPC.Id;
        }

        if(npcID != _lastNPCID)
        {
            if (_stop || npcID == 0)
            {
                UIManager.Instance.Command(UIOperation.Hide, UIModelName.CareerInteractHint, UIManager.CanvasType.normal);
            }
            else
            {
                UIManager.Instance.Command(UIOperation.Hide, UIModelName.CareerInteractHint, UIManager.CanvasType.normal, _nearestNPC);
            }

            _lastNPCID = npcID;
        }

        Vector3 pos = _camera.transform.position;
        pos.x = _player.transform.position.x;

        float aspectRatio = Screen.width * 1.0f / Screen.height;
        float startX = _camera.orthographicSize* aspectRatio;
        float endX = GameManager.Instance._careerGame.CurrentScene._rangeEnd- _camera.orthographicSize * aspectRatio;
        pos.x = Mathf.Clamp(pos.x, startX, endX);
        _camera.transform.position = pos;

        pos.x = 9.6F;
        pos.y = 5.4F;
        _camera.orthographicSize = 5.4F;
        _camera.transform.position = pos;

    }

    public void Show()
    {
        Utility.SetActive(_player.gameObject, false);

        Utility.SetActive(gameObject, true);
    }

    public void Hide()
    {
        //TODO : Clear Scene & Player & NPC Sprite
        Utility.SetActive(gameObject, false);
    }

    public void ShowPersons(bool show)
    {
        show = false;
        Utility.SetActive(_npcContainer, show);
        Utility.SetActive(_player.gameObject, show);
    }

    public void Refresh()
    {
        CfgCareerScene scene = GameManager.Instance._careerGame.CurrentScene;

        if (null != scene)
        {
            _scene.Show(scene);
            RefreshNPCs(scene);
        }
    }

    public void EnterScene(uint from, uint to)
    {
        CfgCareerScene scene = GameManager.Instance._careerGame.CurrentScene;

        if (null != scene)
        {
            if (scene._bgAudio != null)
            {
                AudioClip a = scene._bgAudio;
                if (a != null && !AudioManager.Instance.IsOutMusicPlaying(a))
                {
                    string keyName = "Out_" + scene._bgAudio.name;
                    AudioManager.Instance.StopAllMusic(false, keyName);
                    AudioManager.Instance.PlayOutMusic(a, true, 0, 1);
                }
            }

            AudioClip environmentalSound = scene._environmentalSound[GameManager.Instance._careerGame.DayScheduleIndex];
            if (environmentalSound == null)
                environmentalSound = scene._environmentalSound[0];
            if (environmentalSound != null && !AudioManager.Instance.IsOutMusicPlaying(environmentalSound))
            {
                if(scene._bgAudio!=null)
                {
                    string keyName = "Out_" + scene._bgAudio.name;
                    AudioManager.Instance.StopAllMusic(false, keyName);
                }
                else
                {
                    AudioManager.Instance.StopAllMusic();
                }
                AudioManager.Instance.PlayOutMusic(environmentalSound, true, 0, 0.65F);
            }
            else
            {
                if (scene._bgAudio != null)
                {
                    string keyName = "Out_" + scene._bgAudio.name;
                    AudioManager.Instance.StopAllMusic(false, keyName);
                }
            }

            UIManager.Instance.Command(UIOperation.Hide, UIModelName.CareerMap, UIManager.CanvasType.top);
            UIManager.Instance.Command(UIOperation.Hide, UIModelName.CareerNavigationBar, UIManager.CanvasType.top);

            //Generate Scene
            _scene.Show(scene);

            _player.SetPosition(new Vector3((scene._rangeRight - scene._rangeLeft) / 2, (scene._rangeTop - scene._rangeBottom) / 2, 0));

            //HideAllAccess();

            RefreshNPCs(scene);

            //Generate Access
            //foreach (var access in _scene.accesses)
            //{
            //    if(access._toScene == from)
            //    {
            //        Vector3 pos;
            //        if(access.transform.position.x < (scene._rangeRight - scene._rangeLeft)/ 2)
            //            pos = (access.transform.position + new Vector3(2, 0));
            //        else
            //            pos = (access.transform.position - new Vector3(2, 0));

            //        if (pos.y > scene._rangeTop) pos.y = scene._rangeTop;
            //        if (pos.y < scene._rangeBottom) pos.y = scene._rangeBottom;
            //        if (pos.x > scene._rangeRight) pos.x = scene._rangeRight;
            //        if (pos.x < scene._rangeLeft) pos.x = scene._rangeLeft;

            //        _player.SetPosition(pos);

            //        break;
            //    }
            //}
        }
    }

    void RefreshNPCs(CfgCareerScene scene)
    {
        List<EMCareerNPCRender> getNps = new List<EMCareerNPCRender>();
        if(_scene.items!=null && _scene.items.Count>0)
        {
            getNps.AddRange(_scene.items);
        }

        if (null != scene)
        {
            HideAllNPC();

            //Generate NPCs
            foreach (var npc in GameManager.Instance._careerGame._npcManager._NPCs)
            {
                CfgCareerNPCActivityDetail npcAct = GameManager.Instance._careerGame.GetNPCDaySchedule(npc.ID);
                if (null == npcAct || npcAct._scene != scene.ID) //NPC没有位置信息
                    continue;

                EMCareerNPCRender npcRender = GetNPC();
                npcRender.transform.position = npcAct._position.Vector2;
                npcRender.ShowNPC(npc.ID);
                getNps.Add(npcRender);
            }

            ////邀约npc
            //foreach (var npc in GameManager.Instance._careerGame._npcAppointments)
            //{
            //    if (npc.Value._scene != scene.ID)
            //        continue;

            //    EMCareerNPCRender npcRender = GetNPC();
            //    npcRender.transform.position = npc.Value._position.Vector2;
            //    npcRender.ShowNPC(npc.Key);
            //}
        }

        GameManager.Instance._careerGame._sceneHaveNpcs = new List<uint>();
        for(int i=0;i< getNps.Count;i++)
        {
            GameManager.Instance._careerGame._sceneHaveNpcs.Add(getNps[i].Id);
        }

        if (OnRefreshNpcs != null)
            OnRefreshNpcs(getNps);
    }

    void HideAllNPC()
    {
        foreach (var npc in _npcs)
        {
            npc.gameObject.SetActive(false);
        }
    }

    //void HideAllAccess()
    //{
    //    foreach (var access in _accesses)
    //    {
    //        access.gameObject.SetActive(false);
    //    }
    //}

    EMCareerNPCRender GetNPC()
    {
        foreach (var npc in _npcs)
        {
            if (!npc.gameObject.activeSelf)
                return npc;
        }

        EMCareerNPCRender newNPC = Instantiate(_npcs[0]);
        Utility.SetParent(newNPC.transform, _npcs[0].transform.parent);
        newNPC.Init();
        _npcs.Add(newNPC);
        return newNPC;
    }

    //EMCareerAccessRender GetAccess()
    //{
    //    foreach (var access in _accesses)
    //    {
    //        if (!access.gameObject.activeSelf)
    //            return access;
    //    }

    //    EMCareerAccessRender newAccess = Instantiate(_accesses[0]);
    //    Utility.SetParent(newAccess.transform, _accesses[0].transform.parent);
    //    _accesses.Add(newAccess);
    //    return newAccess;
    //}
}
