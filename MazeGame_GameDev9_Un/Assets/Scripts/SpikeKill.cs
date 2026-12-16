using UnityEngine;
using UnityEngine.SceneManagement;

// combine object collision and scene loader
public class SpikeKill : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    //vairables
    public void OnCollisionEnter2D(Collision2D collision)
    {
        SceneManager.LoadScene("DeathScreen");    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
