using UnityEngine;
using UnityEngine.SceneManagement;

public class EscapeToMenu : MonoBehaviour
{
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            ExitToMenu();        }
    }

    private void ExitToMenu()
    {
        
        SceneManager.LoadScene("MainMenu");
    }
}