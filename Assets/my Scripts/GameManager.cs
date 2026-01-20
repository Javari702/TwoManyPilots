using UnityEngine;
using TMPro;
using System.Collections;
using System;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI scoreText;
    private int score;
    private bool playing;
    private float delay;
    private int scoreIncrement;

    IEnumerator IncreaseScore()
    {
        while (playing)
        {
            UpdateScore(scaleScore());
            yield return new WaitForSeconds(delay);
        }
    }

    public void UpdateScore(int scoreIncrease)
    {
        score += scoreIncrease;
        scoreText.text = "Score: " + score;
    }

    private int scaleScore()
    {
        Vector2 playerVelocity = GameObject.FindWithTag("Player").GetComponent<Rigidbody2D>().linearVelocity;
        return scoreIncrement * Mathf.RoundToInt(playerVelocity.magnitude);
    }

    private void resetScene()
    {
        if (Input.GetKeyDown("q"))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            Debug.Log("reset scene");
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playing = true;
        score = 0;
        delay = 0.5f;
        scoreIncrement = 10;
        StartCoroutine(IncreaseScore());
    }

    // Update is called once per frame
    void Update()
    {
        scaleScore();
        resetScene();
    }
}
