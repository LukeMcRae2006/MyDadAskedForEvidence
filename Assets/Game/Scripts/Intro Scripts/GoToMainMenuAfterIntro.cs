using UnityEngine;

public class GoToMainMenuAfterIntro : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //intro is 14 seconds long
        Invoke("GoToMainMenu", 14f);
    }

    void GoToMainMenu()
    {
               UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
    }

   
}
