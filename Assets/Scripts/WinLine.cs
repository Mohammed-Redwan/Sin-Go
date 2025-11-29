using UnityEngine;

public class WinLine : MonoBehaviour
{
    void Awake()
    {
        Time.timeScale = 1;
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GameObject.Find("Win Window")?.GetComponent<WinWindow>().ShowWinWidow();
            Time.timeScale = 0;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }
}