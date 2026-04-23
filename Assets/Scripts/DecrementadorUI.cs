using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class DecrementadorUI : MonoBehaviour
{
    public TMP_InputField inputNumero;
    public TMP_Text textoResultado;

    public void RestarUno()
    {
        int numero;

        if (int.TryParse(inputNumero.text, out numero))
        {
            int resultado = numero - 1;

            textoResultado.text = "Resultado: " + resultado;
        }
        else
        {
            textoResultado.text = "Ingresa un numero valido";
        }
    }
}



