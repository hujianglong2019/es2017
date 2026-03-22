using Ionic.Zlib;
using System;
using System.IO;
public class GZipUtil
{
	public static bool IsGZipHeader(byte[] arr)
	{
		return arr.Length >= 2 && arr[0] == 31 && arr[1] == 139;
	}
	public static byte[] Compress(byte[] uncompressed)
	{
		byte[] result;
		using (MemoryStream memoryStream = new MemoryStream())
		{
			using (GZipStream gZipStream = new GZipStream(memoryStream, CompressionMode.Compress))
			{
				gZipStream.Write(uncompressed, 0, uncompressed.Length);
				gZipStream.Close();
				result = memoryStream.ToArray();
			}
		}
		return result;
	}
	public static byte[] Decompress(byte[] compressed)
	{
		byte[] array = new byte[4096];
		byte[] result;
		using (MemoryStream memoryStream = new MemoryStream(compressed))
		{
			using (GZipStream gZipStream = new GZipStream(memoryStream, CompressionMode.Decompress))
			{
				using (MemoryStream memoryStream2 = new MemoryStream())
				{
					for (int num = -1; num != 0; num = gZipStream.Read(array, 0, array.Length))
					{
						if (num > 0)
						{
							memoryStream2.Write(array, 0, num);
						}
					}
					result = memoryStream2.ToArray();
				}
			}
		}
		return result;
	}
	public static byte[] ToByteArray(string hexString)
	{
		hexString = hexString.Replace("-", string.Empty);
		int length = hexString.Length;
		byte[] array = new byte[length / 2];
		for (int i = 0; i < length; i += 2)
		{
			array[i / 2] = Convert.ToByte(hexString.Substring(i, 2), 16);
		}
		return array;
	}
}
