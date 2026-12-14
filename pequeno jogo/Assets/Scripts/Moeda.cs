using UnityEngine;

public class Moeda : MonoBehaviour
{
  
    public int tirosNecessarios = 5;
    public int valor = 1;

    private int tirosRecebidos = 0;

    // Chamado automaticamente pela Bala quando ela chega na moeda
    public void LevarTiro()
    {
        Debug.Log("Moeda recebeu tiro: " + tirosRecebidos + " de " + tirosNecessarios);
        tirosRecebidos++;

        if (tirosRecebidos >= tirosNecessarios)
        {
            Coletar();
        }
    }

    private void Coletar()
    {
        GameManager.Instance.ColetarMoeda(valor);
        gameObject.SetActive(false);
    }
}