using UnityEngine;
using UnityEngine.SceneManagement;

public class Startbutton : MonoBehaviour
{

    public void LoadScene(string Game)
    {
        SceneManager.LoadScene(Game);
    }

}
