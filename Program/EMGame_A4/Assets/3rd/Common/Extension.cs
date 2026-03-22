using UnityEngine;
using UnityEngine.UI;

using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.IO;

public static class Extension
{
	#region tostring extension
	public static string ToStringLua(this Vector3 _v3)
	{
		StringBuilder sb = new StringBuilder();
		sb.Append("{");
		sb.AppendFormat("x={0}, y={1}, z={2},", _v3.x, _v3.y, _v3.z);
		sb.Append("}");
		return sb.ToString();
	}

	public static string ToStringLua(this Vector2 _v2)
	{
		StringBuilder sb = new StringBuilder();
		sb.Append("{");
		sb.AppendFormat("x={0}, y={1},", _v2.x, _v2.y);
		sb.Append("}");
		return sb.ToString();
	}

	public static string ToStringJson(this Vector3 _v3)
	{
		StringBuilder sb = new StringBuilder();
		sb.Append("{");
		sb.AppendFormat("\"x\":{0}, \"y\":{1}, \"z\":{2}", _v3.x, _v3.y, _v3.z);
		sb.Append("}");
		return sb.ToString();
	}

	public static string ToStringJson(this Vector2 _v2)
	{
		StringBuilder sb = new StringBuilder();
		sb.Append("{");
		sb.AppendFormat("\"x\":{0}, \"y\":{1}", _v2.x, _v2.y);
		sb.Append("}");
		return sb.ToString();
	}
	#endregion


	#region RectTransform extension
	public static void changePivot(this RectTransform _rtf, Vector2 _newPivot)
	{
		if (_rtf.pivot == _newPivot)
			return;

		float diffx = _rtf.pivot.x - _newPivot.x;
		float diffy = _rtf.pivot.y - _newPivot.y;

		Vector3 pos = _rtf.localPosition;
		//pos.x -= diffx * _rtf.rect.width;
		//pos.y -= diffy * _rtf.rect.height;
		pos.x -= diffx * _rtf.sizeDelta.x;
		pos.y -= diffy * _rtf.sizeDelta.y;
		_rtf.localPosition = pos;
		_rtf.pivot = _newPivot;
	}

	public static void changeAnchor(this RectTransform _rtf, Vector2 _newAnchor)
	{
		if (_rtf.anchoredPosition == _newAnchor)
			return;

		float diffx = _rtf.anchoredPosition.x - _newAnchor.x;
		float diffy = _rtf.anchoredPosition.y - _newAnchor.y;

		Vector3 pos = _rtf.localPosition;
		pos.x -= diffx * _rtf.rect.width;
		pos.y -= diffy * _rtf.rect.height;
		_rtf.localPosition = pos;
		_rtf.anchoredPosition = _newAnchor;
	}
	#endregion

	#region vectors
	public static Vector2 Multiple(this Vector2 _lhs, Vector2 _rhs)
	{
		Vector2 result = Vector2.zero;
		result.x = _lhs.x * _rhs.x;
		result.y = _lhs.y * _rhs.y;

		return result;
	}

	public static Vector2 reverse(this Vector2 _v2)
	{
		float temp = _v2.x;
		_v2.x = _v2.y;
		_v2.y = temp;

		return _v2;
	}

	public static Vector2 abs(this Vector2 _v2)
	{
		_v2.x = Mathf.Abs(_v2.x);
		_v2.y = Mathf.Abs(_v2.y);

		return _v2;
	}

	public static float sum(this Vector2 _v2)
	{
		return _v2.x + _v2.y;
	}

	public static float dot(this Vector2 _lhs, Vector2 _rhs)
	{
		return Vector2.Dot(_lhs, _rhs);
	}

	public static Vector3 Multiple(this Vector3 _lhs, Vector3 _rhs)
	{
		Vector3 result = Vector3.zero;
		result.x = _lhs.x * _rhs.x;
		result.y = _lhs.y * _rhs.y;
		result.z = _lhs.z * _rhs.z;

		return result;
	}

	public static Vector3 Multiple(this Vector3 _lhs, Vector2 _rhs)
	{
		Vector3 result = Vector3.zero;
		result.x = _lhs.x * _rhs.x;
		result.y = _lhs.y * _rhs.y;
		result.z = _lhs.z * 0;

		return result;
	}

	public static float sum(this Vector3 _lhs)
	{
		return _lhs.x + _lhs.y + _lhs.z;
	}

	public static float dot(this Vector3 _lhs, Vector3 _rhs)
	{
		return Vector3.Dot(_lhs, _rhs);
	}

	public static float dot(this Vector3 _lhs, Vector2 _rhs)
	{
		return Vector3.Dot(_lhs, _rhs);
	}
	#endregion

	public static float abs(this float _f)
	{
		return Mathf.Abs(_f);
	}

	public static string NameWithoutExtension(this FileInfo _fi)
	{
		if (_fi.Name.Contains("."))
		{
			return _fi.Name.Substring(0, _fi.Name.LastIndexOf('.'));
		}

		return _fi.Name;
	}

	public static string ExtensionWithoutDot(this FileInfo _fi)
	{
		if (!string.IsNullOrEmpty(_fi.Extension))
			return _fi.Extension.Substring(1);
		return string.Empty;
	}

    //static method create the Directory
    public static void RecursivelyCreateDirectory(string fullDirectoryPath)
    {
        string text = string.Empty;
        string text2 = fullDirectoryPath;
        List<string> list = new List<string>();
        while (!Directory.Exists(text2))
        {
            if (text2.LastIndexOf(Path.DirectorySeparatorChar) == text2.Length - 1)
            {
                text2 = text2.Substring(0, text2.Length - 1);
            }
            int num = text2.LastIndexOf(Path.DirectorySeparatorChar);
            text = text2.Substring(num + 1, text2.Length - (num + 1));
            list.Add(text);
            text2 = text2.Substring(0, num);
        }
        while (list.Count > 0)
        {
            int num = list.Count - 1;
            text = list[num];
            list.RemoveAt(num);
            text2 = text2 + Path.DirectorySeparatorChar + text;
            Directory.CreateDirectory(text2);
        }
    }
}