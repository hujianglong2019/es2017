using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class UIContractPlayerSmileSelect : MonoBehaviour
{
    public Image image;

    public void Show(int index)
    {
        if (index > 0)
        {
            image.sprite = ResourceManager.FindSprite("UI/common", "face_1");
        }
        else if (index < 0)
        {
            image.sprite = ResourceManager.FindSprite("UI/common", "face_3");
        }
        else
        {
            image.sprite = ResourceManager.FindSprite("UI/common", "face_2");
        }
    }
}
