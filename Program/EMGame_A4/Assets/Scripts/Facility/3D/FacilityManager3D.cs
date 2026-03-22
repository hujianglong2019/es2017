using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityStandardAssets.ImageEffects;

public class FacilityManager3D : SingletonMonoBehaviour<FacilityManager3D>
{
    public CameraRoomController3D _cameraController;
 
    public FacilityBuild3D[] _builds;
    [HideInInspector]
    public FacilityBuild3D _currentBuild;

    public AgentPlayer _playerTemplate;

    [HideInInspector]
    public List<AgentPlayer> _player = new List<AgentPlayer>();

    public float _perTickRealTime = 60f;//一个tick代表的真实时间秒
    public float _tickWaitTime = 1f;//一个tick的运行时间秒 
    public int _tickCount;

    private List<GameObject> _curAnimFacility;

    public float TickWaitTime
    {
        get { return _tickWaitTime; }
    }

    public float RealTime
    {
        get { return _perTickRealTime * _tickCount; }
    }

    public AgentPlayerActionTime GetTime()
    {
        int hour = (int)RealTime / 60;
        int minuter = (int)RealTime % 60;
        return new AgentPlayerActionTime(hour, minuter);
    }

    protected override void Awake()
    {
        base.Awake();

        _cameraController.enabled = false;
        foreach (var b in _builds)
        {
            b.gameObject.SetActive(false);
        }
    }

    public DateTime _nextRemindTime;

    public void Continue()
    {
         
    }

    public void ShowBuild(int facilityId = -1)
    {
        int level = GameManager.Instance._game._facilityLevel;
        gameObject.SetActive(true);

        if (null == _currentBuild || facilityId < 0 || level != _currentBuild._level)
        {
            if (_currentBuild != null)
            {
                _currentBuild.gameObject.SetActive(false);
                Destroy(_currentBuild.gameObject);
            }

            _currentBuild = GameObject.Instantiate(_builds[level - 1]);
            _currentBuild.transform.SetParent(this.transform);
            _currentBuild.transform.localPosition = Vector3.zero;
            _currentBuild.transform.localScale = Vector3.one;

            _currentBuild._level = level;

            _cameraController.enabled = true;
            _cameraController.ResetCamera(_currentBuild);
            _currentBuild.gameObject.SetActive(true);
        }

        RefreshFacility(facilityId);

        RefreshTeamMember();

        _tickCount = 0;
        StopCoroutine("GameSim");
        StartCoroutine("GameSim");
    }

    public void Hide()
    {
        gameObject.SetActive(false);

        _cameraController.enabled = false;
        if (_currentBuild!=null)
        {
            _currentBuild.gameObject.SetActive(false);
        }

        for (int i = 0; i < _player.Count; i++)
        {
            _player[i].gameObject.SetActive(false);
        }
    }

    public void Show()
    {
        gameObject.SetActive(true);

        _cameraController.enabled = true;
        if (_currentBuild != null)
        {
            _currentBuild.gameObject.SetActive(true);
        }

        for (int i = 0; i < _player.Count; i++)
        {
            _player[i].gameObject.SetActive(true);
        }
    }

    public void RefreshTeamMember()
    {
        for(int i=0;i< _player.Count;i++)
        {
            Destroy(_player[i].gameObject);
        }

        _player = new List<AgentPlayer>();

        //生成选手
        List<int> teams = GameManager.Instance._game.GetPlayerTeams();
        for (int i = 0; i < teams.Count; i++)
        {
            EMTeam team = GameManager.Instance._game.GetTeam(teams[i]);

            List<EMTeamMember> teamMembers = team.GetAllTeamMember();

            for (int j = 0; j < teamMembers.Count; j++)
            {
                EMTeamMember member = teamMembers[j];

                int bodyType = member.GetBodyType();

                if (bodyType > 0)
                {
                    if (null != _playerTemplate)
                    {
                        AgentPlayer playerAgent = GameObject.Instantiate(_playerTemplate);
                        playerAgent.BodyType = bodyType - 1;
                        playerAgent.transform.SetParent(this.transform);
                        playerAgent.transform.localPosition = new Vector3(-1000, -1000, -1000); //Vector3.one;
                        playerAgent.transform.localScale = Vector3.one;
                        playerAgent.gameObject.SetActive(true);
                        playerAgent._animator.gameObject.SetActive(true);
                        playerAgent._animator.GetComponent<AgentPlayerSkin>().ShowHead(member._data.figure);
                        _player.Add(playerAgent);
                    }
                }
            }
        }

        for (int i = 0; i < _player.Count; i++)
        {
            _player[i]._playerIndex = i;
        }
    }

    IEnumerator GameSim()
    {
        while (true)
        {
            int h = (int)(RealTime / (60 * 60));
            int m = (int)((RealTime - h * 60 * 60) / 60);

            if (RealTime >= 24 * 60 * 60)
                _tickCount = 0;

            _tickCount = 60 * 10;

            for (int i = 0; i < _player.Count; i++)
            {
                _player[i].Tick();
            }

            yield return new WaitForSeconds(TickWaitTime);
          
        }
    }

    public void RefreshFacility(int facilityId)
    {
        int facilityLevel = GameManager.Instance._game._facilityLevel;

        foreach (var room in GameManager.Instance._game._roomLevel)
        {
            if(room.Key != (int)EMRoomType.Home && room.Value > 0)
            {
                Transform parent = null;
                string pathName = "";
                switch(room.Key)
                {
                    case (int)EMRoomType.BedRoom:
                        parent = _currentBuild._bedRoom;
                        pathName = "BedRoom";
                        break;
                    case (int)EMRoomType.DiningRoom:
                        parent = _currentBuild._diningRoom;
                        pathName = "DiningRoom";
                        break;
                    case (int)EMRoomType.EntertainmentRoom:
                        parent = _currentBuild._entertainmentRoom;
                        pathName = "EntertainmentRoom";
                        break;
                    case (int)EMRoomType.Gym:
                        parent = _currentBuild._gym;
                        pathName = "GYMRoom";
                        break;
                    case (int)EMRoomType.HealthCenter:
                        parent = _currentBuild._healthCenter;
                        pathName = "HealthCenterRoom";
                        break;
                    case (int)EMRoomType.Media:
                        parent = _currentBuild._mediaRoom;
                        pathName = "MediaRoom";
                        break;
                    case (int)EMRoomType.PeripheralProducts:
                        parent = _currentBuild._peripheralProducts;
                        pathName = "PeripheralProductsRoom";
                        break;
                    case (int)EMRoomType.TrainingRoom:
                        parent = _currentBuild._trainingRoom;
                        pathName = "TrainingRoom";
                        break;
                }
                if(null != parent)
                {
                    int roomLevel = room.Value;
                    string path = "Build/Facility/SceneUnit/" + pathName + "/Level" + facilityLevel + "/" + pathName + room.Value;
                    UnityEngine.Object target = Resources.Load(path);
                    if (null == target)
                    {
                        while(roomLevel > 0)
                        {
                            roomLevel--;
                            path = "Build/Facility/SceneUnit/" + pathName + "/Level" + facilityLevel + "/" + pathName + roomLevel;
                            target = Resources.Load(path);
                            if (null != target)
                                break;
                        }

                        if (null == target)
                            continue;
                    }

                    for (int i = parent.childCount - 1; i >= 0 ; i--)
                    {
                        Destroy(parent.GetChild(i).gameObject);
                    }

                    GameObject roomObj = Instantiate(target) as GameObject;
                    roomObj.transform.SetParent(parent);
                    roomObj.transform.localScale = Vector3.one;
                    roomObj.transform.localPosition = Vector3.zero;

                    if(facilityId > 0 && facilityId == room.Key)
                    {
                        if (null == _curAnimFacility)
                            _curAnimFacility = new List<GameObject>();
                        roomObj.transform.localPosition = Vector3.zero;
                        _curAnimFacility.Add(roomObj);
                    }
                }
            }
        }
    }

    public float _facilityAnimTime = 0.5f;
    public void PlayFacilityAnim()
    {
        if(null != _curAnimFacility && _curAnimFacility.Count > 0)
        {
            for (int i = 0; i < _curAnimFacility.Count; i++)
            {
                MyTween tween = _curAnimFacility[i].AddComponent<MyTween>();
                tween._easeType = iTween.EaseType.easeOutElastic;
                tween._tweenStyle = TweenStyle.Time;
                tween._tweenTime = _facilityAnimTime;
                tween._tweenType = TweenType.MoveTo;
                tween._easeType = iTween.EaseType.curve;
                tween._curve = new AnimationCurve(new Keyframe(0, 0), new Keyframe(0.4f, 1.6f), new Keyframe(1, 1));
                tween._vector3 = Vector3.zero;
                tween._loopType = iTween.LoopType.none;
                tween._delayTime = 0.3f;
                tween._islocal = true;
                tween.ResetDefaultPosition(_curAnimFacility[i].transform.localPosition);
                tween.Play();
            }
            _curAnimFacility.Clear();
        }
    }
}
