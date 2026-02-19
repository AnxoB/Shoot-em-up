using UnityEngine;

public class ShootController : MonoBehaviour
{
    // Velocidad de los disparos
    [SerializeField] float speed;

    // Tiempo que duran los disparos antes de autodestruirse
    [SerializeField] float lifetime;

    [SerializeField] GameObject hit;

    [SerializeField] int pointsPerEnemy = 100;
    void Start()
    {
        // Destruir el disparo después de un cierto tiempo
        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        // Mover el disparo hacia arriba
        transform.Translate(Vector3.up * speed * Time.deltaTime);
    }

    // Método para destruir el disparo cuando sale de la pantalla
    void OnBecameInvisible()
    {
        Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Si impactamos contra una nave enemiga
        if (other.CompareTag("Enemy"))
        {
            Instantiate(hit, transform.position, Quaternion.identity);
            
            // --- NUEVO: Llamamos al GameManager para sumar los puntos ---
            if (GameManager.GetInstance() != null)
            {
                GameManager.GetInstance().AddScore(pointsPerEnemy);
            }
        }
        
        Destroy(other.gameObject);
        Destroy(gameObject);
    }
}
