using UnityEngine;
using System.Collections;

public class OnTriggerGoToMainMenu : MonoBehaviour
{

    [SerializeField] private GameObject DemoUI;
   private void OnTriggerEnter(Collider other)
   {

    StartCoroutine(EndDemo());

   }


   private IEnumerator EndDemo()
   {
    DemoUI.SetActive(true);
    yield return new WaitForSeconds(1f);
    if(GameManager.Instance != null)
        {
            GameManager.Instance.LoadMainMenu();
        }
   }
}
