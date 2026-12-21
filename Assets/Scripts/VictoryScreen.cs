using System.Collections;
using UnityEngine;

public class VictoryScreen : MonoBehaviour
{
    public GameObject winText;
    public GameObject continueButton;
    void Start()
    {
        winText.SetActive(false);
        continueButton.SetActive(false);
    }
    private void OnEnable()
    {
        
        StartCoroutine(delayTextandButton());
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public IEnumerator delayTextandButton()
    {
        yield return new WaitForSeconds(3f);
        Time.timeScale = 0f;
        winText.SetActive(true);
        yield return new WaitForSeconds(3f);
        continueButton.SetActive(true);

    }
}
