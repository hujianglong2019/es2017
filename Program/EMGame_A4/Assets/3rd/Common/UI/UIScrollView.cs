using UnityEngine;
using UnityEngine.UI;

using System;
using System.Collections;

public class UIScrollView : MonoBehaviour {

	public GameObject goItem;
	public int gap = 10;

	public int itemCount = 3;

	public bool isEndlessMode = true;
	//更新 scrollview 中元素的内容
	//public Func<int, GameObject, int> scrollUpdateItemCallback;
	public delegate int LoadScrollViewItem(int _index, GameObject _go, bool isInit = false);
	public LoadScrollViewItem scrollUpdateItemCallback;

	public bool isHorizontalOrNot = false;

	protected ScrollRect mScroll;

	protected RectTransform mScrollView;
	protected RectTransform mContainer;

	protected GameObject[] mItems;

	protected int mCur = -1;
	protected bool mTouchBottom = false;
	protected bool mTouchTop = false;
	protected bool mCannotMove = false;

	public static Vector2 HorizontalScrollItemPivot = new Vector2(0.0f, 0.5f);
	public static Vector2 VerticalScrollItemPivot = new Vector2(0.5f, 1.0f);

	public void changePivot(Vector2 _old, Vector2 _new, RectTransform _rtf)
	{
		float diffx = _old.x - _new.x;
		float diffy = _old.y - _new.y;

		Vector3 pos = _rtf.localPosition;
		pos.x -= diffx * _rtf.rect.width;
		pos.y -= diffy * _rtf.rect.height;
		_rtf.localPosition = pos;
		_rtf.pivot = _new;
	}

	protected virtual void initScrollRect()
	{
		mScroll = this.gameObject.GetComponent<ScrollRect>();
		if (null == mScroll)
		{
			mScroll = this.gameObject.AddComponent<ScrollRect>();
		}

		mScrollView = mScroll.transform as RectTransform;

		mScroll.movementType = ScrollRect.MovementType.Elastic;
		mScroll.vertical = !isHorizontalOrNot;
		mScroll.horizontal = isHorizontalOrNot;
		RectTransform rtf = mScroll.transform as RectTransform;
		changePivot(rtf.pivot, isHorizontalOrNot ? HorizontalScrollItemPivot : VerticalScrollItemPivot, rtf);
	}

	protected virtual void calcContainerSize()
	{
		initItemsPos();

		//if (mScrollView.rect.width > mContainer.rect.width)
		//{
		//	mContainer.sizeDelta = new Vector2(mScrollView.rect.width, mContainer.rect.height);
		//}

		//if (mScrollView.rect.height < mContainer.rect.height)
		//	mContainer.sizeDelta = new Vector2(mContainer.rect.width, mScrollView.rect.height);
		mContainer.sizeDelta = mScrollView.sizeDelta;

		Vector2 size = mContainer.rect.size;
		foreach (var item in mItems)
		{
			if (!item.activeSelf)
			{
				mCannotMove = true;
				continue;
			}
			RectTransform rtf = item.transform as RectTransform;
			if (isHorizontalOrNot && Mathf.Abs(rtf.localPosition.x) > size.x)
			{
				size.x = Mathf.Abs(rtf.localPosition.x) + rtf.rect.width;
			}
			else if (!isHorizontalOrNot && Mathf.Abs(rtf.localPosition.y) > size.y)
				size.y = Mathf.Abs(rtf.localPosition.y) + rtf.rect.height;
		}
		mContainer.sizeDelta = size;
	}

	protected virtual void initItems()
	{
		if (null != goItem && 0 < itemCount)
		{
			mItems = new GameObject[itemCount];

			for (int i = 0; i < itemCount; i++)
			{
				mItems[i] = GameObject.Instantiate(goItem);
			}
		}

		if (null != mScroll.content)
		{
			if (this.gameObject != mScroll.content.parent.gameObject)
				mScroll.content.parent = this.gameObject.transform;
			mContainer = mScroll.content;

			if (null == mItems && 0 != mContainer.childCount)
			{
				if (itemCount < mContainer.childCount)
				{
					//mItemCount = mContainer.childCount;
					for (int i = itemCount; i < mContainer.childCount; i++)
						Destroy(mContainer.GetChild(i).gameObject);
				}
					
				mItems = new GameObject[itemCount];
				for (int i = 0; i < itemCount; i++)
				{
					if (i < mContainer.childCount)
						mItems[i] = mContainer.GetChild(i).gameObject;
					else
						mItems[i] = GameObject.Instantiate(mContainer.GetChild(mContainer.childCount - 1).gameObject);
				}
			}
		}
		else
		{
			if (null != mItems)
			{
				foreach (var item in mItems)
					if (null != item)
						Destroy(item);
				mItems = null;
			}
		}

		if (null == mItems)
			itemCount = 0;

	}

	protected virtual void initItemsPos()
	{
		Vector3 localScale = Vector3.zero;
		Vector3 nextPos = Vector3.zero;
		for(int i = 0; i < itemCount; i++)
		{
			RectTransform rtf = mItems[i].transform as RectTransform;

			localScale = rtf.localScale;
			rtf.SetParent(mContainer);
			rtf.localScale = localScale;

			rtf.anchoredPosition = isHorizontalOrNot ? HorizontalScrollItemPivot : VerticalScrollItemPivot;
			changePivot(rtf.pivot, rtf.anchoredPosition, rtf);
			Vector3 pos = rtf.localPosition;
			pos.x = nextPos.x;
			pos.y = nextPos.y;
			pos.z = nextPos.z;
			rtf.localPosition = pos;

			nextPos.x = isHorizontalOrNot ? nextPos.x + rtf.rect.width + gap : 0;
			nextPos.y = isHorizontalOrNot ? 0 : nextPos.y - rtf.rect.height - gap;
		}
	}

	protected virtual void loadFirstScrollItem(int _count)
	{
		if (null != scrollUpdateItemCallback)
		{
			for (int i = 0; i < _count; i++)
				if (0 >= scrollUpdateItemCallback(i, mItems[i], true))
				{
					mItems[i].SetActive(false);
					mCannotMove = true;
				}
		}
		else
			mCannotMove = true;
	}

	void Awake()
	{
		initScrollRect();

		initItems();
	}

	// Use this for initialization
	void Start () {
		if (0 < itemCount)
		{
			loadFirstScrollItem(itemCount);
			calcContainerSize();

			mCur = itemCount - 1;
			if (isHorizontalOrNot)
				mScroll.onValueChanged.AddListener(onHorizontalScrollUpdate);
			else
				mScroll.onValueChanged.AddListener(onVerticalScrollUpdate);

			mTouchBottom = false;
			mTouchTop = false;
		}
		
	}

	public virtual void onHorizontalScrollUpdate(Vector2 _v2)
	{
		if (mCannotMove)
			return;

		// 向右滚处理
		int curIndex = mCur % itemCount;
		RectTransform cur = mItems[curIndex].transform as RectTransform;

		int first = (curIndex + 1) % itemCount;
		RectTransform firstItem = mItems[first].transform as RectTransform;
		while (firstItem.localPosition.x /*- firstItem.rect.width*/ + mContainer.localPosition.x > 0
			&& !mTouchTop)
		{
			Vector3 pos = cur.localPosition;
			pos.x = firstItem.localPosition.x - firstItem.rect.width - gap;
			if (pos.x > -0.1f)
			{
				if (isEndlessMode && null != scrollUpdateItemCallback && 0 <= mCur - itemCount)
					scrollUpdateItemCallback(mCur - itemCount, cur.gameObject);

				cur.localPosition = pos;
				--mCur;
				mTouchBottom = false;

				curIndex = mCur % itemCount;
				cur = mItems[curIndex].transform as RectTransform;

				first = (curIndex + 1) % itemCount;
				firstItem = mItems[first].transform as RectTransform;
			}
			else
				mTouchTop = true;

		}

		//向左滚处理
		curIndex = mCur % itemCount;
		cur = mItems[curIndex].transform as RectTransform;
		while (mContainer.localPosition.x * -1 + mScrollView.rect.width > cur.localPosition.x
			&& !mTouchBottom)
		{
			int next = (curIndex + 1) % itemCount;
			Transform nextItem = mItems[next].transform;
			Vector3 pos = nextItem.localPosition;
			pos.x = cur.localPosition.x + cur.rect.width + gap;

			if (isEndlessMode && null != scrollUpdateItemCallback)
			{
				if (0 >= scrollUpdateItemCallback(mCur + 1, nextItem.gameObject))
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
				nextItem.localPosition = pos;
				++mCur;
				mTouchTop = false;

				curIndex = mCur % itemCount;
				cur = mItems[curIndex].transform as RectTransform;
			}

			else
				mTouchBottom = true;
		}
	}

	public virtual void onVerticalScrollUpdate(Vector2 _v2)
	{

		if (mCannotMove)
			return;

		// 向上滚处理
		int curIndex = mCur % itemCount;
		RectTransform cur = mItems[curIndex].transform as RectTransform;

		int first = (curIndex + 1) % itemCount;
		RectTransform firstItem = mItems[first].transform as RectTransform;
		while (firstItem.localPosition.y /*- firstItem.rect.height*/ + mContainer.localPosition.y < 0
			&& ! mTouchTop)
		{
			Vector3 pos = cur.localPosition;
			pos.y = firstItem.localPosition.y + firstItem.rect.height + gap;
			if (pos.y <= 0.1f)
			{
				if (isEndlessMode && null != scrollUpdateItemCallback && 0 <= mCur - itemCount)
					scrollUpdateItemCallback(mCur - itemCount, cur.gameObject);

				cur.localPosition = pos;
				--mCur;
				mTouchBottom = false;

				curIndex = mCur % itemCount;
				cur = mItems[curIndex].transform as RectTransform;
				first = (curIndex + 1) % itemCount;
				firstItem = mItems[first].transform as RectTransform;
			}
			else
				mTouchTop = true;
			
		}

		//向下滚处理
		curIndex = mCur % itemCount;
		cur = mItems[curIndex].transform as RectTransform;
		while (cur.localPosition.y + mContainer.localPosition.y + mScrollView.rect.height > 0
			&& ! mTouchBottom)
		{
			int next = (curIndex + 1) % itemCount;
			Transform nextItem = mItems[next].transform;
			Vector3 pos = nextItem.localPosition;
			pos.y = cur.localPosition.y - cur.rect.height - gap;

			if (isEndlessMode && null != scrollUpdateItemCallback)
			{
				if (0 >= scrollUpdateItemCallback(mCur + 1, nextItem.gameObject))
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
				nextItem.localPosition = pos;
				++mCur;
				mTouchTop = false;

				curIndex = mCur % itemCount;
				cur = mItems[curIndex].transform as RectTransform;

			} 
			else
				mTouchBottom = true;

			
		}
	}
}
