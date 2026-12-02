using UnityEngine;

public class OnTriggerGoToMainMenu : MonoBehaviour
{
   private void OnTriggerEnter(Collider other)
   {
    if(GameManager.Instance != null)
    {
        GameManager.Instance.LoadMainMenu();
    }
   }
}
