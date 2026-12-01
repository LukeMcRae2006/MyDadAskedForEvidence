using UnityEngine;

public class BedScript : MonoBehaviour, IInteractable
{
  private bool playerInBed = false;
    [SerializeField] private AudioSource bedAudio;
    [SerializeField] private AudioClip getInClip, getOutClip;

    private void Start()
    {
        if(PlayerController.Instance != null )
        {
            if(PlayerController.Instance.playerState == PlayerController.PlayerState.Resting){
            playerInBed = true;
            }
        }
        else
        {
            playerInBed = false;
        }
    }
    public void Interact()
    {
        if(playerInBed)
        {
            playerInBed = false;
            PlayerController.Instance.CrawlOutOfBed();
            bedAudio.clip = getOutClip;
        }
        else
        {
            playerInBed = true;
            PlayerController.Instance.CrawlIntoBed();
            bedAudio.clip = getInClip;
        }
        
        bedAudio.Play();
    }
}
