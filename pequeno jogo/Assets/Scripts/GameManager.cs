using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public int moedas;     // quantas moedas o jogador coletou nesta fase
    public int pontos;     // pontuação total
    public int faseAtual = 1;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Chamado quando o robô coleta uma moeda
    public void ColetarMoeda(int valorEmPontos)
    {
        moedas++;
        pontos += valorEmPontos;
    }

    // Chamado no começo de cada fase: zera as moedas
    public void IniciarFase(int numeroFase)
    {
        faseAtual = numeroFase;
        moedas = 0;
    }

    // Usado ao carregar um checkpoint ou um save
    public void DefinirMoedas(int quantidade, int pontuacao)
    {
        moedas = quantidade;
        pontos = pontuacao;
    }
}