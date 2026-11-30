using UnityEngine;

public class CameraHitDetection : MonoBehaviour
{
    public bool isCreatureInCamera = false;

    void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag("Creature"))
        {
            isCreatureInCamera = true;
        }

        if (other.gameObject.GetComponent<IPhotographable>() != null)
        {
            other.gameObject.GetComponent<IPhotographable>().SetInCameraBool(true);
        }

        Debug.Log(other.gameObject.name);

    }

    void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Creature"))
        {
            isCreatureInCamera = false; 
        }


        if (other.gameObject.GetComponent<IPhotographable>() != null)
        {
            other.gameObject.GetComponent<IPhotographable>().SetInCameraBool(false);
        }
    }


}
