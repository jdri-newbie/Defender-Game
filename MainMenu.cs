using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public string sceneName;

    public void OnClickPlay()
    {
        SceneManager.LoadScene(sceneName); // loads the first game scene
    }

    public void OnClickExit()
    {
        Application.Quit(); // closes the game
    }
    
}
