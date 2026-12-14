using UnityEngine;
using TMPro;

[RequireComponent(typeof(TextMeshProUGUI))]
public class HUD : MonoBehaviour
{
    private TextMeshProUGUI texto;

    private void Awake()
    {
        texto = GetComponent<TextMeshProUGUI>();
    }

    private void Update()
    {
        if (GameManager.Instance == null) return;

        texto.text = "Moedas: " + GameManager.Instance.moedas + "\nPontos: " + GameManager.Instance.pontos;
    }
}