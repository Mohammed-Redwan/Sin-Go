using UnityEngine;
using UnityEngine.SceneManagement;

public class WinWindow : MonoBehaviour
{
    public GameObject winWidow;
    public string nextLevel;
    public void NextLevel()
    {
        SceneManager.LoadScene(nextLevel);
    }
    public void GoToMenu()
    {
        SceneManager.LoadScene("Menu");
    }

    public void ShowWinWidow()
    {
        winWidow.SetActive(true);
    }
}
