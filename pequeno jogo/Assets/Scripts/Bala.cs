using UnityEngine;

public class Bala : MonoBehaviour
{
    public float velocidade = 8f;

    private Transform alvo;
    private BalaPool pool;

    public void Preparar(Vector3 origem, Transform alvoMoeda, BalaPool poolDeOrigem)
    {
        transform.position = origem;
        alvo = alvoMoeda;
        pool = poolDeOrigem;
    }

    private void Update()
    {
        if (alvo == null || !alvo.gameObject.activeInHierarchy)
        {
            pool.Devolver(this);
            return;
        }

        transform.position = Vector3.MoveTowards(transform.position, alvo.position, velocidade * Time.deltaTime);

        if (Vector3.Distance(transform.position, alvo.position) < 0.2f)
        {
            alvo.SendMessage("LevarTiro", SendMessageOptions.DontRequireReceiver);
            pool.Devolver(this);
        }
    }
}