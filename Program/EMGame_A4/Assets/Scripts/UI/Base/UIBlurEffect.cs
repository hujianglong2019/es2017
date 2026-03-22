using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;
using XL.Game.Language;

[ExecuteInEditMode]
public class UIBlurEffect : MonoBehaviour {

    //public UnityAction OnBlurEffectEnd;

    //public Image _bg;

    //public Shader _shader;

    //void OnEnable()
    //{
    //    // _bg.material = null;
    //    _bg.enabled = false;
    //    StartCoroutine("getTexture2d");
    //}

    //void OnDisable()
    //{
    //    StopCoroutine("getTexture2d");
    //}

    //IEnumerator getTexture2d()
    //{

    //    yield return new WaitForEndOfFrame();

    //    int width = Screen.width;
    //    int height = Screen.height;
    //    Texture2D tex = new Texture2D(width, height, TextureFormat.RGB24, false);
    //    tex.ReadPixels(new Rect(0, 0, width, height), 0, 0, false);
    //    tex.Apply();
    //    byte[] bytes = tex.EncodeToPNG();
    //    _bg.sprite = Sprite.Create(tex, new Rect(0,0,tex.width - 1, tex.height - 1), new Vector2(0.5f,0.5f));

    //    yield return new WaitForEndOfFrame();

    //    //_bg.material = new Material(_shader);

    //    if (OnBlurEffectEnd != null)
    //        OnBlurEffectEnd();

    //    _bg.enabled = true;

    //    _bg.material.SetFloat("_TextureSizeX",Screen.width);
    //    _bg.material.SetFloat("_TextureSizeY",Screen.height);
    //    _bg.material.SetInt("_BlurRadius", 1);
    //    _bg.material.SetFloat("_Black", 1);

    //    float b = 1;
    //    int i = 1;
    //    while(i< 7)
    //    {
    //        yield return new WaitForSeconds(0.05f);
    //        _bg.material.SetInt("_BlurRadius", i);
    //        _bg.material.SetFloat("_Black", b);
    //        b -= 0.08f;
    //        i++;
    //    }

    //}
}
