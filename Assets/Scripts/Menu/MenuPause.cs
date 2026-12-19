using UnityEngine;
using UnityEngine.InputSystem;

public class NewMonoBehaviourScript : MonoBehaviour
{
    PlayerInput playerInput;
    InputAction pauseAction;
    bool isPause = false;

    [SerializeField] GameObject menuPauseUI;
    void Start()
    {
        playerInput = GetComponent<PlayerInput>();
        pauseAction = playerInput.actions.FindAction("Pause");

        menuPauseUI.SetActive(false);
        pauseAction.Enable();

        pauseAction.performed += SetPause;
    }


    void SetPause(InputAction.CallbackContext callback)
    {
        if (isPause)
        {
            setGameIsPause();
        }

        else 
        {
            setGameUnPause();
        }
    }

    void Update()
    {
        
    }

    public void setGameUnPause()
    {
        isPause = true;
        Time.timeScale = 0.01f;
        menuPauseUI.SetActive(true);
    }
    public void setGameIsPause()
    { 
        isPause = false; 
        Time.timeScale = 1f;
        menuPauseUI.SetActive(false);
    }
}
