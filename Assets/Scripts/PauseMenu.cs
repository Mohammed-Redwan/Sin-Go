using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public GameObject pauseMenu;
    public InputActionReference pause;

    void OnEnable()
    {
        pause.action.started += Pause;
    }
    void OnDisable()
    {
        pause.action.started -= Pause;
    }
    public void Pause(InputAction.CallbackContext context)
    {
        pauseMenu.SetActive(true);
        Time.timeScale = 0;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        AudioManager.Instance()?.PauseMusic();
    }
    public void BackToGame()
    {
        Time.timeScale = 1;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = true;
        AudioManager.Instance()?.ContinueMusic();
    }
    public void BackToMenu()
    {
        SceneManager.LoadScene("Menu");
    }

}
