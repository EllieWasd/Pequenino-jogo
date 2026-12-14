using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public int moedas;
    public int pontos;
    public int faseAtual = 1;

    // Moedas já coletadas nesta fase
    private HashSet<string> moedasColetadas = new HashSet<string>();

    // "Foto" do progresso no momento em que o checkpoint foi ativado
    public bool temCheckpoint;
    public Vector3 checkpointPosicao;
    private HashSet<string> checkpointMoedas = new HashSet<string>();
    public int checkpointMoedasQtd;
    public int checkpointPontos;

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

    public void ColetarMoeda(int valorEmPontos, string idMoeda)
    {
        moedasColetadas.Add(idMoeda);
        moedas++;
        pontos += valorEmPontos;
    }

    public bool MoedaJaColetada(string idMoeda)
    {
        return moedasColetadas.Contains(idMoeda);
    }

    // Chamado no começo de cada fase: zera moedas e a lista de coletadas
    public void IniciarFase(int numeroFase)
    {
        faseAtual = numeroFase;
        moedas = 0;
        pontos = 0;
        moedasColetadas.Clear();
        temCheckpoint = false;
    }

    // Guarda o progresso atual como checkpoint
    public void SalvarCheckpoint(Vector3 posicao)
    {
        temCheckpoint = true;
        checkpointPosicao = posicao;
        checkpointMoedas = new HashSet<string>(moedasColetadas);
        checkpointMoedasQtd = moedas;
        checkpointPontos = pontos;

        Debug.Log("Checkpoint salvo com " + checkpointMoedasQtd + " moedas e " + checkpointPontos + " pontos.");
    }
}