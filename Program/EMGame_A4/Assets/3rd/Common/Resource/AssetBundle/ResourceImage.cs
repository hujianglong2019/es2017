using System;
using System.IO;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class ResourceImage : ResourceAssetBase
{

	public override void Init()
	{
		base.Init();
	}

    public override bool Load()
    {
        return true;
    }

    public override bool Unload(bool forceUnload = false)
    {
        return true;
    }


    public override bool CacheAssetObjects()
    {
        return true;
    }

    public override bool UnCacheAssetObjects()
    {
        return true;
    }

  /*  protected override void CalculatePersistentDataPath()
    {

        StringBuilder stringBuilder = new StringBuilder();

        int lastPos = this.FullName.LastIndexOf(".");
        string imageName = this.FullName.Substring(0,lastPos);

        stringBuilder.AppendFormat("{0}/{1}/{2}", new object[]
		{
			ResourceManager.DynamicContentLocalPath,
			this.ContentType.ToString (),
			imageName
		});

        stringBuilder = stringBuilder.Replace('/', Path.DirectorySeparatorChar);
        this.PersistentDataPath = stringBuilder.ToString();
        StringBuilderPool.Discard(stringBuilder);

    }*/

}
