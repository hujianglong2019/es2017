using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;
using XL.Game.Language;
using UnityStandardAssets.ImageEffects;

public class UIBackground : MonoBehaviour {

    public enum Type
    {
        None,
        Scene,
        Movie
    }

    public Camera backgroundCamera;
    private Canvas mCanvas;
    private BlurOptimized mBackgroundImageBlur;
    private string mLastBackgroundImageSpriteName = string.Empty;


    private float _targetBlursize;
    private float _targetBlackSize;
    public float _speed = 1f;

    private void Awake()
    {
        this.mCanvas = base.GetComponent<Canvas>();
        this.backgroundCamera.enabled = false;
        this.mBackgroundImageBlur = this.backgroundCamera.GetComponent<BlurOptimized>();

        _targetBlursize = this.mBackgroundImageBlur.blurSize;
        _targetBlackSize = this.mBackgroundImageBlur.blackSize;
    }

    public void SetBackground(UIBackground.Type inType)
    {
        this.backgroundCamera.enabled = false;

        switch (inType)
        {
            case UIBackground.Type.None:
                this.GetComponent<GraphicRaycaster>().enabled = true;
                this.ClearBackground();
                break;

            case UIBackground.Type.Scene:
 
                this.mCanvas.renderMode = RenderMode.ScreenSpaceCamera;
                this.mCanvas.worldCamera = this.backgroundCamera;
                this.backgroundCamera.enabled = true;

                if (!this.mBackgroundImageBlur.enabled)
                {
                    this.mBackgroundImageBlur.enabled = true;
                    this.mBackgroundImageBlur.blurSize = 0f;
                    this.mBackgroundImageBlur.blackSize = 1f;
                }
                this.GetComponent<GraphicRaycaster>().enabled = false;

                break;
        }
    }

    void Update()
    {
        if (mBackgroundImageBlur.enabled)
        {
            mBackgroundImageBlur.blurSize = iTween.FloatUpdate(mBackgroundImageBlur.blurSize, _targetBlursize, _speed);
            mBackgroundImageBlur.blackSize = iTween.FloatUpdate(mBackgroundImageBlur.blackSize, _targetBlackSize, _speed);
        }
    }

    private void ClearBackground()
    {
        this.mBackgroundImageBlur.enabled = false;
        UIManager.Instance.SetupCanvasCamera(this.mCanvas);
    }

}
