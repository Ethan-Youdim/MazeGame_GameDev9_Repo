using UnityEngine;
using UnityEngine.SceneManagement;

public class ButtonManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    public void StartGame() // name of action
    {
        SceneManager.LoadScene("Game"); // actual action (in this case loading scene: Game)
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
