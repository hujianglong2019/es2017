using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class UIHeroBanPickHint : MonoBehaviour
{
    public enum State
    {
        Warning1,
        Warning2,
        Face,
    }

    public UIHeroBanPickMemberDialog _face;
    public GameObject _warning1, _warning2;

    public void Show(State state, UIHeroBanPickMember member)
    {
        Utility.SetActive(gameObject, true);

        switch (state)
        {
            case State.Warning1:
                Utility.SetActive(_warning1, true);
                Utility.SetActive(_warning2, false);
                Utility.SetActive(_face.gameObject, false);
                break;
            case State.Warning2:
                Utility.SetActive(_warning2, true);
                Utility.SetActive(_warning1, false);
                Utility.SetActive(_face.gameObject, false);
                break;
            case State.Face:
                Utility.SetActive(_warning1, false);
                Utility.SetActive(_warning2, false);
                Utility.SetActive(_face.gameObject, true);
                _face.Show(member);
                break;
        }
    }

    public void Hide()
    {
        Utility.SetActive(gameObject, false);
    }
}
