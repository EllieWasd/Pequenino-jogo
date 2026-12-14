using UnityEngine;

public class Moeda : MonoBehaviour
{
    // Pequena: 5 tiros e vale 1 ponto
    // Grande: 10 tiros e vale 3 pontos
    public int tirosNecessarios = 5;
    public int valor = 1;

    private int tirosRecebidos = 0;
    private string idMoeda;

    private void Awake()
    {
        // Cada moeda ganha um nome único dentro da fase
        idMoeda = gameObject.scene.name + "_" + gameObject.name;
    }

    private void Start()
    {
        // Se já foi coletada antes, some logo ao começar
        if (GameManager.Instance != null && GameManager.Instance.MoedaJaColetada(idMoeda))
        {
            gameObject.SetActive(false);
        }
    }

    // Chamado automaticamente pela Bala quando ela chega na moeda
    public void LevarTiro()
    {
        tirosRecebidos++;

        if (tirosRecebidos >= tirosNecessarios)
        {
            Coletar();
        }
    }

    private void Coletar()
    {
        GameManager.Instance.ColetarMoeda(valor, idMoeda);
        gameObject.SetActive(false);
    }
}