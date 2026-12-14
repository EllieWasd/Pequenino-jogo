using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    public float velocidade = 5f;
    public float forcaPulo = 7f;

    private Rigidbody rb;
    private bool noChao;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        if (Keyboard.current == null) return;

        // Movimento: A/D ou setas
        float horizontal = 0f;
        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) horizontal = -1f;
        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) horizontal = 1f;

        Vector3 velAtual = rb.linearVelocity;
        rb.linearVelocity = new Vector3(horizontal * velocidade, velAtual.y, 0f);

        // Pulo: barra de espaço, só quando estiver no chão
        if (Keyboard.current.spaceKey.wasPressedThisFrame && noChao)
        {
            rb.AddForce(Vector3.up * forcaPulo, ForceMode.VelocityChange);
            noChao = false;
        }
    }

    // Detecta quando o robô encosta em algo por baixo
    private void OnCollisionEnter(Collision collision)
    {
        foreach (ContactPoint contato in collision.contacts)
        {
            if (contato.normal.y > 0.5f)
            {
                noChao = true;
            }
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        noChao = false;
    }
}