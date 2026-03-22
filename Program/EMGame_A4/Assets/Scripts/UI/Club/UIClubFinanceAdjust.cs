using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using System.Collections;
using XL.Game.Language;

public class UIClubFinanceAdjust : MonoBehaviour
{
    public Image[] _budgets;
    public Image[] _budgets2;

    public Text[] _budgetsText;
    public Image[] _btnBudgetAdjust;
    

    protected EMFinance _finance;
    protected bool _isOnDrag;
    public UnityAction OnAdjust;

    void Awake()
    {
        foreach(var b in _btnBudgetAdjust)
        {
            EventTriggerListener.Get(b.gameObject).onEnter = OnEnter;
            EventTriggerListener.Get(b.gameObject).onDown = OnDown;
            EventTriggerListener.Get(b.gameObject).onUp = OnUp;
            EventTriggerListener.Get(b.gameObject).onDrag = OnDrag;
            EventTriggerListener.Get(b.gameObject).onEndDrag = OnEndDrag;
        }
    }

    public void Cancel()
    {

    }

    Vector2 startPos;

    void OnEnter(GameObject obj)
    {
 
    }

    void OnDown(GameObject obj)
    {
        _isOnDrag = true;
        startPos = Input.mousePosition;
        obj.GetComponent<RectTransform>().SetAsLastSibling();
    }

    void LateUpdate()
    {
        if(_isOnDrag)
            UIManager.Instance.CursorManager.State = CursorManager.CursorState.Draging;
    }

    void OnEndDrag(GameObject obj)
    {
        _isOnDrag = false;
    }

    void OnDrag(GameObject obj)
    {

        //CanvasScaler scaler = GetComponentInParent<CanvasScaler>();
        //Vector2 pos = new Vector2(Input.mousePosition.x * scaler.referenceResolution.x / Screen.width, Input.mousePosition.y * scaler.referenceResolution.y / Screen.height);
        // pos.x -= scaler.referenceResolution.x / 2;
        // pos.y -= scaler.referenceResolution.y / 2;

        Canvas canvas = GetComponentInParent<Canvas>();
 

        Vector3[] worldCorners = new Vector3[4];
        this.GetComponent<RectTransform>().GetWorldCorners(worldCorners);

        Vector2 myPos0 = RectTransformUtility.WorldToScreenPoint(canvas.worldCamera, worldCorners[0]);
        Vector2 myPos1 = RectTransformUtility.WorldToScreenPoint(canvas.worldCamera, worldCorners[1]);
        Vector2 myPos2 = RectTransformUtility.WorldToScreenPoint(canvas.worldCamera, worldCorners[2]);
        Vector2 myPos3 = RectTransformUtility.WorldToScreenPoint(canvas.worldCamera, worldCorners[3]);


        Vector2 myPos = myPos0 + (myPos2 - myPos0) / 2;
        Vector2 p1 = startPos - myPos;
        Vector2 p2 = Input.mousePosition;
        p2 -= myPos;

        float currentZ = obj.transform.localEulerAngles.z;
        float ang = Vector2.Angle(p1, p2);

        if (p1.x*p2.y - p1.y*p2.x < 0)
            ang = -ang;

        currentZ +=  ang;


        int index = int.Parse(obj.name);
        int lastIndex = (index - 1 + 3) % 3;
        int nextIndex = (index + 1) % 3;

        RectTransform t0 = _btnBudgetAdjust[lastIndex].GetComponent<RectTransform>();
        RectTransform t2 = _btnBudgetAdjust[nextIndex].GetComponent<RectTransform>();

        float t0Anagle = t0.localEulerAngles.z;
        float t2Anagle = t2.localEulerAngles.z;

        if (obj.transform.localEulerAngles.z < t0Anagle)
        {
            t0Anagle -= 360;
        }

        if (obj.transform.localEulerAngles.z > t2Anagle)
        {
            t2Anagle += 360;
        }

        if (t0Anagle >= currentZ || t2Anagle <= currentZ)
        {
            return;
        }

        float dx1 = (currentZ - t0Anagle) / 360;
        float dx2 = (t2Anagle - currentZ) / 360;


        float d2Size = _budgets2[1].transform.localScale.x;
        float d3Size = _budgets2[2].transform.localScale.x; 

        if (index==1)
        {
            if (dx1 * _finance.TotalMoney <= _finance.UsedBudgetSalary)
            {
                dx1 = (float)_finance.UsedBudgetSalary / _finance.TotalMoney;
                currentZ = dx1 * 360 + t0Anagle;
            }

            _finance.TotalBudgetSalary = (long)(dx1 * _finance.TotalMoney);
            d2Size = (float)_finance.UsedBudgetSalary / _finance.TotalBudgetSalary;

        }
        else if(index == 2)
        {
            if (dx1 * _finance.TotalMoney <= _finance.UsedBudgetTransfer)
            {
                dx1 = (float)_finance.UsedBudgetTransfer / _finance.TotalMoney;
                currentZ = dx1 * 360 + t0Anagle;
            }

            _finance.TotalBudgetTransfer = (long)(dx1 * _finance.TotalMoney);
            d3Size = (float)_finance.UsedBudgetTransfer / _finance.TotalBudgetTransfer;

        }

        if (nextIndex == 1)
        {
            if (dx2 * _finance.TotalMoney <= _finance.UsedBudgetSalary)
            {
                dx2 = (float)_finance.UsedBudgetSalary / _finance.TotalMoney;
                currentZ = t2Anagle - dx2  * 360;
            }

            _finance.TotalBudgetSalary = (long)(dx2 * _finance.TotalMoney);
            d2Size = (float)_finance.UsedBudgetSalary / _finance.TotalBudgetSalary;

        }
        else if (nextIndex == 2)
        {
            if (dx2 * _finance.TotalMoney <= _finance.UsedBudgetTransfer)
            {
                dx2 = (float)_finance.UsedBudgetTransfer / _finance.TotalMoney;
                currentZ = t2Anagle - dx2 * 360;
            }

            _finance.TotalBudgetTransfer = (long)(dx2 * _finance.TotalMoney);
            d3Size = (float)_finance.UsedBudgetTransfer / _finance.TotalBudgetTransfer;

        }

        _budgets2[1].transform.localScale = new Vector3(d2Size, d2Size, d2Size);
        _budgets2[2].transform.localScale = new Vector3(d3Size, d3Size, d3Size);

        _budgets[index].fillAmount = dx1;
        _budgets[index].transform.localEulerAngles = new Vector3(0, 0, t0Anagle);

        _budgets[nextIndex].fillAmount = dx2;
        _budgets[nextIndex].transform.localEulerAngles = new Vector3(0, 0, currentZ);

        _budgets2[index].fillAmount = dx1;
        _budgets2[index].transform.localEulerAngles = new Vector3(0, 0, t0Anagle);

        _budgets2[nextIndex].fillAmount = dx2;
        _budgets2[nextIndex].transform.localEulerAngles = new Vector3(0, 0, currentZ);

        if (OnAdjust!=null)
        {
            OnAdjust();
        }

        obj.transform.localEulerAngles = new Vector3(0, 0, currentZ);
        startPos = Input.mousePosition;
        ShowText();
    }

    void OnUp(GameObject obj)
    {
        _isOnDrag = false;
    }

    public void Show()
    {
        _finance = GameManager.Instance._game._finance;

        float d1 = (float)_finance._circulatingFund / _finance.TotalMoney;
        float d2 = (float)_finance.TotalBudgetSalary / _finance.TotalMoney;
        float d3 = (float)_finance.TotalBudgetTransfer / _finance.TotalMoney;

        float d2Size = (float)_finance.UsedBudgetSalary / _finance.TotalBudgetSalary;
        float d3Size = (float)_finance.UsedBudgetTransfer / _finance.TotalBudgetTransfer;

        _budgets[0].fillAmount = d1;
        _budgets[0].transform.localEulerAngles = new Vector3(0, 0, 0);
        _budgets2[0].transform.localEulerAngles = new Vector3(0, 0, 0);

        _budgets[1].fillAmount = d2;
        _budgets[1].transform.localEulerAngles = new Vector3(0, 0, 360 * d1);

        _budgets2[1].fillAmount = d2;
        _budgets2[1].transform.localEulerAngles = new Vector3(0, 0, 360 * d1);
        _budgets2[1].transform.localScale = new Vector3(d2Size, d2Size, d2Size);

        _btnBudgetAdjust[0].transform.localEulerAngles = new Vector3(0, 0, 360 * d1);
        _budgets[2].fillAmount = d3;
        _budgets[2].transform.localEulerAngles = new Vector3(0, 0, 360 * (d1+d2));

        _budgets2[2].fillAmount = d3;
        _budgets2[2].transform.localEulerAngles = new Vector3(0, 0, 360 * (d1 + d2));
        _budgets2[2].transform.localScale = new Vector3(d3Size, d3Size, d3Size);
        _btnBudgetAdjust[1].transform.localEulerAngles = new Vector3(0, 0, 360 * (d1 + d2));

        _btnBudgetAdjust[2].transform.localEulerAngles = new Vector3(0, 0, 360);

        ShowText();

    }

    void ShowText()
    {
        string t0 = Language.Instance.GetText("word.circulatingfund") + "\n";
        string t1 = Language.Instance.GetText("word.payrollbudget") + "\n";
        string t2 = Language.Instance.GetText("word.transferbudget") + "\n";

        string title = Language.Instance.GetText("word.available:");

        _budgetsText[0].text = t0 + title   + _finance.CirculatingFund.ToString("C0");
        _budgetsText[1].text = t1 + title   + _finance.AvailableBudgetSalary.ToString("C0");
        _budgetsText[2].text = t2 + title   + _finance.AvailableBudgetTransfer.ToString("C0");


        float d0 = _budgets[0].GetComponent<RectTransform>().localEulerAngles.z + _budgets[0].fillAmount*360/2;
        d0 %= 360;
        d0 = d0 / 180 * Mathf.PI;

        float x = Mathf.Cos(d0);
        float y = Mathf.Sin(d0);
        Vector2 v = this.GetComponent<RectTransform>().sizeDelta;
        _budgetsText[0].GetComponent<RectTransform>().anchoredPosition = new Vector2(v.x*x/2,v.y*y/2);

        float d1= _budgets[1].GetComponent<RectTransform>().localEulerAngles.z + _budgets[1].fillAmount * 360 / 2;
        d1 %= 360;
        d1 = d1 / 180 * Mathf.PI;

        float x1 = Mathf.Cos(d1);
        float y1 = Mathf.Sin(d1);
        _budgetsText[1].GetComponent<RectTransform>().anchoredPosition = new Vector2(v.x * x1 / 2, v.y * y1 / 2);

        float d2 = _budgets[2].GetComponent<RectTransform>().localEulerAngles.z + _budgets[2].fillAmount * 360 / 2;
        d2 %= 360;
        d2 = d2 / 180 * Mathf.PI;

        float x2 = Mathf.Cos(d2);
        float y2 = Mathf.Sin(d2);
        _budgetsText[2].GetComponent<RectTransform>().anchoredPosition = new Vector2(v.x * x2 / 2, v.y * y2 / 2);
    }

    float getRotateAngle( float x1, float y1, float x2, float y2)
    {
        double epsilon = 1.0e-6;
        float nyPI =Mathf.Acos(-1.0f);
        float dist, dot, degree, angle;

        // normalize  
        dist = Mathf.Sqrt(x1 * x1 + y1 * y1);
        x1 /= dist;
        y1 /= dist;
        dist = Mathf.Sqrt(x2 * x2 + y2 * y2);
        x2 /= dist;
        y2 /= dist;
        // dot product  
        dot = x1 * x2 + y1 * y2;
        if (Mathf.Abs(dot - 1F) <= epsilon)
            angle = 0F;
        else if (Mathf.Abs(dot + 1F) <= epsilon)
            angle = nyPI;
        else
        {
            double cross;

            angle = Mathf.Acos(dot);
            //cross product  
            cross = x1 * y2 - x2 * y1;
            // vector p2 is clockwise from vector p1  
            // with respect to the origin (0.0)  
            if (cross < 0)
            {
                angle = 2 * nyPI - angle;
            }
        }
        degree = angle * 180f / nyPI;
        return degree;
    }
}
