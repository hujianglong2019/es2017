using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

using System.Collections;

public class UIScrollList : UIScrollView {

	public delegate void ItemSelected(int _itemIndex, GameObject _obj);

	public int benchmarkLocationIndex = 0;
	public int minStep = 10;
	public ItemSelected selectedCallbacker = null;

	[SerializeField]
	protected int mCurSelectedItemIndex = 0;
	[SerializeField]
	protected Vector3 mBenchmarkPoint = Vector3.zero;
	[SerializeField]
	protected bool isMoveToBenchmarkPoint = false;

	public Vector3 center;

	protected int compare(Vector2 _pos, RectTransform _rtf)
	{
		int result = 0;
		Vector3 v3 = _rtf.localPosition;
		float diffx = _pos.x - v3.x;
		float diffy = -_pos.y + v3.y;
		if (diffx < 0)
			result = 0;
		else if (diffx < _rtf.rect.width)
			result = 1;
		else
			result = 2;

		if (diffy < 0)
			result += 0;
		else if (diffy < _rtf.rect.height)
			result += 3;
		else
			result += 6;

		return result;
	}

	protected void dragEnd(PointerEventData _eventData)
	{
		//Debug.LogWarning("dragEnd");
		if (isHorizontalOrNot)
			calcHorizontalSelectedItem();
		else
			calcVerticalSelectedItem();
	}

	private void calcVerticalSelectedItem()
	{
		Vector3 diff = mBenchmarkPoint - mContainer.localPosition;
		Vector2 dis = diff;
		int index = mCurSelectedItemIndex;
		int dir = 1;
		RectTransform rtf = mItems[index].transform as RectTransform;
		int result = compare(dis, rtf);
		result /= 3;
		if (1 == result)
			reCalcItems(false);
		else
		{
			if (0 == result)
				dir = -1;
			index += dir;

			while (index >= 0 && index < itemCount)
			{
				rtf = mItems[index].transform as RectTransform;
				result = compare(dis, rtf);
				result /= 3;
				if (1 == result || (1 == result + dir))
				{
					break;
				}

				index += dir;
			}

			if (index < 0)
				index = 0;
			else if (index >= itemCount)
				index = itemCount - 1;

			mCurSelectedItemIndex = index;
			reCalcItems(true);
		}
	}

	private void calcHorizontalSelectedItem()
	{
		Vector3 diff = mBenchmarkPoint - mContainer.localPosition;
		Vector2 dis = diff;
		int index = mCurSelectedItemIndex;
		int dir = 1;
		RectTransform rtf = mItems[index].transform as RectTransform;
		int result = compare(dis, rtf);
		result %= 3;
		if (1 == result)
			reCalcItems(false);
		else
		{
			if (0 == result)
				dir = -1;
			index += dir;

			while (index >= 0 && index < itemCount)
			{
				rtf = mItems[index].transform as RectTransform;
				result = compare(dis, rtf);
				result %= 3;
				if (1 == result || (1 == result + dir))
				{
					mCurSelectedItemIndex = index;
					reCalcItems(true);
					return;
				}

				index += dir;
			}
		}
	}

	protected void dragStart(PointerEventData _eventData)
	{
		isMoveToBenchmarkPoint = false;
		Debug.LogWarning("dragStart");
	}

	protected void scroll(PointerEventData _eventData)
	{
		Debug.LogWarning("scroll");
	}

	protected virtual void reCalcItems(bool isSelectedItemChanged = true)
	{
		isMoveToBenchmarkPoint = true;

		if (null != selectedCallbacker && isSelectedItemChanged)
		{
			selectedCallbacker(mCurSelectedItemIndex, mItems[mCurSelectedItemIndex]);
			calcContainerSize();
		}
	}

	protected override void initScrollRect()
	{
		base.initScrollRect();
	}

	protected override void loadFirstScrollItem(int _count)
	{
		base.loadFirstScrollItem(_count);

		if (minStep < 0)
			minStep = gap;

		if (benchmarkLocationIndex < 0 || benchmarkLocationIndex >= itemCount)
			benchmarkLocationIndex = 0;
		if (mCurSelectedItemIndex < 0 || mCurSelectedItemIndex >= itemCount)
			mCurSelectedItemIndex = 0;

		mBenchmarkPoint = Vector2.zero;
		for(int i = 0; i < benchmarkLocationIndex; i++)
		{
			RectTransform rtf = mItems[i].transform as RectTransform;
			mBenchmarkPoint.x = isHorizontalOrNot ? mBenchmarkPoint.x + rtf.rect.width + gap : rtf.localPosition.x;
			mBenchmarkPoint.y = isHorizontalOrNot ? rtf.localPosition.y : mBenchmarkPoint.y + -(rtf.rect.height + gap);
		}

		if (null != selectedCallbacker)
			selectedCallbacker(mCurSelectedItemIndex, mItems[mCurSelectedItemIndex]);

		isMoveToBenchmarkPoint = true;
	}

	public void itemClicked(int _index)
	{
		if (0 <= _index && _index < itemCount)
		{
			mCurSelectedItemIndex = _index;
			reCalcItems();
		}
	}



	void Update()
	{
		center.x = -200;
		center.y = mBenchmarkPoint.y;
		center.z = 0;

		if (isMoveToBenchmarkPoint == false)
		{
			Vector3 diff = mBenchmarkPoint - mItems[mCurSelectedItemIndex].transform.localPosition - mContainer.localPosition;
			float dis = isHorizontalOrNot ? diff.x : diff.y;
			float step = dis / 2;
			if (Mathf.Abs(step) > minStep)
			{
				Vector3 pos = mContainer.localPosition;
				if (isHorizontalOrNot)
					pos.x += step;
				else
					pos.y += step;
				mContainer.localPosition = pos;
			}
			else
			{
				isMoveToBenchmarkPoint = false;
			}
		}

		foreach(var item in mItems)
		{
			Vector3 itemPos = item.transform.localPosition + mContainer.localPosition;
			Vector3 diff = mBenchmarkPoint - itemPos;
			//float scale = 1.0f - Mathf.Abs(diff.y) / 1000.0f;
			//item.transform.localScale = new Vector3(scale, scale, scale);
			//float z = Mathf.Abs(diff.y);
			//Vector3 localPos = item.transform.localPosition;
			//localPos.z = z;
			//item.transform.localPosition = localPos;

			float zrotation = Vector3.Angle(new Vector3(center.x, 0, 0), center - itemPos);
			if (diff.y > 0)
				zrotation = -zrotation;
			
			item.transform.localRotation = Quaternion.Euler(0, 0, zrotation);
		}
	}

}
