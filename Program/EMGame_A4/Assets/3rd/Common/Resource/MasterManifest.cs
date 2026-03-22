#if !UNITY_IOS
#define USE_ZLIB
#endif

#if USE_ZLIB
using Ionic.Zlib;
#endif

using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

public class MasterManifest
{
	private static int kManifestVersion = 0;
	private ResourceAssetBase m_abMainfest;
	private ResourceAssetBase m_abLua;
	private const string m_abMainfestName = "AssetBundles";
	private const string m_abLuaName = "ab_lua";

	#region announcement 公告
	public bool needPostAnnouncement
	{
		get;
#if !UNITY_EDITOR
		private set;
#else
		set;
#endif
	}
	public string announcementContent
	{
		get;
#if !UNITY_EDITOR
		private set;
#else
		set;
#endif
	}
	#endregion

	#region verions 版本
	public int majorVersion
	{
		get;
		private set;
	}

	public int minorVersion
	{
		get;
		private set;
	}

	public int updateVersion
	{
		get;
		private set;
	}

	public int fixVersion
	{
		get;
		private set;
	}
	#endregion

	private Dictionary<eContentType, List<ResourceAssetBase>> m_assetsRaw;
	private Dictionary<eContentType, Dictionary<string, ResourceAssetBase>> m_assetsByName;
	private Dictionary<string, int> m_assetIdentifiersToBundleIndex = new Dictionary<string, int>(StringComparer.InvariantCultureIgnoreCase);

	private static readonly char[] s_manifestId = new char[]
	{
		'm',
		'a',
		'n',
		'i',
		'f',
		'e',
		's',
		't'
	};

	private static eContentTypeEqualityComparer s_comparer_eContentType = new eContentTypeEqualityComparer();

	public virtual string PersistentDataPath
	{
		get;
		protected set;
	}

	public DateTime SerializationTimestamp
	{
		get;
		private set;
	}

	public IEnumerable<ResourceAssetBase> AllMissingMandatoryAssets
	{
		get
		{
			// if the file exits in the persistentDataPath,will not update.
			List<ResourceAssetBase> list = this.GetAssetList(eContentType.AssetBundles);
			foreach (ResourceAssetBase asset in list)
			{
				if (asset.IsMandatory && !asset.IsDownloaded && !asset.LocalStreamingAsset)
				{
					yield return asset;
				}
			}


            List<ResourceAssetBase> list2 = this.GetAssetList(eContentType.BinaryDatas);
            foreach (ResourceAssetBase asset2 in list2)
            {
                if (asset2.IsMandatory && !asset2.IsDownloaded && !asset2.LocalStreamingAsset)
                {
                    yield return asset2;
                }
            }

            List<ResourceAssetBase> listImage = this.GetAssetList(eContentType.Images);
            foreach (ResourceAssetBase image in listImage)
            {
                if (image.IsMandatory && !image.IsDownloaded && !image.LocalStreamingAsset)
                {
                    yield return image;
                }
            }
		}
	}


	public MasterManifest()
	{
		this.SerializationTimestamp = DateTime.UtcNow;
		CalculatePersistentDataPath();

		Array values = Enum.GetValues(typeof(eContentType));
		this.m_assetsRaw = new Dictionary<eContentType, List<ResourceAssetBase>>(values.Length - 1, MasterManifest.s_comparer_eContentType);
		this.m_assetsByName = new Dictionary<eContentType, Dictionary<string, ResourceAssetBase>>(values.Length - 1, MasterManifest.s_comparer_eContentType);

		IEnumerator enumerator = values.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				eContentType eContentType = (eContentType)((int)enumerator.Current);
				if (eContentType != eContentType.Manifest)
				{
					this.m_assetsRaw.Add(eContentType, new List<ResourceAssetBase>());
					this.m_assetsByName.Add(eContentType, new Dictionary<string, ResourceAssetBase>(StringComparer.InvariantCultureIgnoreCase));
				}
			}
		}
		finally
		{
			IDisposable disposable = enumerator as IDisposable;
			if (disposable != null)
			{
				disposable.Dispose();
			}
		}

	}

	public void Serialize(BinaryWriter writer)
	{
		if (writer == null)
		{
			return;
		}
		try
		{
			// 设置版本
			majorVersion = GameVersions.Instance.majorVersion;
			minorVersion = GameVersions.Instance.minorVersion;
			updateVersion = GameVersions.Instance.updateVersion;
			fixVersion = GameVersions.Instance.fixVersion;
			

			writer.Write(MasterManifest.s_manifestId);
			//writer.Write(MasterManifest.kManifestVersion);
			//添加版本信息
			writer.Write(majorVersion);
			writer.Write(minorVersion);
			writer.Write(updateVersion);
			writer.Write(fixVersion);
			writer.Write(DateTime.UtcNow.ToString());

			// 写入公告信息
			writer.Write(needPostAnnouncement);
			if (needPostAnnouncement)
				writer.Write(announcementContent);

			List<ResourceAssetBase> assetList = this.GetAssetList(eContentType.AssetBundles);
			writer.Write(assetList.Count);
			foreach (ResourceAssetBase current in assetList)
			{
				current.Serialize(writer);
			}

            List<ResourceAssetBase> binaryDataList = this.GetAssetList(eContentType.BinaryDatas);
            writer.Write(binaryDataList.Count);
            foreach (ResourceAssetBase current in binaryDataList)
            {
                current.Serialize(writer);
            }

            List<ResourceAssetBase> imageList = this.GetAssetList(eContentType.Images);
            writer.Write(imageList.Count);
            foreach (ResourceAssetBase current in imageList)
            {
                current.Serialize(writer);
            }


			writer.Write(this.m_assetIdentifiersToBundleIndex.Count);
			foreach (KeyValuePair<string, int> current2 in this.m_assetIdentifiersToBundleIndex)
			{
				writer.Write(current2.Key);
				writer.Write(current2.Value);
			}
		}
		catch (Exception)
		{

		}
	}

	public static MasterManifest Deserialize(string path)
	{
		return MasterManifest.ReadManifestFile<MasterManifest>(path, new Func<BinaryReader, MasterManifest>(MasterManifest.Deserialize));
	}

	private static T ReadManifestFile<T>(string path, Func<BinaryReader, T> readerFunc)
	{
		if (readerFunc == null || string.IsNullOrEmpty(path) || !File.Exists(path))
		{
			return default(T);
		}
		T result = default(T);
#if USE_ZLIB
		GZipStream gZipStream = null;
#endif

		try
		{
			using (FileStream fileStream = new FileStream(path, FileMode.Open, FileAccess.Read))
			{
				if (fileStream.Length != 0L)
				{
					byte[] array = new byte[2];
					fileStream.Read(array, 0, array.Length);
					fileStream.Seek(0L, SeekOrigin.Begin);
					Stream input = fileStream;
#if USE_ZLIB
					if (GZipUtil.IsGZipHeader(array))
					{
						gZipStream = new GZipStream(fileStream, CompressionMode.Decompress, false);
						input = gZipStream;
					}
#endif
					using (BinaryReader binaryReader = new BinaryReader(input))
					{
						result = readerFunc(binaryReader);
					}
				}
#if USE_ZLIB
				if (gZipStream != null)
				{
					gZipStream.Close();
					gZipStream.Dispose();
					gZipStream = null;
				}
#endif
			}
		}
		catch (Exception)
		{
			result = default(T);
		}
		finally
		{
#if USE_ZLIB
			if (gZipStream != null)
			{
				gZipStream.Close();
				gZipStream.Dispose();
				gZipStream = null;
			}
#endif
		}
		return result;
	}

	private static MasterManifest Deserialize(BinaryReader reader)
	{
		if (reader == null)
		{
			return null;
		}
		try
		{
			MasterManifest masterManifest = new MasterManifest();

			char[] manifest = reader.ReadChars(MasterManifest.s_manifestId.Length);
			//MasterManifest.kManifestVersion = reader.ReadInt32();
			// 读取版本信息
			masterManifest.majorVersion = reader.ReadInt32();
			masterManifest.minorVersion = reader.ReadInt32();
			masterManifest.updateVersion = reader.ReadInt32();
			masterManifest.fixVersion = reader.ReadInt32();

			GameVersions.Instance.updateVersion = masterManifest.updateVersion;
			GameVersions.Instance.fixVersion = masterManifest.fixVersion;

			string serializationTimestampStr = reader.ReadString();

			DateTime serializationTimestamp;
			if (!string.IsNullOrEmpty(serializationTimestampStr) && DateTime.TryParse(serializationTimestampStr, out serializationTimestamp))
			{
				masterManifest.SerializationTimestamp = serializationTimestamp;
			}

			// 读取公告
			masterManifest.needPostAnnouncement = reader.ReadBoolean();
			if (masterManifest.needPostAnnouncement)
				masterManifest.announcementContent = reader.ReadString();

			int num = reader.ReadInt32();
			List<ResourceAssetBase> assetList = masterManifest.GetAssetList(eContentType.AssetBundles);
			assetList.Capacity = num;
			for (int i = 0; i < num; i++)
			{
                ResourceAssetBase bundleAsset = ResourceAssetBase.Deserialize(reader, MasterManifest.kManifestVersion);
				if (bundleAsset != null)
				{
					masterManifest.AddAsset(bundleAsset);
				}
			}


            int num2 = reader.ReadInt32();
            List<ResourceAssetBase> binaryDataList = masterManifest.GetAssetList(eContentType.BinaryDatas);
            binaryDataList.Capacity = num2;
            for (int i = 0; i < num2; i++)
            {
                ResourceAssetBase bundleAsset = ResourceAssetBase.Deserialize(reader, MasterManifest.kManifestVersion);
                if (bundleAsset != null)
                {
                    masterManifest.AddAsset(bundleAsset);
                }
            }

            int numImage = reader.ReadInt32();
            List<ResourceAssetBase> imageList = masterManifest.GetAssetList(eContentType.Images);
            imageList.Capacity = numImage;
            for (int i = 0; i < numImage; i++)
            {
                ResourceAssetBase bundleAsset = ResourceAssetBase.Deserialize(reader, MasterManifest.kManifestVersion);
                if (bundleAsset != null)
                {
                    masterManifest.AddAsset(bundleAsset);
                }
            }

			int num3 = reader.ReadInt32();
            masterManifest.m_assetIdentifiersToBundleIndex = new Dictionary<string, int>(num3, StringComparer.InvariantCultureIgnoreCase);
            for (int j = 0; j < num3; j++)
			{
				string key = reader.ReadString();
				int value = reader.ReadInt32();
				if (!masterManifest.m_assetIdentifiersToBundleIndex.ContainsKey(key))
				{
					masterManifest.m_assetIdentifiersToBundleIndex.Add(key, value);
				}
			}

			return masterManifest;
		}
		catch (Exception)
		{

		}

		return null;
	}

	protected void CalculatePersistentDataPath()
	{
		StringBuilder stringBuilder = new StringBuilder();

		stringBuilder.AppendFormat("{0}/manifest", new object[]
			{
				ResourceManager.DynamicContentLocalPath
			});

		stringBuilder = stringBuilder.Replace('/', Path.DirectorySeparatorChar);
		this.PersistentDataPath = stringBuilder.ToString();
		StringBuilderPool.Discard(stringBuilder);
	}


	//----Add Asset---
	public void AddAsset(ResourceAssetBase asset)
	{
		List<ResourceAssetBase> assetList = this.GetAssetList(asset.ContentType);
		Dictionary<string, ResourceAssetBase> assetByNameList = this.GetAssetByNameList(asset.ContentType);

		if (asset.Name == m_abMainfestName)
		{
			m_abMainfest = asset;
		}

		if (asset.Name == m_abLuaName)
		{
			m_abLua = asset;
		}

		try
		{
			assetList.Add(asset);
			assetByNameList.Add(asset.FullName, asset);
		}
		catch (Exception)
		{

		}
	}
	public void AddAssetBundle(ResourceAssetBundle bundle, ICollection<string> assetIdentifiers)
	{
		this.AddAsset(bundle);
		List<ResourceAssetBase> assetList = this.GetAssetList(eContentType.AssetBundles);
		int value = assetList.IndexOf(bundle);
		foreach (string current in assetIdentifiers)
		{
			this.m_assetIdentifiersToBundleIndex[current] = value;
		}
	}

	//-----Find
	public ResourceAssetBundle FindAssetSourceBundle(string assetIdentifier)
	{
		if (ResourceManager.contentMode != ResourceManager.eContentMode.Dynamic)
		{
			return null;
		}
		List<ResourceAssetBase> assetList = this.GetAssetList(eContentType.AssetBundles);
		int num;
		if (this.m_assetIdentifiersToBundleIndex.TryGetValue(assetIdentifier, out num) && num >= 0 && num < assetList.Count)
		{
			return assetList[num] as ResourceAssetBundle;
		}
		return null;

	}
	public bool MatchAssetBundleContent(int bundleIndex, HashSet<string> assetIdentifiers)
	{
		HashSet<string> hashSet = new HashSet<string>();
		foreach (KeyValuePair<string, int> current in this.m_assetIdentifiersToBundleIndex)
		{
			if (current.Value == bundleIndex && assetIdentifiers.Contains(current.Key))
			{
				hashSet.Add(current.Key);
			}
		}
		return hashSet.Count == assetIdentifiers.Count;
	}

	//-----Get
	public List<ResourceAssetBase> GetAssetList(eContentType contentType)
	{
		List<ResourceAssetBase> result;
		try
		{
			result = this.m_assetsRaw[contentType];
		}
		catch (KeyNotFoundException)
		{
			List<ResourceAssetBase> list = new List<ResourceAssetBase>();
			this.m_assetsRaw.Add(contentType, list);
			result = list;
		}
		return result;
	}
	public Dictionary<string, ResourceAssetBase> GetAssetByNameList(eContentType contentType)
	{
		Dictionary<string, ResourceAssetBase> result;
		try
		{
			result = this.m_assetsByName[contentType];
		}
		catch (KeyNotFoundException)
		{
			Dictionary<string, ResourceAssetBase> dictionary = new Dictionary<string, ResourceAssetBase>(StringComparer.InvariantCultureIgnoreCase);
			this.m_assetsByName.Add(contentType, dictionary);
			result = dictionary;
		}
		return result;
	}

	public ResourceAssetBase GetABManifest()
	{
		return m_abMainfest;
	}

	public bool IsManifest(ResourceAssetBase asset)
	{
		if (asset.Name == m_abMainfestName)
			return true;
		return false;
	}

	public ResourceAssetBase GetABLua()
	{
		return m_abLua;
	}

}
