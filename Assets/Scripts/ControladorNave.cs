using UnityEngine;
using UnityEngine.InputSystem;

public class ControladorNave : MonoBehaviour
{
    [Header("Configuración de Movimiento")]
    public float fuerzaElevacion = 10f;
    public float fuerzaLateral = 5f;

    [Header("Referencias Visuales")]
    public Renderer renderizadorPropulsor;
    public Color colorActivo = Color.yellow;
    private Color colorReposo;

    [Header("Referencias Externas")]
    public Rigidbody2D rbCarga;

    private Rigidbody2D rb;
    private bool juegoIniciado = false;
    private float inputHorizontal;
    private bool estaPropulsando = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        
        // Guardamos el color original para volver a él después
        if (renderizadorPropulsor != null)
        {
            colorReposo = renderizadorPropulsor.material.color;
        }

        // RF-01: Que no se caiga al principio
        rb.gravityScale = 0;

        if (rbCarga != null)
        {
            rbCarga.gravityScale = 0;
        }

        Debug.Log("Nave lista. Esperando primer input para activar gravedad.");
    }

    public void OnThrust(InputAction.CallbackContext contexto)
    {
        // Revisamos si apretó o soltó el botón
        if (contexto.performed)
        {
            if (!juegoIniciado)
            {
                juegoIniciado = true;
                
                // Activar gravedad de la Nave
                rb.gravityScale = 1;

                // Activar gravedad de la Carga
                if (rbCarga != null)
                {
                    rbCarga.gravityScale = 1;
                }

                Debug.Log("Juego iniciado: Gravedad activada.");
            }

            estaPropulsando = true;
            
            if (renderizadorPropulsor != null)
                renderizadorPropulsor.material.color = colorActivo;
        }
        else if (contexto.canceled)
        {
            estaPropulsando = false;

            if (renderizadorPropulsor != null)
                renderizadorPropulsor.material.color = colorReposo;
        }
    }

    public void OnSteer(InputAction.CallbackContext contexto)
    {
        inputHorizontal = contexto.ReadValue<float>();
    }
    
    void FixedUpdate()
    {
        if (!juegoIniciado) return;

        // Aplicar fuerza hacia arriba si estamos apretando espacio
        if (estaPropulsando)
        {
            rb.AddForce(Vector2.up * fuerzaElevacion);
        }

        // Aplicar fuerza lateral
        if (inputHorizontal != 0)
        {
            rb.AddForce(Vector2.right * inputHorizontal * fuerzaLateral);
        }
    }
}