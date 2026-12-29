using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// MAIN MENU: the first screen of the game.
/// Each button calls one of these public methods from its On Click () list.
/// Put it on an empty object called "MainMenuController" in the MainMenu scene.
/// </summary>
public class MainMenuController : MonoBehaviour
{
    [Tooltip("Scene that the PLAY button opens.")]
    [SerializeField] private string museumScene = "Museum";

    [Tooltip("Panel with the title and the PLAY, HOW TO PLAY and QUIT buttons.")]
    [SerializeField] private GameObject menuPanel;

    [Tooltip("Panel with the controls.")]
    [SerializeField] private GameObject howToPlayPanel;

    private void Start()
    {
        ShowMenu();
    }

    /// <summary>PLAY: starts a new heist, always from attempt 1 and with no room memory.</summary>
    public void Play()
    {
        // The session survives when the scene changes. If there is an old one, remove it,
        // so the museum starts with a new one.
        if (HeistSessionManager.Instance != null)
        {
            Destroy(HeistSessionManager.Instance.gameObject);
        }

        SceneManager.LoadScene(museumScene);
    }

    /// <summary>HOW TO PLAY: hides the menu and shows the controls.</summary>
    public void ShowHowToPlay()
    {
        menuPanel.SetActive(false);
        howToPlayPanel.SetActive(true);
    }

    /// <summary>BACK: hides the controls and shows the menu again.</summary>
    public void ShowMenu()
    {
        menuPanel.SetActive(true);
        howToPlayPanel.SetActive(false);
    }

    /// <summary>QUIT: closes the game. It only works in the compiled game, not inside Unity.</summary>
    public void Quit()
    {
        Debug.Log("QUIT");
        Application.Quit();
    }
}