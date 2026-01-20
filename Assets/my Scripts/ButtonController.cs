using UnityEngine;

public class ButtonController : MonoBehaviour
{
    [SerializeField] GameObject tutorial;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Time.timeScale = 0;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void onContinue()
    {
        tutorial.SetActive(false);
        Time.timeScale = 1;
    }
}
