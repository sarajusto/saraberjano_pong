using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using Unity.VisualScripting;
using UnityEngine.SceneManagement;


public class game_manager : MonoBehaviour
{
    public int puntosjugador1;
    public int puntosjugador2;
    public string pointsCount;
    public AudioClip pointScoredsound;
    public AudioClip victory;
    public AudioSource _audioSource;
    float pointsToWin = 5;
    public TextMeshProUGUI marcadorText;
    
    void Start()
    {
        pointsCount = puntosjugador1 + "|" + puntosjugador2;
        Debug.Log(pointsCount);

    }
   
    private void Update()
    {
        pointsCount = puntosjugador1 + "|" + puntosjugador2;
        marcadorText.text = pointsCount;
        
        if(puntosjugador1>= pointsToWin || puntosjugador2 >= pointsToWin)
        {
            _audioSource.clip = victory;
        }
        else
        {
            _audioSource.clip = pointScoredsound;
        }
    }
    public void UdeatePointsText()
    {
        pointsCount = puntosjugador1 + "|" + puntosjugador2;
        marcadorText.text = pointsCount;
        if (puntosjugador1 == 5 || puntosjugador2 == 5)
        {
            SceneManager.LoadScene(0);

        }
    }


} 


