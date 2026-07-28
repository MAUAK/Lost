using UnityEngine;

public class GameManager : MonoBehaviour
{
    public GameObject pauseScreen;
    public Score scoreScript;
    
    public void pause(){
        pauseScreen.SetActive(true);
        scoreScript.StopScoring();
        Time.timeScale = 0f;
    }

    public void resume(){
        pauseScreen.SetActive(false);
        scoreScript.isScoring = true;
        Time.timeScale = 1f;
    }
}
