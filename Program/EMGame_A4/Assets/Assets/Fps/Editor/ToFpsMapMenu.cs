using UnityEngine;
using UnityEditor;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using System.IO;
using System.Diagnostics;

using Object = UnityEngine.Object;
using Debug = UnityEngine.Debug;
using System.Threading;

[InitializeOnLoad]
public static class ToFpsMapMenu
{
    
    /*static ToFpsMapMenu()
    {
        
    }

    [MenuItem("Assets/FpsMap/Gen FpsMap Data Prefab")]
    public static void BuildFpsMapPrefab()
    {
        if (EditorApplication.isCompiling)
        {
            EditorUtility.DisplayDialog("警告", "请等待编辑器完成编译在执行此功能", "确定");
            return;
        }

     
         string saveDir = Application.dataPath + "/Resources/FpsMapData";
        if (!File.Exists(saveDir))
        {
            Directory.CreateDirectory(saveDir);
        }

        UnityEngine.Object[] selection = Selection.GetFiltered(typeof(UnityEngine.Object), SelectionMode.Assets);

        foreach (UnityEngine.GameObject mapPrefab in selection)
        {
            Debug.Log(mapPrefab.name);

            GameObject mapData = new GameObject(mapPrefab.name+"_data");
            CSMap data = mapData.AddComponent<CSMap>();
            CSMapBuild mapBuild = null;
            for (int i = 0; i < mapPrefab.transform.childCount; i++)
            {
                mapBuild  = mapPrefab.transform.GetChild(i).GetComponent<CSMapBuild>();
                if(mapBuild!=null)
                    break;
            }

            data._columnCount = mapBuild._columnCount;
            data._rowCount = mapBuild._rowCount;
            data._mapTiles = new CSMapTile[mapBuild._rowCount* mapBuild._columnCount];

            data._spawnCTPosition = mapBuild._spawnCTPosition;
            data._spawnTPosition = mapBuild._spawnTPosition;

            data._c4SitePosition = new Vector2[2];
            data._aSideCover = new List<Vector2>();
            data._bSideCover = new List<Vector2>();

            data._ctTactics = new CSTeamTactic[mapBuild._ctTactics.Length];
            for(int i=0;i < mapBuild._ctTactics.Length;i++)
            {
                data._ctTactics[i] = mapBuild._ctTactics[i]._tactic;
            }

            data._tTactics = new CSTeamTactic[mapBuild._tTactics.Length];
            for (int i = 0; i < mapBuild._tTactics.Length; i++)
            {
                data._tTactics[i] = mapBuild._tTactics[i]._tactic;
            }

            for (int i=0;i< mapBuild.transform.childCount;i++)
            {
                CSMapTileBuild tile = mapBuild.transform.GetChild(i).GetComponent<CSMapTileBuild>();

                CSMapTile tileData = new CSMapTile();
                tileData._posX = tile._posX;
                tileData._posY = tile._posY;
                tileData._tileType = tile._tileType;
                tileData._visible = tile._visible;
                data._mapTiles[tile._posX * mapBuild._columnCount + tile._posY] = tileData;


                if (tile._tilePosition == CSMapTilePosition.ASite)
                {
                    data._c4SitePosition[0] = new Vector2(tile._posX, tile._posY);
                }
                else if (tile._tilePosition == CSMapTilePosition.BSite)
                {
                    data._c4SitePosition[1] = new Vector2(tile._posX, tile._posY);
                }

                if (tile._tilePosition == CSMapTilePosition.ASiteCover)
                {
                    data._aSideCover.Add( new Vector2(tile._posX, tile._posY));
                }
                else if (tile._tilePosition == CSMapTilePosition.BSiteCover)
                {
                    data._bSideCover.Add(new Vector2(tile._posX, tile._posY));
                }

            }

            PrefabUtility.CreatePrefab("Assets/Resources/FpsMapData/"+ mapData.name+".prefab", mapData);
            AssetDatabase.SaveAssets();
        }

        AssetDatabase.Refresh();
    }

    [MenuItem("Assets/FpsMap/Gen FpsMap Data File")]
    public static void BuildFpsMapFile()
    {
        if (EditorApplication.isCompiling)
        {
            EditorUtility.DisplayDialog("警告", "请等待编辑器完成编译在执行此功能", "确定");
            return;
        }


        string saveDir = Application.dataPath + "/Resources/FpsMapData";
        if (!File.Exists(saveDir))
        {
            Directory.CreateDirectory(saveDir);
        }

        UnityEngine.Object[] selection = Selection.GetFiltered(typeof(UnityEngine.Object), SelectionMode.Assets);

        foreach (UnityEngine.GameObject mapPrefab in selection)
        {
            Debug.Log(mapPrefab.name);

            GameObject mapData = new GameObject(mapPrefab.name + "_data");
            CSMap data = mapData.AddComponent<CSMap>();
            CSMapBuild mapBuild = null;
            for (int i = 0; i < mapPrefab.transform.childCount; i++)
            {
                mapBuild = mapPrefab.transform.GetChild(i).GetComponent<CSMapBuild>();
                if (mapBuild != null)
                    break;
            }

            data._columnCount = mapBuild._columnCount;
            data._rowCount = mapBuild._rowCount;
            data._mapTiles = new CSMapTile[mapBuild._rowCount * mapBuild._columnCount];

            data._spawnCTPosition = mapBuild._spawnCTPosition;
            data._spawnTPosition = mapBuild._spawnTPosition;

            data._c4SitePosition = new Vector2[2];
            data._aSideCover = new List<Vector2>();
            data._bSideCover = new List<Vector2>();

            data._ctTactics = new CSTeamTactic[mapBuild._ctTactics.Length];
            for (int i = 0; i < mapBuild._ctTactics.Length; i++)
            {
                data._ctTactics[i] = mapBuild._ctTactics[i]._tactic;
            }

            data._tTactics = new CSTeamTactic[mapBuild._tTactics.Length];
            for (int i = 0; i < mapBuild._tTactics.Length; i++)
            {
                data._tTactics[i] = mapBuild._tTactics[i]._tactic;
            }

            for (int i = 0; i < mapBuild.transform.childCount; i++)
            {
                CSMapTileBuild tile = mapBuild.transform.GetChild(i).GetComponent<CSMapTileBuild>();

                CSMapTile tileData = new CSMapTile();
                tileData._posX = tile._posX;
                tileData._posY = tile._posY;
                tileData._tileType = tile._tileType;
                tileData._visible = tile._visible;
                data._mapTiles[tile._posX * mapBuild._columnCount + tile._posY] = tileData;


                if (tile._tilePosition == CSMapTilePosition.ASite)
                {
                    data._c4SitePosition[0] = new Vector2(tile._posX, tile._posY);
                }
                else if (tile._tilePosition == CSMapTilePosition.BSite)
                {
                    data._c4SitePosition[1] = new Vector2(tile._posX, tile._posY);
                }

                if (tile._tilePosition == CSMapTilePosition.ASiteCover)
                {
                    data._aSideCover.Add(new Vector2(tile._posX, tile._posY));
                }
                else if (tile._tilePosition == CSMapTilePosition.BSiteCover)
                {
                    data._bSideCover.Add(new Vector2(tile._posX, tile._posY));
                }

            }

            PrefabUtility.CreatePrefab("Assets/Resources/FpsMapData/" + mapData.name + ".prefab", mapData);
            AssetDatabase.SaveAssets();
        }

        AssetDatabase.Refresh();
    }
    static bool IsVisible(CSMapTileBuild t1, CSMapTileBuild t2)
    {
        if (t1._tileType == CSMapTileType.Path && t2._tileType == CSMapTileType.Path )
        {
            if (Physics.Linecast(t1.gameObject.transform.position, t2.gameObject.transform.position, 1 << LayerMask.NameToLayer("CSMapTileBlock")))
                return false;
            else return true;
        }
        return false;
    }*/
}
