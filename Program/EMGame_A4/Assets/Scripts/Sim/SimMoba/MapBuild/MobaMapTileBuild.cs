using UnityEngine;
using System.Collections;
using System.Collections.Generic;

#if UNITY_EDITOR
using UnityEditor;
#endif

/*public enum MobaCoreTowerType
{
    TowerOuter,
    TowerInner,
    TowerInhib,
    Inhib,
    TowerNexus,
    Nexus
}*/

public class MobaMapTileBuild : MonoBehaviour {

    public MobaCoreMapTile _tileData;


    public MobaMapBuild _mapBuild;


   /* void OnDrawGizmosSelected()
    {
        if (_mapBuild != null)
        {
            MobaMapTileBuild tile = Selection.activeTransform.gameObject.GetComponent<MobaMapTileBuild>();
            _mapBuild.FindPath(tile._tileData._posX, tile._tileData._posY);
        }

    }*/
}
