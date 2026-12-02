using NUnit.Framework.Constraints;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;


public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    [Header("Loading Levels")]
    public int currentLevelIndex;
    public int nextLevelIndex;
    private Coroutine loadToScene;
    [SerializeField] private Animator loadingUI;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        loadingUI.SetBool("Loading", false);
        currentLevelIndex = UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex;

    }

    private void OnEnable()
    {
        UnityEngine.SceneManagement.SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        UnityEngine.SceneManagement.SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        //when a scene loads exit from the loadingui state
        loadingUI.SetBool("Loading", false);
        loadToScene = null;
        currentLevelIndex =  UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex;
    }

    public void SetNextLevel(int currentIndex)
    {

    }





    public void LoadLevel()
    {
        if(loadToScene == null)
        {
            loadToScene = StartCoroutine(LoadToScene(currentLevelIndex+1));
           
        }
    }

    public void LoadMainMenu()
    {
        
        UnityEngine.SceneManagement.SceneManager.LoadScene(0);
       
    }

    private IEnumerator LoadToScene(int index)
    {
        //set loadingUI's bool, loading, to true
        loadingUI.SetBool("Loading", true);
        yield return new WaitForSeconds(2f);
        //note for next time, do not make a public singleton called scene manager... 
        Debug.Log("About To Load Scene With Index: " + index);
        UnityEngine.SceneManagement.SceneManager.LoadScene(index);
       
    }

    
}
