using System.Collections;
using System.Runtime.ExceptionServices;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using System;
using UnityEngine.UI;
using Unity.VisualScripting;

public class CanvasController : MonoBehaviour
{
    int currentPanel;

    [Header("Panels")]
    [SerializeField] GameObject[] panels;

    [Header("Title Text")]
    [SerializeField] TextMeshProUGUI titleText;
    [SerializeField] TextMeshProUGUI textToFade;
    [Header("Instruction Text")]
    [SerializeField] TextMeshProUGUI[] yous;
    [SerializeField] GameObject nextArrow;
    Image nextArrowI;
    [SerializeField] TextMeshProUGUI[] goals;
    [SerializeField] Button startButton;
    Image startButtonI;
    TextMeshProUGUI startButtonText;


    void Start()
    {
        //SET EVERYTHING TO INVISIBLE
        foreach (TextMeshProUGUI text in yous)
        {
            SetTextToAlpha(text, 0);
        }

        foreach (TextMeshProUGUI text in goals)
        {
            SetTextToAlpha(text, 0);
        }

        nextArrowI = nextArrow.GetComponent<Image>();
        startButtonI = startButton.GetComponent<Image>();
        startButtonText = startButton.GetComponentInChildren<TextMeshProUGUI>();

        SetImageToAlpha(nextArrowI, 0);
        SetImageToAlpha(startButtonI, 0);
        SetTextToAlpha(startButtonText, 0);

        //SET PANELS TO FALSE
        foreach (GameObject panel in panels)
        {
            panel.SetActive(false);
        }

        //INITIALIZE CURRENT PANEL

        currentPanel = 0;

        panels[currentPanel].SetActive(true);


        SetTextToAlpha(titleText, 0);
        SetTextToAlpha(textToFade, 0);

        StartCoroutine(BlinkTitle());

    }

    void Update()
    {

    }

    IEnumerator FadeTextToFullAlpha(float t, TextMeshProUGUI i)
    {
        i.color = new Color(i.color.r, i.color.g, i.color.b, 0f);

        yield return new WaitForSeconds(1);

        while (i.color.a < 1.0f)
        {
            i.color = new Color(i.color.r, i.color.g, i.color.b, i.color.a + (Time.deltaTime / t));
            yield return null;
        }
    }

    IEnumerator FadeImageToFullAlpha(float t, Image i)
    {
        i.color = new Color(i.color.r, i.color.g, i.color.b, 0f);

        yield return new WaitForSeconds(1);

        while (i.color.a < 1.0f)
        {
            i.color = new Color(i.color.r, i.color.g, i.color.b, i.color.a + (Time.deltaTime / t));
            yield return null;
        }
    }

    IEnumerator BlinkTitle()
    {
        int times = 3;
        for (int i = 0; i < times; i++)
        {
            titleText.color = new Color(textToFade.color.r, textToFade.color.g, textToFade.color.b, 0);
            yield return new WaitForSeconds(1);

            titleText.color = new Color(titleText.color.r, titleText.color.g, titleText.color.b, 1);
            yield return new WaitForSeconds(1);
        }

        yield return StartCoroutine(FadeTextToFullAlpha(1, textToFade));
        yield return new WaitUntil(() => Input.GetMouseButtonDown(0));

        NextPanel(currentPanel);

        StartCoroutine(InstructionText());
    }


    IEnumerator InstructionText()
    {
        foreach (TextMeshProUGUI text in yous)
        {
            yield return StartCoroutine(FadeTextToFullAlpha(1, text));
        }

        //FadeImageToFullAlpha(1, nextArrowI);
        SetImageToAlpha(nextArrowI, 1);

        yield return new WaitUntil(() => Input.GetMouseButtonDown(0));

        NextPanel(currentPanel);

        StartCoroutine(GoalText());

    }

    IEnumerator GoalText()
    {
        foreach (TextMeshProUGUI text in goals)
        {
            yield return StartCoroutine(FadeTextToFullAlpha(1, text));
        }

        SetImageToAlpha(startButtonI, 1);
        SetTextToAlpha(startButtonText, 1);

        yield return null;
    }

    void SetTextToAlpha(TextMeshProUGUI text, int a)
    {
        text.color = new Color(text.color.r, text.color.g, text.color.b, a);
    }

    void SetImageToAlpha(Image image, int a) {
        image.color = new Color(image.color.r, image.color.g, image.color.b, a);
    }

    void NextPanel(int curr)
    {
        panels[curr].SetActive(false);
        try { panels[curr + 1].SetActive(true); }
        catch (Exception e) { Debug.Log(e); }
        currentPanel++;
    }

    public void TransitionToGameScene()
    {
        SceneManager.LoadSceneAsync(SceneManager.GetActiveScene().buildIndex + 1);
    }
}
