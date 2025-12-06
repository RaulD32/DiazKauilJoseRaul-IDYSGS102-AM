using UnityEngine;

public class TriggerNivel : MonoBehaviour
{
    public enum TipoTrigger
    {
        Ganar,
        Perder
    }

    public TipoTrigger tipo;

    private void OnTriggerEnter2D(Collider2D otro)
    {
        // Verificamos si es el Jugador o la Carga usando Tags
        if (otro.CompareTag("Player") || otro.CompareTag("Carga"))
        {
            if (tipo == TipoTrigger.Perder)
            {
                Debug.Log("Chocaste con un obstáculo: " + gameObject.name);
                GameManager.Instancia.MostrarDerrota();
            }
            else if (tipo == TipoTrigger.Ganar)
            {
                // Solo ganamos si la carga llega
                if (otro.CompareTag("Carga"))
                {
                    Debug.Log("Llegaste a la meta");
                    GameManager.Instancia.MostrarVictoria();
                }
            }
        }
    }
}