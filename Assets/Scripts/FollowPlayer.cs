
using UnityEngine;

public class FollowPlayer : MonoBehaviour
{
    private Transform player;
    void Start()
    {
        player = GameObject.Find("Player").transform;
    }
    void Update()
    {
        Vector3 newPos = new Vector3(0, 0, player.position.z);
        transform.position = newPos;
    }
}
