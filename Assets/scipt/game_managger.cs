using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using Unity.VisualScripting;


public class game_manager : MonoBehaviour
{
    public int puntosjugador1;
    public int puntosjugador2;
    public string pointsCount;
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
    }
    public void UdeatePointsText()
    {
        pointsCount = puntosjugador1 + "|" + puntosjugador2;
        marcadorText.text = pointsCount;
        
    }


} 


