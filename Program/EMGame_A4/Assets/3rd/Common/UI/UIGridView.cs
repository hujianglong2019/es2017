using UnityEngine;
using System.Collections;

public class UIGridView : UIScrollView
{
	public float columnGap = 5.0f;

	public int itemColumnCount = 3;
	public int itemRowCount = 4;

	protected bool[] mIsShowItems;

	protected override void initItems()
	{
		if (itemColumnCount <= 0 && itemRowCount <= 0)
			itemCount = 0;
		else
		{
			itemCount = itemColumnCount * itemRowCount;
			mIsShowItems = new bool[itemColumnCount];
		}
			

		base.initItems();
	}

	protected override void initItemsPos()
	{
		Vector2 nextPos = Vector2.zero;

		for (int i = 0; i < itemCount; i += itemColumnCount)
		{

			RectTransform backward = mItems[i + itemColumnCount / 2].transform as RectTransform;
			RectTransform forward = mItems[i + (itemColumnCount - 1) / 2].transform as RectTransform;

			setItemLocalTransformInfoExcludePos(backward);
			setItemLocalTransformInfoExcludePos(forward);

			backward.localPosition = new Vector3(0.0f, 0.0f, backward.localPosition.z);
			forward.localPosition = new Vector3(0.0f, 0.0f, forward.localPosition.z);

			Vector3 pos = backward.localPosition;
			pos.x += isHorizontalOrNot ? nextPos.x : (backward.rect.width + columnGap) / 2 ;
			pos.y += isHorizontalOrNot ? (backward.rect.height + columnGap) / 2 : nextPos.y;
			backward.localPosition = pos;

			pos = forward.localPosition;
			pos.x += isHorizontalOrNot ? nextPos.x : (forward.rect.width + columnGap) / -2.0f;
			pos.y += isHorizontalOrNot ? (forward.rect.height + columnGap) / -2.0f : nextPos.y;
			forward.localPosition = pos;

			if (forward == backward)
			{
				if (isHorizontalOrNot)
					pos.x /= 2.0f;
				else
					pos.y /= 2.0f;
				forward.localPosition = pos;
			}

			initItemPosDependentOnLastPos(mItems, i + itemColumnCount / 2, (itemColumnCount - 1) / 2, 1);
			initItemPosDependentOnLastPos(mItems, i + (itemColumnCount - 1) / 2, (itemColumnCount - 1) / 2, -1);

			nextPos.x = isHorizontalOrNot ? nextPos.x + forward.rect.width + gap : 0;
			nextPos.y = isHorizontalOrNot ? 0 : nextPos.y - forward.rect.height - gap;
		}
	}

	void initItemPosDependentOnLastPos(GameObject[] _items, int _lastPos, int _count, int _ratio)
	{
		if (_count <= 0)
			return;

		if (_ratio < 0)
			_ratio = -1;
		else
			_ratio = 1;

		RectTransform last = _items[_lastPos].transform as RectTransform;
		RectTransform next = _items[_lastPos + _ratio].transform as RectTransform;

		setItemLocalTransformInfoExcludePos(next);
		Vector3 pos = next.localPosition;
		pos.x = isHorizontalOrNot ? last.localPosition.x 
			: last.localPosition.x + ((last.rect.width + next.rect.width) / 2.0f + columnGap) * _ratio;
		pos.y = isHorizontalOrNot ? last.localPosition.y + ((last.rect.height + next.rect.height) / 2.0f + columnGap) * _ratio
			: last.localPosition.y;
		next.localPosition = pos;

		initItemPosDependentOnLastPos(_items, _lastPos + _ratio, --_count, _ratio);
	}

	void setItemLocalTransformInfoExcludePos(RectTransform _rtf)
	{
		Vector3 localScale = _rtf.localScale;
		_rtf.SetParent(mContainer);
		_rtf.localScale = localScale;

		_rtf.anchoredPosition = isHorizontalOrNot ? HorizontalScrollItemPivot : VerticalScrollItemPivot;
		changePivot(_rtf.pivot, _rtf.anchoredPosition, _rtf);
	}


	public override void onHorizontalScrollUpdate(Vector2 _v2)
	{

		if (mCannotMove)
			return;

		Vector3 pos = Vector3.zero;
		Vector3 localPos = Vector3.zero;

		// 向右滚处理
		int curIndex = mCur % itemCount;
		RectTransform cur = mItems[curIndex].transform as RectTransform;

		int first = (curIndex + itemColumnCount) % itemCount;
		RectTransform firstItem = mItems[first].transform as RectTransform;
		while (firstItem.localPosition.x /*- firstItem.rect.width*/ + mContainer.localPosition.x > 0
			&& !mTouchTop)
		{
			pos = cur.localPosition;
			pos.x = firstItem.localPosition.x - firstItem.rect.width - gap;
			if (pos.x > -0.1f)
			{
				if (isEndlessMode && null != scrollUpdateItemCallback && 0 <= mCur - itemCount)
				{
					for (int i = 0; i < itemColumnCount; i++)
					{
						scrollUpdateItemCallback(mCur - itemCount - i, mItems[curIndex - i]);
						mItems[curIndex - i].SetActive(true);
					}	
				}

				for (int i = 0; i < itemColumnCount; i++)
				{
					localPos = mItems[curIndex - i].transform.localPosition;
					localPos.x = pos.x;
					mItems[curIndex - i].transform.localPosition = localPos;
				}

				mCur -= itemColumnCount;
				mTouchBottom = false;

				curIndex = mCur % itemCount;
				cur = mItems[curIndex].transform as RectTransform;

				first = (curIndex + itemColumnCount) % itemCount;
				firstItem = mItems[first].transform as RectTransform;
			}
			else
				mTouchTop = true;

		}

		//向左滚处理
		int next;
		Transform nextItem;
		bool hasNextRow = false;

		curIndex = mCur % itemCount;
		cur = mItems[curIndex].transform as RectTransform;
		while (mContainer.localPosition.x * -1.0f + mScrollView.rect.width > cur.localPosition.x
			&& !mTouchBottom)
		{
			next = (curIndex + itemColumnCount) % itemCount;
			nextItem = mItems[next].transform;
			pos = nextItem.localPosition;
			pos.x = cur.localPosition.x + cur.rect.width + gap;

			if (isEndlessMode && null != scrollUpdateItemCallback)
			{
				hasNextRow = false;

				for (int i = 0; i < itemColumnCount; i++)
				{
					if (scrollUpdateItemCallback(mCur + itemColumnCount - i, mItems[next - i]) > 0)
					{
						mIsShowItems[i] = true;
						hasNextRow = true;
					}
					else
						mIsShowItems[i] = false;
				}

				if (! hasNextRow)
				{
					Vector2 size = mContainer.rect.size;
					size.x = Mathf.Abs(cur.localPosition.x) + cur.rect.width;
					mContainer.sizeDelta = size;
				}
				else
				{
					if (Mathf.Abs(pos.x) + cur.rect.width >= mContainer.rect.width)
					{
						Vector2 size = mContainer.rect.size;
						size.x = Mathf.Abs(pos.x) + cur.rect.width;
						mContainer.sizeDelta = size;
					}
				}
			}

			if (Mathf.Abs(pos.x) < mContainer.rect.width)
			{
				for (int i = 0; i < itemColumnCount; i++)
				{
					localPos = mItems[next - i].transform.localPosition;
					localPos.x = pos.x;
					mItems[next - i].transform.localPosition = localPos;
					mItems[next - i].SetActive(mIsShowItems[i]);
				}

				nextItem.localPosition = pos;
				mCur += itemColumnCount;
				mTouchTop = false;

				curIndex = mCur % itemCount;
				cur = mItems[curIndex].transform as RectTransform;
			}

			else
				mTouchBottom = true;
		}
	}

	public override void onVerticalScrollUpdate(Vector2 _v2)
	{
		if (mCannotMove)
			return;

		Vector3 localPos = Vector3.zero;
		Vector3 pos = Vector3.zero;

		// 向上滚处理
		int curIndex = mCur % itemCount;
		RectTransform cur = mItems[curIndex].transform as RectTransform;

		int first = (curIndex + itemColumnCount) % itemCount;
		RectTransform firstItem = mItems[first].transform as RectTransform;
		while (firstItem.localPosition.y /*- firstItem.rect.height*/ + mContainer.localPosition.y < 0
			&& !mTouchTop)
		{
			pos = cur.localPosition;
			pos.y = firstItem.localPosition.y + firstItem.rect.height + gap;
			if (pos.y <= 0.1f)
			{
				if (isEndlessMode && null != scrollUpdateItemCallback && 0 <= mCur - itemCount)
				{
					for (int i = 0; i < itemColumnCount; i++)
					{
						scrollUpdateItemCallback(mCur - itemCount - i, mItems[curIndex - i]);
						mItems[curIndex - i].SetActive(true);
					}
				}

				for (int i = 0; i < itemColumnCount; i++)
				{
					localPos = mItems[curIndex - i].transform.localPosition;
					localPos.y = pos.y;
					mItems[curIndex - i].transform.localPosition = localPos;
				}
				mCur -= itemColumnCount;
				mTouchBottom = false;

				curIndex = mCur % itemCount;
				cur = mItems[curIndex].transform as RectTransform;
				first = (curIndex + itemColumnCount) % itemCount;
				firstItem = mItems[first].transform as RectTransform;
			}
			else
				mTouchTop = true;

		}

		//向下滚处理
		int next;
		Transform nextItem;
		bool hasNextRow = false;

		curIndex = mCur % itemCount;
		cur = mItems[curIndex].transform as RectTransform;
		while (cur.localPosition.y + mContainer.localPosition.y + mScrollView.rect.height > 0
			&& !mTouchBottom)
		{
			next = (curIndex + itemColumnCount) % itemCount;
			nextItem = mItems[next].transform;
			pos = nextItem.localPosition;
			pos.y = cur.localPosition.y - cur.rect.height - gap;

			if (isEndlessMode && null != scrollUpdateItemCallback)
			{
				hasNextRow = false;

				for (int i = 0; i < itemColumnCount; i++)
				{
					if (scrollUpdateItemCallback(mCur + itemColumnCount - i, mItems[next - i]) > 0)
					{
						mIsShowItems[i] = true;
						hasNextRow = true;
					}
					else
						mIsShowItems[i] = false;
				}

				if (!hasNextRow)
				{
					Vector2 size = mContainer.rect.size;
					size.y = Mathf.Abs(cur.localPosition.y) + cur.rect.height;
					mContainer.sizeDelta = size;
				}
				else
				{
					if (Mathf.Abs(pos.y) + cur.rect.height >= mContainer.rect.height)
					{
						Vector2 size = mContainer.rect.size;
						size.y = Mathf.Abs(pos.y) + cur.rect.height;
						mContainer.sizeDelta = size;
					}
				}
			}

			if (Mathf.Abs(pos.y) <= mContainer.rect.height)
			{
				for (int i = 0; i < itemColumnCount; i++)
				{
					localPos = mItems[next - i].transform.localPosition;
					localPos.y = pos.y;
					mItems[next - i].transform.localPosition = localPos;
					mItems[next - i].SetActive(mIsShowItems[i]);
				}

				mCur += itemColumnCount;
				mTouchTop = false;

				curIndex = mCur % itemCount;
				cur = mItems[curIndex].transform as RectTransform;

			}
			else
				mTouchBottom = true;


		}
	}
}
