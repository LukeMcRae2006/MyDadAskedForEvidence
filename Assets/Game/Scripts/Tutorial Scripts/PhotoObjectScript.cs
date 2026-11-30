using UnityEngine;

public class PhotoObjectScript : MonoBehaviour, IPhotographable
{
    //this script is for the tutorial, to check if the player is taking a photo of the right object
    public bool isInCamera = false;    
    //checking if object has been captured by camera
    private bool objectHasBeenCaptured = false;
    void Update()
    {
        if (isInCamera)
        {
            //if this object is in the camera check if the player has taken a photo
            if (CameraController.Instance.isTakingPhoto == true && objectHasBeenCaptured == false)
            {
                //object is in camera, and player is taking photo so tell tutorial manager
                objectHasBeenCaptured = true;
                TutorialManager.Instance.IncreaseTutorialState();
            }
        }
    }

    public void SetInCameraBool(bool isInCamera)
    {
        this.isInCamera = isInCamera;
    }
}
