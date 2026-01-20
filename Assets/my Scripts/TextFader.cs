using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;

// CODE ADAPTED FROM https://discussions.unity.com/t/fading-in-out-gui-text-with-c-solved/613416

public class TextFader : MonoBehaviour
{

    [SerializeField] TextMeshProUGUI textToFade;

    void Start()
    {
        textToFade.color = new Color(textToFade.color.r, textToFade.color.g, textToFade.color.b, 0);

        StartCoroutine(FadeTextToFullAlpha(1f, textToFade));
    }

    void Update()
    {

    }

    IEnumerator FadeTextToFullAlpha(float t, TextMeshProUGUI i)
    {
        i.color = new Color(i.color.r, i.color.g, i.color.b, 0);

        yield return new WaitForSeconds(2);

        while (i.color.a < 1.0f)
        {
            i.color = new Color(i.color.r, i.color.g, i.color.b, i.color.a + (Time.deltaTime / t));
            yield return null;
        }
    }

}
