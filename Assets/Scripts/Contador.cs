using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Contador : MonoBehaviour
{
    public TextMeshProUGUI textoTiempo;
    float tiempo = 0f;
    public bool jugando = true;

    // Start is called before the first frame update
    void Start()
    {
        if (jugando == true)
        {
            tiempo += Time.deltaTime;
            textoTiempo = tiempo.ToString("F2") + "s";
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
