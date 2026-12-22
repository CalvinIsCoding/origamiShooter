using System.Collections;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class VictoryScreen : MonoBehaviour
{
    public GameObject winText;
    public GameObject continueButton;
    public GameObject VictoryMenu;
    public GameObject quitButton;
    public ExpandingCircle[] circle;
    public GameObject fireActivator;
    void Start()
    {
        winText.SetActive(false);
        continueButton.SetActive(false);
        quitButton.SetActive(false);
    }
    private void OnEnable()
    {
        circle = FindObjectsByType<ExpandingCircle>();
        fireActivator = FindAnyObjectByType<FireActivator>().gameObject;
        StartCoroutine(delayTextandButton());
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public IEnumerator delayTextandButton()
    {
        yield return new WaitForSecondsRealtime(5f);
        Time.timeScale = 0f;
        winText.SetActive(true);
        yield return new WaitForSecondsRealtime(3f);
        continueButton.SetActive(true);
        quitButton.SetActive(true);

    }
    public void QuitButton()
    {
        SceneManager.LoadScene("Title Screen");
    }
    public void UnPause()
    {
        if (circle != null)
        {
            for (int i = 0; i < circle.Length; i++)
            {
                circle[i].shrink = true;
                Destroy(circle[i].gameObject, circle[i].shrinkTime);
            }
            
        }
        
        fireActivator.transform.position = Vector3.zero;
      //  hovering = false;
        VictoryMenu.SetActive(false);

        Time.timeScale = 1;
    }
}
