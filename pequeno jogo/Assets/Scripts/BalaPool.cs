using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Pool;

public class BalaPool : MonoBehaviour
{
    public Bala balaPrefab;
    public Transform pontoDeTiro;
    public int capacidadeInicial = 20;
    public int tamanhoMaximo = 100;

    private ObjectPool<Bala> pool;

    private void Awake()
    {
        pool = new ObjectPool<Bala>(
            CriarBala,
            PegarBala,
            DevolverBala,
            DestruirBala,
            true,
            capacidadeInicial,
            tamanhoMaximo);
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.jKey.wasPressedThisFrame)
        {
            Atirar();

        }
    }

    public void Atirar()
    {
        GameObject moeda = EncontrarMoedaMaisProxima();
        if (moeda == null) return;

        Vector3 origem = pontoDeTiro != null
            ? pontoDeTiro.position
            : transform.position + Vector3.up;

        Bala bala = pool.Get();
        bala.Preparar(origem, moeda.transform, this);
        Debug.Log("PontoDeTiro: " + origem + " | Bala: " + bala.transform.position + " | Robô: " + transform.position + " | Escala do robô: " + transform.lossyScale);
    }

    public void Devolver(Bala bala)
    {
        pool.Release(bala);
    }

    private GameObject EncontrarMoedaMaisProxima()
    {
        GameObject[] moedas = GameObject.FindGameObjectsWithTag("Moeda");
        GameObject maisProxima = null;
        float menorDistancia = Mathf.Infinity;
        Vector3 origem = pontoDeTiro != null ? pontoDeTiro.position : transform.position;

        foreach (GameObject moeda in moedas)
        {
            float distancia = Vector3.Distance(origem, moeda.transform.position);
            if (distancia < menorDistancia)
            {
                menorDistancia = distancia;
                maisProxima = moeda;
            }
        }

        return maisProxima;
    }

    private Bala CriarBala()
    {
        return Instantiate(balaPrefab);
    }

    private void PegarBala(Bala bala)
    {
        bala.gameObject.SetActive(true);
    }

    private void DevolverBala(Bala bala)
    {
        bala.gameObject.SetActive(false);
    }

    private void DestruirBala(Bala bala)
    {
        Destroy(bala.gameObject);
    }
}