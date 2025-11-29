using UnityEngine;

public class DestroyTrigger : MonoBehaviour
{
    void OnTriggerExit(Collider collider)
    {
        if (collider.CompareTag("Obstacle"))
        {
            if (collider.transform.parent != null)
                Destroy(collider.transform.parent.gameObject);
            else
                Destroy(collider.gameObject);
        }
    }
}
