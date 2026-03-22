using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;

/// <summary>
/// 由于继承 ScrollRect 之后自身的 public 对象不会显示在 Inspector 界面上, 所以使用
/// UICustomScrollRect + UIScrollRect(继承自 ScrollRect)
/// </summary>
public class UICustomScrollRect : MonoBehaviour
{
	//[SerializeField]
	private float mMaxSpeedOfScroll = 0.0f;
	//[SerializeField]
	private float mMaxVelocity = 0.0f;

	/// <summary>
	/// 暂时不使用限制速度上限功能, 之前测试的上限大概是 17K, 
	/// </summary>
	private const float cScrollViewSpeedLimit = 17000.0f;

	protected static Vector2 sScrollItemPivot_Horizontal = new Vector2(0.0f, 0.0f);
	protected static Vector2 sScrollItemPivot_Vertical = new Vector2(0.0f, 1.0f);

	protected static Vector2 sScrollCoefficient_Horizontal = new Vector2(1.0f, 0.0f);
	protected static Vector2 sScrollCoefficient_Vertical = new Vector2(0.0f, 1.0f);

	protected static Vector2 sScrollSignedCoefficient_Horizontal = new Vector2(1.0f, 0.0f);
	protected static Vector2 sScrollSignedCoefficient_Vertical = new Vector2(0.0f, -1.0f);

	protected static Vector2 sScrollMinGap = new Vector2(-0.1f, 0.1f);

	public float gap = 10;
	public int itemCount = 3;

	public GameObject goItem = null;
	protected RectTransform[] mItems = null;

	public bool customContainerPos = false;

	protected UIScrollRect mScrollRect = null;

#if UICUSTOMSCROLLRECT_DEBUG
	[SerializeField]
#endif
	protected RectTransform mScrollView = null;
#if UICUSTOMSCROLLRECT_DEBUG
	[SerializeField]
#endif
	protected RectTransform mContainer = null;

	//回调
	public delegate bool LoadScrollViewItem(int _index, GameObject _go, bool _isInit = false);
	protected LoadScrollViewItem scrollUpdateItemCallback = null;
	protected string scrollUpdateItemCallbackInLua = string.Empty;

#if UICUSTOMSCROLLRECT_DEBUG
	[SerializeField]
#endif
	protected int mCurId = -1;
	protected bool mTouchBottom = false;
	protected bool mTouchTop = false;
	protected bool mCannotMove = false;

	protected bool mIsDuringDrag = false;
	protected Vector3 mContainerLastlp = Vector3.zero;
	protected float mContainerMovele = 0.0f;

	protected Vector2 mScrollItemPivot = sScrollItemPivot_Horizontal;
	protected Vector2 mScrollCoefficient = Vector2.zero;
	protected Vector2 mScrollSignedCoefficient = Vector2.zero;

#if UICUSTOMSCROLLRECT_DEBUG
	[SerializeField]
#endif
	/// <summary>
	/// 计算 scrollview 的 pivot 设置导致的差值, container localPosition 位置不对的问题
	/// </summary>
	protected float mContainerLerpByPivot = 0.0f;

#if UICUSTOMSCROLLRECT_DEBUG
	[SerializeField]
#endif
	/// <summary>
	/// 用于计算的 scrollview 显示大小
	/// </summary>
	protected float mScrollViewRectForCalc = 0.0f;

	/// <summary>
	/// 预设 item 的大小
	/// </summary>
	protected Vector2 mPreItemSize;

	protected virtual void Start()
	{
        reloadView();

    }

	protected virtual void LateUpdate()
	{

		//if (0 != mScrollRect.velocity.x || 0 != mScrollRect.velocity.y)
		//	DebugManager.DebugWarning("speed: " + mScrollRect.velocity.ToStringJson());

		if (!mIsDuringDrag)
		{
			//mContainerLastlp = mContainerLastlp - mContainer.localPosition;
			//mContainerMovele = mContainerLastlp.magnitude;
			//mContainerLastlp = mContainer.localPosition;

			//if (mContainerMovele > mScrollRect.scrollSensitivity)
			//{
			//	moveScrollView();
			//}
		}
	}

	public void CalcRealScrollViewSize()
	{
		bool calcWidth = mScrollCoefficient.x != 0;
		bool calcHeight = mScrollCoefficient.y != 0;
		Vector2 diff = Vector2.zero;
		RectTransform rtf = mScrollView;

		while((calcWidth || calcHeight) && null != rtf)
		{
			Canvas c = rtf.GetComponent<Canvas>();
			if (rtf.anchorMin == rtf.anchorMax
				|| (rtf.anchorMin.x == rtf.anchorMax.x && calcWidth)
				|| (rtf.anchorMin.y == rtf.anchorMax.y && calcHeight)
				|| null != c)
			{
				//diff *= -1;
				//diff += rtf.rect.size;
				CanvasScaler cs = rtf.GetComponent<CanvasScaler>();
					
                if (null != cs && CanvasScaler.ScaleMode.ScaleWithScreenSize ==  cs.uiScaleMode)
				{
					diff += cs.referenceResolution;
				}
				else if (null != c && null != cs 
					&& CanvasScaler.ScaleMode.ConstantPixelSize == cs.uiScaleMode
					&& RenderMode.WorldSpace != c.renderMode)
				{
					diff += c.pixelRect.size / cs.scaleFactor;
				}
				else if (null != c && null != cs 
					&& CanvasScaler.ScaleMode.ConstantPhysicalSize == cs.uiScaleMode)
				{
					diff.x = cs.defaultSpriteDPI;
					diff.y = cs.fallbackScreenDPI;
				}
				else
				{
					diff += rtf.sizeDelta;
				}
				mScrollViewRectForCalc = diff.dot(mScrollCoefficient);
				calcHeight = false;
				calcWidth = false;
				continue;
			}
			else
			{
				//diff += rtf.rect.size;
				diff += rtf.sizeDelta;
			}
			//else if (rtf)
			rtf = (RectTransform)rtf.parent;
		}
	}

	protected virtual bool initParams()
	{
		mCannotMove = false;
		mTouchTop = false;
		mTouchBottom = false;

		mScrollRect = gameObject.GetComponent<UIScrollRect>();
		mScrollRect.MoveCallbacker = OnMove;
		//mScrollRect._dragBeginCallbacker = OnBeginDrag;
		//mScrollRect._dragEndCallbacker = OnEndDrag;
		//mScrollRect._dragCallbacker = OnDrag;

		mContainer = mScrollRect.content;
		mScrollView = mScrollRect.ViewRect();

		if (null == goItem || null == mContainer)
		{
			mCannotMove = true;
			return false;
		}

		mScrollRect.vertical = !mScrollRect.horizontal;
		mScrollItemPivot = mScrollRect.horizontal ? sScrollItemPivot_Horizontal : sScrollItemPivot_Vertical;
		mScrollCoefficient = mScrollRect.horizontal ? sScrollCoefficient_Horizontal : sScrollCoefficient_Vertical;
		mScrollSignedCoefficient = mScrollRect.horizontal ? sScrollSignedCoefficient_Horizontal : sScrollSignedCoefficient_Vertical;

		//CalcRealScrollViewSize();

		Vector2 v2 = mScrollView.pivot;
		v2 -= mScrollItemPivot;
		mContainerLerpByPivot = v2.dot(mScrollCoefficient);
		mContainerLerpByPivot *= mScrollViewRectForCalc;

		return true;
	}
	/// <summary>
	/// 开始显示 scrollview
	/// </summary>
	public virtual void startLoadView()
	{
		if (!initParams())
		{
			DebugManager.DebugError("CustomScrollRect, goItem is null");
			return;
		}

		mContainer.changePivot(mScrollItemPivot);

		initItems();
	}

	/// <summary>
	/// 重新载入
	/// </summary>
	public virtual void reloadView()
	{
		if (!initParams())
		{
			DebugManager.DebugError("CustomScrollRect, goItem is null");
			return;
		}
			
		if (null != mItems)
		{
			foreach(var goTf in mItems)
			{
				GameObject.DestroyImmediate(goTf.gameObject);
			}
		}
		mItems = null;

		if(!customContainerPos)
			mContainer.anchoredPosition = Vector2.zero;

		startLoadView();
	}



	/// <summary>
	/// 重载当前界面上的 item, 通过回调的方式
	/// 统一处理 item 增加和删除这两种情况(当且仅当 item 大小都是统一
	/// , 获得发生变化的当前第一项之后的item)
	/// </summary>
	public virtual bool ReloadItems()
	{
		if (null == mItems || mCurId < 0 || itemCount <= 0)
			return false;

		if (mCurId < itemCount - 1)
			mCurId = itemCount - 1;

		int index = 0;
		int update_count = 0;
		for (index = 0; index < itemCount; ++index)
		{
			if (0 < (update_count = invokeUpdateItemCallback(mCurId - itemCount + 1 + index)))
			{
				if (0 != index)
					loadNextItem((mCurId - itemCount + 1 + index - 1) % itemCount
						, (mCurId - itemCount + 1 + index) % itemCount, update_count);
				mItems[(mCurId - itemCount + 1 + index) % itemCount].gameObject.SetActive(true);
			}
			else
			{
				break;
			}
		}

		// 全部数据更新完成, 计算 container 长度
		if (index == itemCount)
		{
			calcContainerSize(mItems[mCurId % itemCount]);
			mCannotMove = false;
            return true;
		}

		/*
			* 下面处理的是两种情况
			* 1. 当前更新的 item index < itemCount, 隐藏剩下的 item, 并计算 container 长度
			* 2. 将剩下的 item 将其位置设置为 mCurId - itemCount + 1 之前的 item
			* */
		if (mCurId == itemCount - 1)
		{
			mCannotMove = true;
			for (int i = index; i < itemCount; ++i)
				mItems[(mCurId - itemCount + 1 + i) % itemCount].gameObject.SetActive(false);
			if (0 == index)
				mContainer.sizeDelta = mPreItemSize.Multiple(mScrollSignedCoefficient);
			else
				calcContainerSize(mItems[(mCurId - itemCount + 1 + index - 1) % itemCount]);
		}
		else
		{
			int last_curid = mCurId;
			mCurId = mCurId - itemCount + 1 + index - 1;
			while (last_curid > mCurId && last_curid - itemCount >= 0)
			{
				// 最上面的一定会成功, 这个是 scroll 能用的准则
				update_count = invokeUpdateItemCallback(last_curid - itemCount);
				mItems[(last_curid-itemCount) % itemCount].gameObject.SetActive(true);
				loadPreItem((last_curid - itemCount + 1) % itemCount
					, (last_curid - itemCount) % itemCount, update_count);
				--last_curid;
			}

			while (last_curid > mCurId)
			{
				mCannotMove = true;
				mItems[last_curid % itemCount].gameObject.SetActive(false);
				--last_curid;
			}

			calcContainerSize(mItems[mCurId % itemCount]);
		}

		return true;
	}

	/**
		* 删除该对象通过数据层先删除该对象, 然后重新刷新该点
		* */
	public virtual bool removeItem(int _itemIndex)
	{
		if (_itemIndex > mCurId || _itemIndex < 0 || _itemIndex < mCurId - itemCount)
			return false;

		int lastCurId = mCurId;
		int removeIndex = _itemIndex % itemCount;
		RectTransform _needRemoveRtf = mItems[removeIndex];
		Vector2 size = _needRemoveRtf.sizeDelta;
		Vector3 pos = Vector3.zero;

		int i = _itemIndex;
		while(i <= mCurId)
		{
			int count = invokeUpdateItemCallback(i);
			if (count > 0)
			{
				if (i != _itemIndex)
				{
					loadNextItem((i - 1) % itemCount, i % itemCount, count);
				}
			}
			else
				break;
			++i;
		}
			
		if (i <= mCurId)
		{
			if (i >= itemCount)
				mCurId = i - 1;
			else
			{
				// 删除只剩下
				mCurId = itemCount - 1;
				mCannotMove = true;

				mItems[i % itemCount].gameObject.SetActive(false);
				if (i <= 0)
				{
					mContainer.sizeDelta = mPreItemSize.Multiple(mScrollSignedCoefficient);
				}
				else
				{
					calcContainerSize(mItems[(i - 1) % itemCount]);
				}
				return true;
			}
		}
		else
		{
			// 设置 container 长度
			calcContainerSize(mItems[mCurId % itemCount]);
			return true;
		}

		// 这边处理最后一项到最前面一块
		if (lastCurId >= itemCount)
		{
			int count = invokeUpdateItemCallback(lastCurId - itemCount);
			if (count > 0)
			{
				loadPreItem((lastCurId - itemCount + 1) % itemCount
					, (lastCurId - itemCount) % itemCount, count);
			}
		}

		// 设置 container 长度
		calcContainerSize(mItems[mCurId % itemCount]);

		return true;
	}

	protected virtual void calcContainerSize(RectTransform _lastRtf)
	{
		Vector2 containersz = mContainer.sizeDelta;
		RectTransform cur = _lastRtf;
		Vector2 reverCoefficient = mScrollCoefficient.reverse();

		Vector2 pos = Vector2.zero;
		pos.x = cur.localPosition.x + (cur.rect.width) * mScrollSignedCoefficient.x;
		pos.y = cur.localPosition.y + (cur.rect.height) * mScrollSignedCoefficient.y;

		//float containerle = containersz.dot(mScrollCoefficient);
		//float curItemle = pos.dot(mScrollCoefficient);

		//if (curItemle.abs() > containerle)
		{
			containersz.x = pos.x * mScrollSignedCoefficient.x + mScrollView.sizeDelta.x 
				* reverCoefficient.x;
			containersz.y = pos.y * mScrollSignedCoefficient.y + mScrollView.sizeDelta.y
				* reverCoefficient.y;
			mContainer.sizeDelta = containersz;
		}
	}

	protected virtual void initItems()
	{
		Vector2 initPos = calcPreItemSize();
		Vector3 localScale = Vector3.zero;

		mItems = new RectTransform[itemCount];
		//bool isAllItemActive = true;
		int activedItem = 0;

		for (int i = 0; i < itemCount; i++)
		{
			mItems[i] = GameObject.Instantiate(goItem).transform as RectTransform;

			localScale = mItems[i].localScale;
			mItems[i].SetParent(mContainer);
			mItems[i].localScale = localScale;
			mItems[i].localRotation = Quaternion.identity;
			mItems[i].localPosition = Vector3.zero;
			mItems[i].gameObject.SetActive(true);
			activedItem += invokeUpdateItemCallback(i, true);
		}

		if (activedItem != itemCount)
		{
			mCannotMove = true;
			// 不显示初始化返回 false item
			for (int i = activedItem; i < itemCount; i++)
				mItems[i].gameObject.SetActive(false);
		}

		initItemsPos(initPos);
	}

	/// <summary>
	/// 计算预设前排的 size
	/// </summary>
	/// <returns></returns>
	protected virtual Vector2 calcPreItemSize()
	{
		mPreItemSize = Vector2.zero;
		RectTransform rtf;

		for (int i = 0; i < mContainer.childCount; i++)
		{
			rtf = mContainer.GetChild(i) as RectTransform;

			//mPreItemSize.x = rtf.localPosition.x + rtf.sizeDelta.x;
			//mPreItemSize.y = rtf.localPosition.y - rtf.sizeDelta.y;
			if (mPreItemSize.x < rtf.localPosition.x + rtf.sizeDelta.x)
				mPreItemSize.x = rtf.localPosition.x + rtf.sizeDelta.x;

			if (mPreItemSize.y > rtf.localPosition.y - rtf.sizeDelta.y)
				mPreItemSize.y = rtf.localPosition.y - rtf.sizeDelta.y;
		}

		//mPreItemSize += sScrollMinGap;
		if (mPreItemSize.magnitude > 0.0f)
			mPreItemSize += mScrollSignedCoefficient * gap;
		mPreItemSize = mPreItemSize.Multiple(mScrollCoefficient);
		return mPreItemSize;
	}

	protected virtual void initItemsPos(Vector2 _startPos)
	{
		Vector2 pivot = mScrollItemPivot;
		Vector2 coefficient = mScrollSignedCoefficient;
		_startPos = _startPos.Multiple(mScrollCoefficient);

		foreach (var item in mItems)
		{
			item.changePivot(pivot);

			if (!item.gameObject.activeSelf)
				continue;
				
			item.localPosition = _startPos;
			_startPos += coefficient.Multiple(item.sizeDelta);
			_startPos += gap * coefficient;
		}
		_startPos -= gap * coefficient;

		Vector2 oldSize = mScrollView.sizeDelta;
		_startPos = _startPos.Multiple(coefficient);
		coefficient = coefficient.abs();
		coefficient = coefficient.reverse();
		oldSize = oldSize.Multiple(coefficient);

		mContainer.sizeDelta = oldSize + _startPos;

		mCurId = itemCount - 1;
	}

#region 添加回调与调用回调
	public void addUpdateItemCallback(LoadScrollViewItem _callbacker)
	{
		scrollUpdateItemCallbackInLua = string.Empty;
		scrollUpdateItemCallback = _callbacker;
	}

	public void addUpdateItemCallback(string _callbackerInLua)
	{
		scrollUpdateItemCallback = null;
		scrollUpdateItemCallbackInLua = _callbackerInLua;
	}

	public virtual int invokeUpdateItemCallback(int _id, bool _isInit = false)
	{
		int itemIndex = _id % itemCount;
		/*if (null != scrollUpdateItemCallback)
		{
			//mItems[itemIndex].gameObject.SetActive(scrollUpdateItemCallback(_id
			//	, mItems[itemIndex].gameObject, _isInit));
			//return mItems[itemIndex].gameObject.activeSelf ? 1 : 0;
			return scrollUpdateItemCallback(_id, mItems[itemIndex].gameObject, _isInit) ? 1 : 0;
		}
		else if (!string.IsNullOrEmpty(scrollUpdateItemCallbackInLua))
		{
			System.Object[] returner = LuaManager.Instance.CallLuaFunction(scrollUpdateItemCallbackInLua
				, _id, mItems[itemIndex].gameObject, _isInit);

			if (null == returner || 0 == returner.Length)
				return 0;
			else
			{
				//mItems[itemIndex].gameObject.SetActive((bool)returner[0]);
				//return mItems[itemIndex].gameObject.activeSelf ? 1 : 0;
				return (bool)returner[0] ? 1 : 0;
			}
		}*/

		DebugManager.DebugWarning("scrollRect do not have callback");
        return 1;
	}
#endregion

#region 移动事件回调
	protected virtual void OnDrag(PointerEventData eventData)
	{
	}

    protected virtual void OnBeginDrag( PointerEventData eventData)
	{
		mIsDuringDrag = true;
	}

    protected virtual void OnEndDrag(PointerEventData eventData)
	{
		mIsDuringDrag = false;
		mContainerLastlp = mContainer.localPosition;
	}

	/// <summary>
	/// scrollview 移动的回调函数, 其参数 _speed 当前来说没有实际意义, 因为当 
	/// mScrollRect.velocity 的值已经达到 17k 时, _speed 的值才是 1.x 多
	/// </summary>
	/// <param name="_scrollViewTag"></param>
	/// <param name="_speed"></param>
	protected virtual void OnMove(Vector2 _speed)
	{
//			if (mScrollRect.velocity.magnitude > cScrollViewSpeedLimit)
//			{
//				//mScrollRect.velocity *= cScrollViewSpeedLimit / mScrollRect.velocity.magnitude;
//				mScrollRect.velocity = cScrollViewSpeedLimit * mScrollRect.velocity.normalized;
//			}

		if (_speed.magnitude > mMaxSpeedOfScroll)
			mMaxSpeedOfScroll = _speed.magnitude;
		if (mScrollRect.velocity.magnitude > mMaxVelocity)
			mMaxVelocity = mScrollRect.velocity.magnitude;

		moveScrollView();

        Debug.Log("move");
	}
#endregion

#region 移动 scrollView 中的对象形成无线循环
	protected virtual int getNextItemIndex(int _curIndex)
	{
		return (_curIndex + 1) % itemCount;
	}

	protected virtual void moveToPreId()
	{
		mCurId--;   
	}

	/// <summary>
	/// 设置最上面/左边的第一排元素
	/// _curFirstItemIndex 代表 当前第一排元素的下标
	/// _nextFirstItemId 代表 下一轮第一排元素的 id
	/// </summary>
	/// <param name="_curFirstItemIndex"></param>
	/// <param name="_updateItemSuccessCount"></param>
	/// <returns></returns>
	protected virtual bool loadPreItem(int _curFirstItemIndex, int _nextFirstItemId
		, int _updateItemSuccessCount)
	{
		RectTransform firstItem = mItems[_curFirstItemIndex];
		Vector2 pos = Vector2.zero;
		RectTransform cur = mItems[_nextFirstItemId % itemCount];

		pos.x = firstItem.localPosition.x - (cur.rect.width + gap)
					* mScrollSignedCoefficient.x;
		pos.y = firstItem.localPosition.y - (cur.rect.height + gap)
			* mScrollSignedCoefficient.y;
		cur.localPosition = pos;

		return true;
	}

	protected virtual bool loadNextItem(int _curLastItemIndex, int _nextLastItemId
		, int _updateItemSuccessCount)
	{
		Vector2 containersz = mContainer.sizeDelta;

		RectTransform nextItem = mItems[_nextLastItemId % itemCount];
		RectTransform cur = mItems[_curLastItemIndex];

		Vector2 pos = Vector2.zero;
		pos.x = cur.localPosition.x + (cur.rect.width + gap) * mScrollSignedCoefficient.x;
		pos.y = cur.localPosition.y + (cur.rect.height + gap) * mScrollSignedCoefficient.y;

		float containerle = mContainer.sizeDelta.dot(mScrollCoefficient);
		float curItemlp = pos.dot(mScrollCoefficient);
		float itemsz = nextItem.sizeDelta.dot(mScrollCoefficient);

		if (curItemlp.abs() + itemsz > containerle)
		{
			containersz.x = pos.x + (nextItem.rect.width/* + gap*/)
				* mScrollSignedCoefficient.x;
			containersz.y = pos.y * mScrollSignedCoefficient.y
				+ nextItem.rect.height /*+ gap*/;
			mContainer.sizeDelta = containersz;
			containerle = containersz.dot(mScrollCoefficient);
		}
		nextItem.localPosition = pos;

		return true;
	}

	protected virtual void moveToNextId()
	{
		mCurId++;
	}

	protected virtual int getItemBeforeFirstItemId()
	{
		return mCurId - itemCount;
	}

	protected virtual int getItemAfterLastItemId()
	{
		return mCurId + 1;
	}

	protected virtual void moveScrollView()
	{
		//if (mCannotMove)
			//return;
		int curIndex = mCurId % itemCount;
		RectTransform cur = mItems[curIndex];

		//Vector2 containersz = mContainer.sizeDelta;

		//float containerle = containersz.dot(mScrollCoefficient);
		float curItemlp = cur.localPosition.dot(mScrollCoefficient);
		//float viewle = mScrollView.sizeDelta.dot(mScrollCoefficient);
		float containerlp = mContainer.localPosition.dot(mScrollCoefficient);
		containerlp += mContainerLerpByPivot;

        float signed = mScrollSignedCoefficient.sum();
		float toplp = mPreItemSize.dot(mScrollCoefficient);

		// 手指向下/右移动
		int first = getNextItemIndex(curIndex);
		RectTransform firstItem = mItems[first];

		curItemlp = firstItem.localPosition.dot(mScrollCoefficient);

		while ((containerlp + curItemlp) * signed > 0 && !mTouchTop)
		{
			int itemBeforeFirstItemId = getItemBeforeFirstItemId();
			if (toplp + signed * containerlp < 0 && 0 <= itemBeforeFirstItemId)
			{
				int updateItemCount = invokeUpdateItemCallback(itemBeforeFirstItemId);
				loadPreItem(first, itemBeforeFirstItemId, updateItemCount);

				moveToPreId();
				curIndex = mCurId % itemCount;
				cur = mItems[curIndex];

				first = getNextItemIndex(curIndex);
				firstItem = mItems[first];
				curItemlp = firstItem.localPosition.dot(mScrollCoefficient);

				mTouchBottom = false;
			}
			else
				mTouchTop = true;
		}
			
		curIndex = mCurId % itemCount;
		cur = mItems[curIndex];
		curItemlp = cur.localPosition.dot(mScrollCoefficient);
			
		//手指向左/上滚处理
		//while (-1 * (containerlp + curItemlp) * signed + viewle > 0.1f && !mTouchBottom)
		while (-1 * (containerlp + curItemlp) * signed + mScrollViewRectForCalc > 0.1f
				&& !mTouchBottom)
		{
			int itemAfterLastItemId = getItemAfterLastItemId();
			int updateItemCount = invokeUpdateItemCallback(itemAfterLastItemId);
			if (0 < updateItemCount)
			{
				loadNextItem(curIndex, itemAfterLastItemId, updateItemCount);
					
				moveToNextId();
				curIndex = mCurId % itemCount;
				cur = mItems[curIndex];
				curItemlp = cur.localPosition.dot(mScrollCoefficient);

				mTouchTop = false;
			}
			else
				mTouchBottom = true;
		}
	}
#endregion
}

