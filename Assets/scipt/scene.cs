using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine;

public class SceneController  : MonoBehaviour
{
   public void StarGame()
   {
        SceneManager.LoadScene(1);
   }
    public void ExitGame()
    {
        Application.Quit();
    }
}  
