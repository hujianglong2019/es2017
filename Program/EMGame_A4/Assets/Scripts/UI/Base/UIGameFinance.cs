using UnityEngine;

public class UIGameFinance : MonoBehaviour
{
    public void OpenFinance()
    {
        UIManager.Instance.ClearStackUI();
        UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.FinanceReport, UIManager.CanvasType.normal);
    }
}
