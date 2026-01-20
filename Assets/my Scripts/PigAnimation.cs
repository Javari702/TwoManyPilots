using System.Collections;
using UnityEngine;

public class PigAnimation : MonoBehaviour
{
    [SerializeField] Sprite[] pigSprites;
    [SerializeField] SpriteRenderer spriteRenderer;
    float animationTime;
    bool isAnimating;
    Coroutine PigSpriteAnimation;

    void Start()
    {
        animationTime = 4f;
        isAnimating = false;
    }

    void Update()
    {
        if (!isAnimating)
        {
            StartCoroutine(pigAnimation());
        }
    }

    IEnumerator pigAnimation()
    {
        isAnimating = true;
        for (int i = 0; i < pigSprites.Length; i++)
        {
            spriteRenderer.sprite = pigSprites[i];
            yield return new WaitForSeconds(1f / animationTime);
        }
        isAnimating = false;
    }
}
