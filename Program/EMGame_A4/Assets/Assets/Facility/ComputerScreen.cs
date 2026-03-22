using UnityEngine;
using System.Collections;

public class ComputerScreen : MonoBehaviour
{
    public Texture2D[] sprite;

    private SpriteRenderer _spriteRender;
    private Sprite[] sp;

    private float changeTime = 0f;

    public float changeSpeed = 2f;

    void Start()
    {
        _spriteRender = GetComponent<SpriteRenderer>();

        sp = new Sprite[sprite.Length];
        for(int i= 0;i< sp.Length;i++)
        {
            sp[i] = Sprite.Create(sprite[i], _spriteRender.sprite.textureRect, new Vector2(0.5f, 0.5f));
        }
    }

    void Update()
    {
        changeTime += Time.deltaTime;
        if (changeTime >= changeSpeed)
        {
            ChangeScreen(Random.Range(0, sprite.Length));
            changeTime = 0;
        }
    }

    void ChangeScreen(int index)
    {
        _spriteRender.sprite = sp[index];
    }

}