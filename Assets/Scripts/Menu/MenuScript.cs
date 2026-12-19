using NUnit.Framework.Constraints;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuScript : MonoBehaviour
{
    [SerializeField] GameObject menuPlane;
    [SerializeField] GameObject menuLoad;

    void Start()
    {
        menuLoad.SetActive(false);
    }
    public void StartGame()
    {
        SceneManager.LoadScene(1);
    }
    public void OpenLoadMenu()
    {
        menuLoad.SetActive(true);
    }
    public void CloseLoadmenu()
    {
        menuLoad.SetActive(false);
    }
    public void ExitGame()
    {
        Application.Quit();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
