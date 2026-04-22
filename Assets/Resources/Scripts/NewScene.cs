using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine;

public class NewScene : MonoBehaviour
{
    public void LoadScene(string newscene)
    {
        SceneManager.LoadScene(newscene);
    }
}
