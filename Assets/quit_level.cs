using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class quit_level : MonoBehaviour
{
    
    public void quit()
    {
        SceneManager.LoadScene("choose_level");
    }
}
