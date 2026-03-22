using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using LuaInterface;

public class UIFpsMapEditorSelect : UIBase {

    public class CfgFpsMap:EMData
    {
        public int mapID;
        public string mapName;
        public string mapImageName;
        public string mapDataName;
        public int xUnit;
        public int yUnit;
        public CSMap mapData;
        public Sprite mapSprite;
    }

    public UIFpsMapEditorSelectMapItem _mapItem;
    public Button _btnCancel;
    public Button _btnEditMap;
    public Button _btnEditTactic;
    public Button _btnSetting;

    private List<UIFpsMapEditorSelectMapItem> _mapItems ;
    private Dictionary<int, CfgFpsMap> _mapDatas;

    protected override void Awake()
    {
        _btnCancel.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnCancel);

        _btnEditMap.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnEditMap);

        _btnEditTactic.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnEditTactic);

        _btnSetting.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnSetting);

        _mapItems = new List<UIFpsMapEditorSelectMapItem>();
        _mapItems.Add(_mapItem);
    }

    void OnSetting()
    {
        UIManager.Instance.Command(UIOperation.Show, UIModelName.Setting, UIManager.CanvasType.top);
    }

    void OnCancel()
    {
        UIManager.Instance.Command(UIOperation.HideStack, UIModelName.FpsMapEditorSelect, UIManager.CanvasType.top);
    }

    void OnEditMap()
    {
        UIManager.Instance.Command(UIOperation.Show, UIModelName.NetworkWait, UIManager.CanvasType.top);
        StartCoroutine("StartEditMap");
    }

    IEnumerator StartEditMap()
    {
        yield return new WaitForSeconds(0.1f);
        foreach (var item in _mapItems)
        {
            if (item.gameObject.activeSelf)
            {
                if (item._bSelectd)
                {
                    UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.FpsMapEditor, UIManager.CanvasType.normal, item._mapData);
                    break;
                }
            }
        }
    }

    void OnEditTactic()
    {
        UIManager.Instance.Command(UIOperation.Show, UIModelName.NetworkWait, UIManager.CanvasType.top);
        StartCoroutine("StartEditTactic");
    }

    IEnumerator StartEditTactic()
    {
        yield return new WaitForSeconds(0.1f);

        foreach (var item in _mapItems)
        {
            if (item.gameObject.activeSelf)
            {
                if (item._bSelectd)
                {
                    UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.FpsMapTacticEditor, UIManager.CanvasType.normal, item._mapData);
                    break;
                }
            }
        }
    }

    public override void Open(params object[] argument)
    {
        string dataPath = GameConst.GameFpsMapDataEditFilePath;
        dataPath = Path.Combine(dataPath, "CfgFpsMap.lua").Replace('/'
               , Path.DirectorySeparatorChar);

        string str = null;
        if (File.Exists(dataPath))
        {
            str = File.ReadAllText(dataPath);
        }

        LuaManager.Instance.DoString(str);

        LuaTable cfgfpsmap = LuaManager.Instance.GetTable("CfgFpsMap");
        _mapDatas = new Dictionary<int, CfgFpsMap>();
        if (cfgfpsmap != null)
        {
            for (int id = 1; id <= cfgfpsmap.Length; id++)
            {
                LuaTable mapcfg = (LuaTable)cfgfpsmap[id];
                if (mapcfg == null)
                    continue;

                CfgFpsMap data = new CfgFpsMap();
                data.LoadCfg(mapcfg);

                data.mapData = new CSMap(data.xUnit, data.yUnit);

                string mapDataPath = Path.Combine(GameConst.GameFpsMapDataEditFilePath, data.mapDataName).Replace('/'
                , Path.DirectorySeparatorChar);
 
                if(File.Exists(mapDataPath))
                {
                    CSMap mapdata = CSMap.LoadMapData(GameConst.GameFpsMapDataEditFilePath, data.mapDataName);
                    mapdata.Init();

                    if (mapdata._xUnit == data.xUnit && mapdata._yUnit == data.yUnit)
                    {
                        data.mapData = mapdata;
                    }
                }

                string path = Path.Combine(GameConst.GameFpsMapDataEditFilePath, data.mapImageName).Replace('/'
                       , Path.DirectorySeparatorChar);
                string fileName = "file://" + path;

                WWW www = new WWW(fileName);
                while (!www.isDone)
                {

                }

                if (www.error != null)
                    return;

                if (null != www.texture)
                {
                    Sprite sp = Sprite.Create(www.texture, new Rect(0, 0, www.texture.width - 1, www.texture.height - 1), Vector2.zero);
                    data.mapSprite = sp;
                }

                _mapDatas.Add(data.mapID, data);
            }

            cfgfpsmap.Dispose(true);
        }

        base.Open(argument);

        while(_mapItems.Count< _mapDatas.Count)
        {
            UIFpsMapEditorSelectMapItem item = GameObject.Instantiate(_mapItem);
            item.GetComponent<RectTransform>().SetParent(_mapItem.transform.parent);
            item.GetComponent<RectTransform>().localPosition = _mapItem.GetComponent<RectTransform>().localPosition;
            item.GetComponent<RectTransform>().localScale = _mapItem.GetComponent<RectTransform>().localScale;
            item.GetComponent<RectTransform>().localRotation = _mapItem.GetComponent<RectTransform>().localRotation;
            item.GetComponent<RectTransform>().SetAsLastSibling();

            _mapItems.Add(item);
        }

        foreach(var item in _mapItems)
        {
            item.OnActionClick = null;
            Utility.SetActive(item.gameObject, false);
        }

        _btnEditMap.interactable = false;
        _btnEditTactic.interactable = false;

        int i = 0;
        foreach(var mapData in _mapDatas)
        {
            _mapItems[i].OnActionClick = OnActionClickMapItem;
            _mapItems[i].Show(mapData.Value);
            if (i == 0)
                OnActionClickMapItem(_mapItems[i]);

            _btnEditMap.interactable = true;
            Utility.SetActive(_mapItems[i].gameObject, true);
            i++;
        }

        UIManager.Instance.Command(UIOperation.Hide, UIModelName.NetworkWait, UIManager.CanvasType.top);
    }

    void OnActionClickMapItem(UIFpsMapEditorSelectMapItem item)
    {
        foreach (var it in _mapItems)
        {
            if(it.gameObject.activeSelf)
            {
                it.Select(false);
            }
        }

        item.Select(true);

        if (item._mapData.mapData.IsAviable())
            _btnEditTactic.interactable = true;
        else _btnEditTactic.interactable = false;
    }

}
