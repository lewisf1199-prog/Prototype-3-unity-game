using UnityEngine;
using UnityEngine.SceneManagement;
public class MenuController : MonoBehaviour
{
    public string levelSceneName = "MainMenu";

    public void PlayStanderd()
        {
        GameManager.Instance.currentMode = GameMode.Standard;
        SceneManager.LoadScene(levelSceneName);
        }
    public void PlayTimeTrial()
    {
        GameManager.Instance.currentMode = GameMode.TimeTrial;
        SceneManager.LoadScene(levelSceneName);
    }
    public void PlayElimination()
    {
        GameManager.Instance.currentMode = GameMode.Elimination;
        SceneManager.LoadScene(levelSceneName);
    }
}
