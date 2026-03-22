using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Events;
using System.Collections;
using System.Collections.Generic;

public class UILoadMoive : UIBase
{
    public List<MovieTexture> _moives;

    //MeshRenderer 组件
    private RawImage _rawImage;
    //电影纹理
    private Dictionary<string, MovieTexture> _movieTexture;

    private UnityAction _callback;

    protected override void Awake()
    {
        base.Awake();
    }

    void BtnClose()
    {
        UIManager.Instance.Command(UIOperation.Hide, this._modleName, this._canvasType);
    }

    public override void Open(params object[] argument)
    {
        string movieName = argument[0].ToString();
        _callback = argument[1] as UnityAction;

        if (_rawImage == null)
            _rawImage = this.GetComponent<RawImage>();

        if (_movieTexture == null)
        {
            _movieTexture = new Dictionary<string, MovieTexture>();
            foreach (var m in _moives)
            {
                _movieTexture.Add(m.name, m);
            }
        }

        if (!_movieTexture.ContainsKey(movieName))
        {
            _callback();
            return;
        }

        base.Open(argument);

        if (_movieTexture.ContainsKey(movieName))
        {
            MovieTexture movieTexture = _movieTexture[movieName];
            _rawImage.texture = movieTexture;
            movieTexture.loop = false;
            StartCoroutine("FinishedMovie", movieTexture.duration);
            movieTexture.Stop();
            movieTexture.Play();
        }
    }

    IEnumerator FinishedMovie(float time)
    {
        yield return new WaitForSeconds(time);
        BtnClose();
        _callback();
    }
 
}
