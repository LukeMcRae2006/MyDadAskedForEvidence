
using UnityEngine;
using TMPro;
using System.Collections;
using System.Collections.Generic;
public class TutorialManager : MonoBehaviour
{
    //queue for the text
    private Queue<string> textQueue = new Queue<string>();
    [Header("Reference To The UI Text")]
    [SerializeField] private TMP_Text uiText;
    [Header("Reference To Text Timing")]
    [SerializeField] private float timeBtwTexts;
   
    [Header("Reference To Audio")]
    [SerializeField] private AudioSource uiAudio;
    //is displaying bool to check if text is running
    private bool isDisplaying = false;

    [Header("Tutorial Progress")]
    public TutorialState state;
    private int currentTaskIndex = 1;

    //state check if they already ran. Basically we do this so state1 doesnt show a text like a million times
    private bool stateRan = false;
    
    [Header("Reference to Script Objects For Tutorial")]
    [SerializeField] private PhotoObjectScript bearPhotoScript, ballPhotoScript;
    [SerializeField] private GameObject creatureObject;
    [SerializeField] private BedScript bedScript;
    

    public static TutorialManager Instance;
    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
        }
    }


    public enum TutorialState
    {
        task1, //take photo of teddy bear
        task2, //take photo of the ball
        task3, //take photo of object in closet....
        task4, //get into bed, doing this goes to the next level
        task5 //check if player is in bed
          

    }

    private void Update()
    {
        if (stateRan == false) //check if the state already ran
        {
            switch (state)
            {




                case TutorialState.task1:
                    Task1();
                    break;
                case TutorialState.task2:
                    Task2();
                    break;
                case TutorialState.task3:
                    Task3();
                    break;
                case TutorialState.task4:
                    Task4();
                    break;
                case TutorialState.task5:
                    Task5();
                    break;
               



            }
        }
    }

    #region States
    private void Task1()
    {
        stateRan = true;
        
        ShowText("Take A Photo Of Gilbin The Bear (RMB) -> (LMB)");
        bearPhotoScript.enabled = true;
    }

    private void Task2()
    {
        stateRan = true;
        ShowText("Hmm..");
        ShowText("Let's Take A Photo Of The Ball!");
        ballPhotoScript.enabled = true;

    } 
    
    private void Task3()
    {
        stateRan = true;
        ShowText("Huh?..");
        ShowText("I heard something in the closet, let's take a photo of it!");
        creatureObject.SetActive(true);
    }

    private void Task4()
    {
        stateRan = true;
        
        ShowText("Oh?...");
        ShowText("I think it's gone?");
        ShowText("Let's delete those photots and go to sleep..");
        ShowText("Edit [E] and delete photos [LMB] before sleeping");
        bedScript.enabled = true;
        state = TutorialState.task5;
        stateRan = false;


    }

    private void Task5()
    {
        //check if player is resting, if so onto next level
      
        if(PlayerController.Instance.playerState == PlayerController.PlayerState.Resting)
        {
            
            if(GameManager.Instance != null){
            GameManager.Instance.LoadLevel();
           
            }
           
            
        }
    }


    #endregion

    #region Increase State
    public void IncreaseTutorialState()
    {
        currentTaskIndex += 1;
        string newState = "task"+currentTaskIndex;
        if (System.Enum.TryParse(newState, out TutorialState parsedState))
        {
            state = parsedState;
        }
        stateRan = false;
    }

    #endregion


    #region UI Text
    public void ShowText(string message)
    {
        Debug.Log("Enqueing message");
        textQueue.Enqueue(message);
        if (isDisplaying == false)
        {
            StartCoroutine(DisplayText());
        }
    }
    //how i want the tutorial text to work
    /* Create a queue so you can add text into the queue, if the current text is the last text in the queue, keep it on screen
     * if not then we will wait timeBtwTexts and then display that text
     */
    private IEnumerator DisplayText()
    {
     
        isDisplaying = true;
        //play text pop up audio
        uiAudio.Play();
        //grab text from queue and remove it
        uiText.text = textQueue.Dequeue();
        //wait to check for any other texts
        yield return new WaitForSeconds(timeBtwTexts);
        if (textQueue.Count <= 0 )
        {
            //if this is the last text in the queue, do not play anything else, just keep this text on screen and return;
            //make isdisplaying false since we can now call any future texts and there are no one after this as of now
            isDisplaying = false;
            yield break;
            
        }
        //this means we have another text in our queue so call DisplayText
       
        
        StartCoroutine(DisplayText());

       
    }
    #endregion


}
