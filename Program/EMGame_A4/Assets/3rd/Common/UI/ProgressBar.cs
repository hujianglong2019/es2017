using UnityEngine;
using UnityEngine.UI;

using System;
using System.Collections;
using UnityEngine.EventSystems;

//[ExecuteInEditMode]
public class ProgressBar : UIBehaviour
{
    //进度方向
    public enum Direction
    {
        LeftToRight = 0,//从左往右增长
        RightToLeft = 1,
        BottomToTop = 2,
        TopToBottom = 3,
        RadialTopClickwise = 4, //顶部扇形顺时针
        RadialTopAntiClickwise = 5, //顶部扇形逆时针
        RadialBottomClickwise = 6,
        RadialBottomAntiClickwise = 7,
        RadialLeftClickwise,
        RadialLeftAntiClickwise,
        RadialRightClickwise,
        RadialRightAntiClickwise,
    }

    //进度变化方式（定速、定时）
    public enum ChangeType
    {
        Speed,//定速
        Timing,//定时
    }

    //进度条
    public RectTransform bar;
    //滞后条
    public RectTransform barLag;
    //指示点
    public RectTransform pointer;

    //进度方向
    public Direction direction;

    //进度变化方式
    public ChangeType changeType;

    //进度改变速度（默认：0，实时改变。定速：%/s；定时：变化到指定进度所需时间的倒数）
    public float changeSpeed = 0;

    //滞后条改变速度
    public float lagSpeed = 0;

    //滞后条停顿时间（停顿后再跟上）
    public float lagDelayTime = 0;

    //进度文字
    public Text progressText;

    //进度
    public float progress;
    public bool percentShow;

    //最大进度
    public float maxProgress = 100;

    //颜色渐变值
    public Color[] gradualColors;

    //进度层数 颜色值
    public Color[] floorsColors;

    //进度条填充方式。0：默认，进度条go尺寸控制。1：img填充方式控制，img所在go尺寸不变。
    private int barFillType = 0;

    //当前显示中的进度
    private float showProgress = 0;
    //滞后条当前显示的进度
    private float lagShowProgress = 0;

    private Image barImg;
    private Image lagImg; //滞后条图片

    private RectTransform barTransform;
    private RectTransform lagTransform;

    private float baseSideLength; //基准边最大长度，（水平方向按照宽，垂直方向按照高）

    private float progressPreSecond; //每秒进度变化值
    private float lagProgressPreSecond; //滞后条进度每秒进度变化

    private int totalColorStage; //颜色阶段总量
    private float progressPreStage; //每阶段进度值

    private float currLagDelayTime = 0;

    private int progressFloors = 1; //进度条层数
    private float perFloorProgress = 0; //每层进度值
    private int currFloor = 0; //当前在第几层
    private int lastFloor = 100; //上一帧所在层数

    private GameObject nextFloorObj = null;
    private Image nextFloorImg = null;

    public delegate void EndFloorDelegate();
    public event EndFloorDelegate endFloorEvent; //结束一层事件监听

    override protected void Awake()
    {

        if (bar != null)
        {
            barTransform = (RectTransform)bar.transform;
            barImg = bar.GetComponent<Image>();

            if (gradualColors != null && gradualColors.Length > 1)
            {
                totalColorStage = gradualColors.Length - 1;
                progressPreStage = maxProgress / totalColorStage;
            }

            if (floorsColors != null && floorsColors.Length > 1)
            {
                progressFloors = floorsColors.Length;
                perFloorProgress = maxProgress / progressFloors;

                nextFloorObj = GameObject.Instantiate(bar.gameObject);
                nextFloorObj.transform.SetParent(bar.parent);
                nextFloorObj.transform.SetSiblingIndex(0);
                nextFloorObj.transform.localScale = bar.transform.localScale;
                nextFloorImg = nextFloorObj.GetComponent<Image>();

                barImg.color = floorsColors[currFloor];
                if (currFloor < progressFloors - 1)
                {
                    nextFloorImg.color = floorsColors[currFloor + 1];
                }
                
            }

            //barImg.color = startColor;
            UpdateProgressColor();

            RectTransform trans = (RectTransform)gameObject.transform;

            if (pointer != null)
                pointer.SetParent(this.transform);

            //barTransform.anchoredPosition3D = Vector3.zero;
            //barTransform.sizeDelta = new Vector2(trans.sizeDelta.x, trans.sizeDelta.y);
            switch (direction)
            {
                case Direction.LeftToRight:
                    barTransform.anchorMax = new Vector2(0, 0.5f);
                    barTransform.anchorMin = new Vector2(0, 0.5f);
                    barTransform.pivot = new Vector2(0, 0.5f);

                    baseSideLength = trans.sizeDelta.x;

                    if (pointer != null)
                    {
                        pointer.anchorMax = new Vector2(0, 0.5f);
                        pointer.anchorMin = new Vector2(0, 0.5f);
                    }
                    break;
                case Direction.RightToLeft:
                    barTransform.anchorMax = new Vector2(1, 0.5f);
                    barTransform.anchorMin = new Vector2(1, 0.5f);
                    barTransform.pivot = new Vector2(1, 0.5f);

                    baseSideLength = trans.sizeDelta.x;

                    if (pointer != null)
                    {
                        pointer.anchorMax = new Vector2(1, 0.5f);
                        pointer.anchorMin = new Vector2(1, 0.5f);
                    }
                    break;
                case Direction.BottomToTop:
                    barTransform.anchorMax = new Vector2(0.5f, 0);
                    barTransform.anchorMin = new Vector2(0.5f, 0);
                    barTransform.pivot = new Vector2(0.5f, 0);

                    baseSideLength = trans.sizeDelta.y;

                    if (pointer != null)
                    {
                        pointer.anchorMax = new Vector2(0.5f, 0);
                        pointer.anchorMin = new Vector2(0.5f, 0);
                    }
                    break;
                case Direction.TopToBottom:
                    barTransform.anchorMax = new Vector2(0.5f, 1);
                    barTransform.anchorMin = new Vector2(0.5f, 1);
                    barTransform.pivot = new Vector2(0.5f, 1);

                    baseSideLength = trans.sizeDelta.y;

                    if (pointer != null)
                    {
                        pointer.anchorMax = new Vector2(0.5f, 1);
                        pointer.anchorMin = new Vector2(0.5f, 1);
                    }
                    break;
                default://弧形进度条
                    barTransform.anchorMax = new Vector2(0.5f, 0.5f);
                    barTransform.anchorMin = new Vector2(0.5f, 0.5f);
                    barTransform.pivot = new Vector2(0.5f, 0.5f);

                    baseSideLength = 0;

                    //弧形进度条只能使用filled方式实现
                    barFillType = 1;
                    if (barImg != null && barImg.type != Image.Type.Filled)
                        barImg.type = Image.Type.Filled;
                    break;
            }
            
            if (barImg != null && barImg.type == Image.Type.Filled)
            {
                barFillType = 1;

                switch (direction)
                {
                    case Direction.LeftToRight:
                        barImg.fillMethod = Image.FillMethod.Horizontal;
                        barImg.fillOrigin = (int)Image.OriginHorizontal.Left;
                        break;
                    case Direction.RightToLeft:
                        barImg.fillMethod = Image.FillMethod.Horizontal;
                        barImg.fillOrigin = (int)Image.OriginHorizontal.Right;
                        break;
                    case Direction.BottomToTop:
                        barImg.fillMethod = Image.FillMethod.Vertical;
                        barImg.fillOrigin = (int)Image.OriginVertical.Bottom;
                        break;
                    case Direction.TopToBottom:
                        barImg.fillMethod = Image.FillMethod.Vertical;
                        barImg.fillOrigin = (int)Image.OriginVertical.Top;
                        break;
                    case Direction.RadialTopClickwise:
                        barImg.fillMethod = Image.FillMethod.Radial360;
                        barImg.fillOrigin = (int)Image.Origin360.Top;
                        barImg.fillClockwise = true;
                        break;
                    case Direction.RadialTopAntiClickwise:
                        barImg.fillMethod = Image.FillMethod.Radial360;
                        barImg.fillOrigin = (int)Image.Origin360.Top;
                        barImg.fillClockwise = false;
                        break;
                    case Direction.RadialBottomClickwise:
                        barImg.fillMethod = Image.FillMethod.Radial360;
                        barImg.fillOrigin = (int)Image.Origin360.Bottom;
                        barImg.fillClockwise = true;
                        break;
                    case Direction.RadialBottomAntiClickwise:
                        barImg.fillMethod = Image.FillMethod.Radial360;
                        barImg.fillOrigin = (int)Image.Origin360.Bottom;
                        barImg.fillClockwise = false;
                        break;
                    case Direction.RadialLeftClickwise:
                        barImg.fillMethod = Image.FillMethod.Radial360;
                        barImg.fillOrigin = (int)Image.Origin360.Left;
                        barImg.fillClockwise = true;
                        break;
                    case Direction.RadialLeftAntiClickwise:
                        barImg.fillMethod = Image.FillMethod.Radial360;
                        barImg.fillOrigin = (int)Image.Origin360.Left;
                        barImg.fillClockwise = false;
                        break;
                    case Direction.RadialRightClickwise:
                        barImg.fillMethod = Image.FillMethod.Radial360;
                        barImg.fillOrigin = (int)Image.Origin360.Right;
                        barImg.fillClockwise = true;
                        break;
                    case Direction.RadialRightAntiClickwise:
                        barImg.fillMethod = Image.FillMethod.Radial360;
                        barImg.fillOrigin = (int)Image.Origin360.Right;
                        barImg.fillClockwise = false;
                        break;

                }
            }

            if(barLag != null && barLag.GetComponent<Image>() != null)
            {
                lagTransform = (RectTransform)barLag.transform;
                lagTransform.anchorMax = barTransform.anchorMax;
                lagTransform.anchorMin = barTransform.anchorMin;
                lagTransform.pivot = barTransform.pivot;

                lagImg = barLag.GetComponent<Image>();

                if (barFillType == 1)
                {
                    lagImg.fillMethod = barImg.fillMethod;
                    lagImg.fillOrigin = barImg.fillOrigin;
                    lagImg.fillClockwise = barImg.fillClockwise;
                }
            }
        }

    }

    override protected void Start()
    {
    }

    protected void Update()
    {
        if (bar == null || (showProgress == progress && lagShowProgress == progress) || maxProgress <= 0)
            return;

        if (changeSpeed > 0)
        {
            if (showProgress > progress)
            {
                if (changeType == ChangeType.Timing)
                    showProgress -= progressPreSecond * Time.deltaTime;
                else
                    showProgress -= changeSpeed * maxProgress * Time.deltaTime;

                if (showProgress < progress)
                    showProgress = progress;
            }
            else if (showProgress < progress)
            {
                if (changeType == ChangeType.Timing)
                    showProgress += progressPreSecond * Time.deltaTime;
                else
                    showProgress += changeSpeed * maxProgress * Time.deltaTime;
                if (showProgress > progress)
                    showProgress = progress;
            }
        }
        else
        {
            showProgress = progress;
        }

        if (barLag != null)
        {
            currLagDelayTime += Time.deltaTime;

            if (lagSpeed > 0 && currLagDelayTime >= lagDelayTime)
            {
                if (lagShowProgress > progress)
                {
                    if (changeType == ChangeType.Timing)
                        lagShowProgress -= lagProgressPreSecond * Time.deltaTime;
                    else
                        lagShowProgress -= lagSpeed * maxProgress * Time.deltaTime;

                    if (lagShowProgress < progress)
                        lagShowProgress = progress;
                }
                else if (lagShowProgress < progress)
                {
                    lagShowProgress = showProgress;
                }
            }
            else if (currLagDelayTime >= lagDelayTime)
            {
                lagShowProgress = progress;

            }
            
        }


        UpdateShowProgress();
    }

    private void UpdateShowProgress()
    {
        if (barFillType == 0 && barTransform != null)
        {
            switch (direction)
            {
                case Direction.LeftToRight:
                case Direction.RightToLeft:
                    float width = 0;
                    if (progressFloors > 1)
                    {
                        currFloor = (int)((maxProgress - showProgress) / perFloorProgress);

                        float currFloorProgress = showProgress - (progressFloors - 1 - currFloor) * perFloorProgress;
                        width = currFloorProgress * baseSideLength / perFloorProgress;
                        ((RectTransform)nextFloorObj.transform).sizeDelta = new Vector2(baseSideLength, barTransform.sizeDelta.y);
                    }
                    else
                    {
                        width = showProgress * baseSideLength / maxProgress;
                    }

                    width = width > baseSideLength ? baseSideLength : width;
                    width = width < 0 ? 0 : width;
                    barTransform.sizeDelta = new Vector2(width, barTransform.sizeDelta.y);

                    if (lagTransform != null) //滞后进度条
                    {

                        width = lagShowProgress * baseSideLength / maxProgress;
                        width = width > baseSideLength ? baseSideLength : width;
                        width = width < 0 ? 0 : width;
                        lagTransform.sizeDelta = new Vector2(width, lagTransform.sizeDelta.y);
                    }

                    
                    break;
                case Direction.BottomToTop:
                case Direction.TopToBottom:
                    float height = 0;
                     if (progressFloors > 1)
                    {
                        currFloor = (int)((maxProgress - showProgress) / perFloorProgress);
                        float currFloorProgress = showProgress - (progressFloors - 1 - currFloor) * perFloorProgress;

                        height = currFloorProgress * baseSideLength / perFloorProgress;
                        ((RectTransform)nextFloorObj.transform).sizeDelta = new Vector2(barTransform.sizeDelta.x, baseSideLength);
                    }
                    else
                    {
                        height = showProgress * baseSideLength / maxProgress;
                    }
                    height = height > baseSideLength ? baseSideLength : height;
                    height = height < 0 ? 0 : height;
                    barTransform.sizeDelta = new Vector2(barTransform.sizeDelta.x, height);

                    if (lagTransform != null) //滞后进度条
                    {
                        height = lagShowProgress * baseSideLength / maxProgress;
                        height = height > baseSideLength ? baseSideLength : height;
                        height = height < 0 ? 0 : height;
                        lagTransform.sizeDelta = new Vector2(lagTransform.sizeDelta.x, height);
                    }

                    //指示进度指针
                    if (pointer != null)
                    {
                        Vector2 pos = pointer.anchoredPosition;
                        if (direction == Direction.BottomToTop)
                            pos.y = height;
                        else
                            pos.y = -height;

                        pointer.anchoredPosition = pos;
                    }
                    break;
            }
        }
        else if (barImg != null)
        {
            if (progressFloors > 1)
            {
                currFloor = (int)((maxProgress - showProgress) / perFloorProgress);
                float currFloorProgress = showProgress - (progressFloors - 1 - currFloor) * perFloorProgress;

                barImg.fillAmount = currFloorProgress / perFloorProgress;

                nextFloorImg.fillAmount = 1;
            }
            else
            {
                barImg.fillAmount = showProgress / maxProgress;
            }

            if (lagImg != null)
            {
                lagImg.fillAmount = lagShowProgress / maxProgress;
            }
        }

        UpdateFloorsColor();
        UpdateProgressColor();
        UpdatePointer();
        if (progressText == null)
            return;

        if (percentShow)
            progressText.text = string.Format("{0:D}%", (int)(100 * showProgress / maxProgress));
        else
        {
            if (maxProgress <= 1)
                progressText.text = string.Format("{0:0.##}/{1:0.##}", showProgress, maxProgress);
            else
                progressText.text = string.Format("{0:0}/{1:0}", showProgress, maxProgress);
        }

    }

    //指针更新
    private void UpdatePointer()
    {
        if (pointer == null)
            return;

        Vector2 pos = pointer.anchoredPosition;
        float posSetParam = 0;
        posSetParam = showProgress * baseSideLength / maxProgress;
        posSetParam = posSetParam > baseSideLength ? baseSideLength : posSetParam;
        posSetParam = posSetParam < 0 ? 0 : posSetParam;

        switch(direction)
        {
            case Direction.LeftToRight:
                pos.x = posSetParam;
                break;
            case Direction.RightToLeft:
                pos.x = -posSetParam;
                break;
            case Direction.BottomToTop:
                pos.y = posSetParam;
                break;
            case Direction.TopToBottom:
                pos.y = -posSetParam;
                break;
        }


        pointer.anchoredPosition = pos;
    }

    //更新层颜色
    private void UpdateFloorsColor()
    {
        if (progressFloors <= 1 || nextFloorImg == null || currFloor == lastFloor || currFloor < 0 || currFloor >= progressFloors)
            return;

        if (endFloorEvent != null && currFloor > 0 && lastFloor < currFloor)
            endFloorEvent();

        lastFloor = currFloor;

        barImg.color = floorsColors[currFloor];
        if (currFloor < progressFloors - 1)
        {
            if (!nextFloorObj.activeSelf)
                nextFloorObj.SetActive(true);

            nextFloorImg.color = floorsColors[currFloor + 1];
            barImg.color = floorsColors[currFloor];
        }
        else
        {
            nextFloorObj.SetActive(false);
        }
    }
    
    //更新进度条颜色
    private void UpdateProgressColor()
    {
        if (barImg == null || gradualColors == null || gradualColors.Length <= 0)
            return;

        if (gradualColors.Length == 1)
        {
            barImg.color = Color.Lerp(Color.white, gradualColors[0], showProgress / maxProgress);
        }
        else
        {
            Color currColor = Color.white;
            int currStage = (int)(showProgress / progressPreStage);
            if (showProgress < 0)
            {
                currColor = gradualColors[0];
            }
            else if (currStage >= totalColorStage)
            {
                currColor = gradualColors[totalColorStage];
            }
            else
            {
                currColor = Color.Lerp(gradualColors[currStage], gradualColors[currStage + 1], (showProgress - progressPreStage * currStage) / progressPreStage);
            }

            barImg.color = currColor;
        }
        
    }

    public void ProgressTo(float toProgress)
    {
        progress = toProgress;
        if (changeType == ChangeType.Timing && changeSpeed > 0)
        {
            progressPreSecond = Math.Abs(showProgress - toProgress) * changeSpeed;
            if (lagSpeed > 0 && barLag != null)
                lagProgressPreSecond = Math.Abs(lagShowProgress - toProgress) * lagSpeed;

            currLagDelayTime = 0;

        }
    }

    public void SetProgress(float tarProgress)
    {
        progress = tarProgress;
        showProgress = tarProgress;
        lagShowProgress = tarProgress;
        UpdateShowProgress();
    }

    public void ProgressFromTo(float fromProgress, float toProgress)
    {
        SetProgress(fromProgress);
        ProgressTo(toProgress);
    }

    public void SetMaxProgress(float maxProgress)
    {
        this.maxProgress = maxProgress;
        if (progressFloors > 1)
            perFloorProgress = maxProgress / progressFloors;
        UpdateShowProgress();
    }

    public void SetLevelMax(string _str)
    {
        barTransform.sizeDelta = new Vector2(baseSideLength, barTransform.sizeDelta.y);
        progressText.text = _str;
    }

    //是否满进度
    public bool IsProgressFull()
    {
        if (progress >= maxProgress)
            return true;

        return false;
    }

    //进度（%）
    public float GetProgressRatio()
    {
        return progress * 100 / maxProgress;
    }

}
