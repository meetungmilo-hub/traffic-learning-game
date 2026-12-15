using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TMPro;

public class SpeedUIManager : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI speedText;
    [SerializeField] TextMeshProUGUI distanceText;
    [SerializeField] Carcontroller1 Carcontroller1;
    [SerializeField] Transform carTransform;
    private float speed = 0f;       
    private float distance = 0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        DistanceUI();
        SpeedUI();
    }
    void DistanceUI()
    {
        distance = carTransform.position.z / 1000;
        distanceText.text = distance.ToString("0.00"+"Km");
    }
    void SpeedUI()
    {
        speed = Carcontroller1.GetSpeed();
        speedText.text = speed.ToString("0" + "Km/h");
    }
}
