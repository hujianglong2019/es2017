using UnityEngine;
using System.Collections;

public enum ServerType
{
	Developer = 0xff,
	QA,
	Check,
	Distribution,
}

/// <summary>
/// 用户保存客户端的版本号
/// majorVersion 代表主版本 
/// minorVersion 代表次版本
/// fixVersion 代表补丁版本
/// 如果服务器上的主版本或者次版本比客户端高就需要客户端进行强制更新, 补丁版本的话无所谓
/// 如果客户端上的主版本或者次版本比服务器高就需要客户端走 Android/iOS 审核服
/// </summary>
[ExecuteInEditMode]
public class GameVersions : SingletonSpawningMonoBehaviour<GameVersions>
{
	/// <summary>
	/// 被动更新的版本号, 可能是为了修复某些 bug
	/// </summary>
	public int fixVersion = 0;
	/// <summary>
	/// 主动更新的版本号, 热更
	/// </summary>
	public int updateVersion = 0;

	[SerializeField]
	private int mMinorVersion = 2;

	[SerializeField]
	private int mMajorVersion = 0;

	[SerializeField]
	private ServerType mServerType = ServerType.Developer;

	public int majorVersion
	{
		get
		{
			return mMajorVersion;
		}
	}

	public int minorVersion
	{
		get
		{
			return mMinorVersion;
		}
	}

	public ServerType serverType
	{
		get
		{
			return mServerType;
		}
		set
		{
			mServerType = value;
		}
	}

	/// <summary>
	/// 获得游戏版本
	/// </summary>
	/// <returns></returns>
	public string getGameVersion()
	{
		return string.Format("{0}.{1}.{2}.{3}", mMajorVersion, mMinorVersion
			, updateVersion, fixVersion);
	}

	/// <summary>
	/// 对比版本, 判断是否要强制升级客户端
	/// </summary>
	/// <param name="_majorVersion"></param>
	/// <param name="_minorVersion"></param>
	/// <param name="_fixVersion"></param>
	/// <returns></returns>
	public bool needForceUpdateClient(int _majorVersion, int _minorVersion)
	{
		if (_majorVersion > mMajorVersion || _minorVersion > mMinorVersion)
			return true;

		return false;
	}

	/// <summary>
	/// 对比版本, 判断是否要进入 Android/iOS 审核服
	/// </summary>
	/// <param name="_majorVersion"></param>
	/// <param name="_minorVersion"></param>
	/// <param name="_fixVersion"></param>
	/// <returns></returns>
	public bool needConnect2CheckServer(int _majorVersion, int _minorVersion)
	{
		if (mMajorVersion > _majorVersion || mMinorVersion > _minorVersion)
		{
			return true;
		}

		return false;
	}

	public bool isAlreadyConnect2CheckServer()
	{
		return mServerType == ServerType.Check;
	}

	#region 资源相关
	public string serverUrl
	{
		/*
		 * // origin url
		 * //return "http://hjl.pandadastudio.com/";
		 * // cdn url
		 * //return "http://hjl.static.pandadastudio.com/";
		 * */
		get
		{

			switch(mServerType)
			{
				case ServerType.Developer:
				case ServerType.QA:
				case ServerType.Check:
				case ServerType.Distribution:
				default:
					return "http://hjl.pandadastudio.com/";
			}
		}
	}

    public string serverUrlPing
    {
        /*
         * // origin url
         * //return "http://hjl.pandadastudio.com/";
         * // cdn url
         * //return "http://hjl.static.pandadastudio.com/";
         * */
        get
        {

            switch (mServerType)
            {
                case ServerType.Developer:
                case ServerType.QA:
                case ServerType.Check:
                case ServerType.Distribution:
                default:
                    return "202.108.22.5";//百度
            }
        }
    }


	#region 用于 Editor 打包并上传资源, 生成 manifest 文件
#if UNITY_EDITOR
	public string serverOriginUrl
	{
		get
		{
			switch(mServerType)
			{
				case ServerType.Developer:
				case ServerType.QA:
				case ServerType.Check:
				case ServerType.Distribution:
				default:
					return "http://hjl.pandadastudio.com/";
			}

		}
	}

	public bool needPostMaintainingAnnouncement = false;

	[HideInInspector]
	public string maintainingAnnouncementContent = string.Empty;
#endif
	#endregion

	public string folderNameInServer
	{
		get
		{
			return ResourceManager.WWWCombine(ResourceManager.cFolderNameInServer
				, mServerType.ToString());
		}
	}
	#endregion
}
