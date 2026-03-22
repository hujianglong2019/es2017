using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.EventSystems;

public class UIFpsMapEditorMapBuild : MonoBehaviour
{

    public Text _infotext;


    public GameObject _setting;
    public Dropdown _path;
    public Dropdown _name;
    public Toggle _type;
    public List<Toggle> _typeList = new List<Toggle>();
    public Button _btnCancelEditTile;
    public Button _btnSaveEditTile;

    public Toggle _showPath;
    public Toggle _showVisible;
    public Toggle _showBlock;
    public Toggle _showCover;
    public Toggle _showHotPoint;
    public Toggle _showASite;
    public Toggle _showBSite;
    public Toggle _showCTSpawn;
    public Toggle _showTSpawn;
 

    public CSMapBuild _mapBuild;

    public GameObject _brushContainer;
    public Button _closeBursh;
    public List<Button> _burshBtns = new List<Button>();

    public Button _btnSaveMapData;
    public Button _btnCancelSaveMap;
    public Button _btnMapBrush;

    private UIFpsMapEditorSelect.CfgFpsMap _cfgFpsMap;
    private CSMapTile _currentTile;

    void Awake()
    {
        _btnCancelEditTile.onClick.AddListener(OnCancelEditTile);
        _btnSaveEditTile.onClick.AddListener(OnSaveEditTile);
        _btnSaveMapData.onClick.AddListener(OnSaveMapData);
        _btnCancelSaveMap.onClick.AddListener(OnCancelSaveMapData);
        _btnMapBrush.onClick.AddListener(OnClickBrush);
        _closeBursh.onClick.AddListener(OnClickCloseBrush);

        _showPath.onValueChanged.AddListener(OnShowValueChanged);
        _showVisible.onValueChanged.AddListener(OnShowValueChanged); 
        _showBlock.onValueChanged.AddListener(OnShowValueChanged);
        _showCover.onValueChanged.AddListener(OnShowValueChanged);
        _showHotPoint.onValueChanged.AddListener(OnShowValueChanged);
        _showASite.onValueChanged.AddListener(OnShowValueChanged);
        _showBSite.onValueChanged.AddListener(OnShowValueChanged);
        _showCTSpawn.onValueChanged.AddListener(OnShowValueChanged);
        _showTSpawn.onValueChanged.AddListener(OnShowValueChanged);

        this._path.options.Clear();
        foreach (var item in Enum.GetNames(typeof(CSMapTilePath)))
        {
            this._path.options.Add(new Dropdown.OptionData(item.ToString()));
        }
        this._path.value = 0;
        this._path.RefreshShownValue();

        this._name.options.Clear();
        foreach (var item in Enum.GetNames(typeof(CSMapTileName)))
        {
            this._name.options.Add(new Dropdown.OptionData(item.ToString()));
        }
        this._name.value = 0;
        this._name.RefreshShownValue();

        _typeList = new List<Toggle>();
        _typeList.Add(_type);

        int maxCount = (int)CSMapTileType.Count - 1;
        while (_typeList.Count < maxCount)
        {
            Toggle toggle = GameObject.Instantiate(_type);
            toggle.GetComponent<RectTransform>().SetParent(_type.GetComponent<RectTransform>().parent);
            toggle.GetComponent<RectTransform>().localPosition = _type.GetComponent<RectTransform>().localPosition;
            toggle.GetComponent<RectTransform>().localScale = _type.GetComponent<RectTransform>().localScale;
            toggle.GetComponent<RectTransform>().localRotation = _type.GetComponent<RectTransform>().localRotation;

            Vector2 pos = _type.GetComponent<RectTransform>().anchoredPosition;
            pos.y -= (_typeList.Count) * (_type.GetComponent<RectTransform>().sizeDelta.y + 10);
            toggle.GetComponent<RectTransform>().anchoredPosition = pos;
            _typeList.Add(toggle);
        }

        for (int i = 1; i <= maxCount; i++)
        {
            CSMapTileType type = (CSMapTileType)(i);
            _typeList[i - 1].transform.GetChild(1).GetComponent<Text>().text = type.ToString();
        }

        foreach(var b in _burshBtns)
        {
            Button btn = b;
            b.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, delegate { OnClickBrushItem(btn); });
        }
    }

    public void ShowInfo(CSMapTile csmapTile)
    {
        string str = "postion :" + csmapTile._posX.ToString() + "." + csmapTile._posY.ToString() + "\n";
        str += "path :" + csmapTile._path.ToString() + "\n";
        str += "tile name :" + csmapTile._name.ToString() + "\n";
        str += "tile type : \n";
        for (int i = 0; i < csmapTile._types.Count; i++)
        {
            str += "       " + csmapTile._types[i].ToString() + " \n";
        }

        _infotext.text = str;
    }

    public void ShowSetting(CSMapTile csmapTile)
    {
        _currentTile = csmapTile;
        Utility.SetActive(_setting, true);


        this._path.value = (int)csmapTile._path;
        this._name.value = (int)csmapTile._name;

        foreach(var t in _typeList)
        {
            t.isOn = false;
        }
 
        for(int i =0;i< csmapTile._types.Count;i++)
        {
            _typeList[(int)csmapTile._types[i] - 1].isOn = true;
        }

    }

    void OnShowValueChanged(bool value)
    {

    }

    public void Show(UIFpsMapEditorSelect.CfgFpsMap cfgFpsMap)
    {
        _cfgFpsMap = cfgFpsMap;
        _mapBuild.Init(_cfgFpsMap,this);

        _isBrush = false;
        _brushContainer.gameObject.SetActive(_isBrush);
    }

    void OnCancelEditTile()
    {
        Utility.SetActive(_setting, false);
    }

    void OnSaveEditTile()
    {
        _currentTile._path = (CSMapTilePath)this._path.value;
        _currentTile._name = (CSMapTileName)this._name.value;
        _currentTile._types = new List<CSMapTileType>();

        for (int i = 0; i < _typeList.Count; i++)
        {
            if(_typeList[i].isOn)
            {
                _currentTile._types.Add((CSMapTileType)(i+1));
            }
        }

        Utility.SetActive(_setting, false);
    }

    void OnSaveMapData()
    {
        UIManager.Instance.Command(UIOperation.Show, UIModelName.NetworkWait, UIManager.CanvasType.top);
        StartCoroutine("Save");
    }

    IEnumerator Save()
    {
        yield return new WaitForSeconds(0.2f);
        CSMap mapdata = _mapBuild.Save();
        CSMap.SaveMapData(mapdata, GameConst.GameFpsMapDataEditFilePath, _cfgFpsMap.mapDataName);
        UIManager.Instance.Command(UIOperation.Show, UIModelName.Dialog, UIManager.CanvasType.top,"", "Save Successfully!", UIDialogBtnStat.ok, null);

        UIManager.Instance.Command(UIOperation.Hide, UIModelName.NetworkWait, UIManager.CanvasType.top);
    }

    void OnCancelSaveMapData()
    {
        UIManager.Instance.Command(UIOperation.HideStack, UIModelName.FpsMapEditor, UIManager.CanvasType.normal);
    }

    public bool _isBrush;
    public bool _isBrushing;

    public bool _pathBrush;
    public bool _blockBrush;
    public bool _coverBrush;
    public bool _hotpointBrush;
    public bool _AsiteBrush;
    public bool _BsiteBrush;
    public bool _CTSpawnBrush;
    public bool _TSpawnBrush;


    void OnClickBrushItem(Button btn)
    {
        _pathBrush = false;
        _blockBrush = false;
        _coverBrush = false;
        _hotpointBrush = false;
        _AsiteBrush = false;
        _BsiteBrush = false;
        _CTSpawnBrush = false;
        _TSpawnBrush = false;

        _isBrushing = false;

        if ( btn.name == "path")
        {
            _pathBrush = true;
        }
        else if (btn.name == "block")
        {
            _blockBrush = true;
        }
        else if (btn.name == "cover")
        {
            _coverBrush = true;
        }
        else if (btn.name == "hotpoint")
        {
            _hotpointBrush = true;
        }
        else if (btn.name == "Asite")
        {
            _AsiteBrush = true;
        }
        else if (btn.name == "Bsite")
        {
            _BsiteBrush = true;
        }
        else if (btn.name == "CTSpawn")
        {
            _CTSpawnBrush = true;
        }
        else if (btn.name == "TSpawn")
        {
            _TSpawnBrush = true;
        }
    }

    void OnClickBrush()
    {
        _isBrushing = false;
        _isBrush = !_isBrush;
        _brushContainer.gameObject.SetActive(_isBrush);
    }

    void OnClickCloseBrush()
    {
        _isBrush = false;
        _isBrushing = false;
        _brushContainer.gameObject.SetActive(_isBrush);
    }
}
