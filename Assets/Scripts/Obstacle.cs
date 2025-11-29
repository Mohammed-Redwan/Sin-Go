
using UnityEngine;

public class Obstacle : MonoBehaviour
{
    // Start is called before the first frame update
    private AudioClip disapear;
    [SerializeField] bool useTag = true;
    void Awake()
    {
        if (useTag)
            gameObject.tag = "Obstacle";
        if (GetComponent<Collider>() == null)
            gameObject.AddComponent<BoxCollider>();
        GetComponent<Collider>().isTrigger = true;
        disapear = Resources.Load<AudioClip>("Audio/Disapear");

    }

    void OnTriggerEnter(Collider collision)
    {
        if (collision.CompareTag("Player"))
        {
            GameObject.Find("Lose Window").GetComponent<LoseWindow>()?.Lose();
        }
    }
    void OnDestroy()
    {
        AudioManager.Instance()?.PlayOneShot(disapear, 0.9f);
    }
}
