using UnityEngine;

public class PauseExitLogic : MonoBehaviour
{
    [SerializeField] private GameObject pauseGo;

    private bool isPaused;

    private void Start()
    {
        isPaused = false;
    }

    private void Update()
    {
        if (Input.GetKeyUp(KeyCode.Escape))
        {
            Paused();
            pauseGo.SetActive(isPaused);
        }
    }

    public void Paused()
    {
        isPaused = !isPaused;
        Time.timeScale = isPaused ? 0 : 1;
    }

    public void Exit()
    {
        Application.Quit();
    }
}
