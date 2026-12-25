using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class ClearScreen : MonoBehaviour
{
    public void Replay()
    {
        SceneManager.LoadScene("MiniGame");
    }
}
