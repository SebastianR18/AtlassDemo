using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class WandSpell : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private Transform firePoint;
    [SerializeField] private float maxDistance = 50f;
    [SerializeField] private LayerMask collisionLayers;
    [SerializeField] private float trailDuration = 0.1f;

    [Header("Recoil Settings")]
    [SerializeField] private float recoilForce = 5f;
    private Rigidbody2D playerRb; // Para empujar al jugador

    [Header("Visuals")]
    [SerializeField] private LineRenderer lineRenderer;

    private Camera cam;

    void Start()
    {
        cam = Camera.main;
        
        // Buscamos el Rigidbody2D en el padre (el objeto Jugador)
        playerRb = GetComponentInParent<Rigidbody2D>();

        if (lineRenderer == null) lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.positionCount = 0; 
    }

[Header("Cooldown Settings")]

[SerializeField] private float fireRate = 0.5f; // Segundos entre disparos
private float nextFireTime = 0f; // Momento exacto en el que podrá volver a disparar

// ... dentro del Update ...

void Update()
{
    // Verificamos: ¿Se pulsó el clic? Y ¿Ya pasó el tiempo de espera?
    if (Mouse.current.leftButton.wasPressedThisFrame && Time.time >= nextFireTime)
    {
        ShootHitscan();
        // Calculamos cuándo será el próximo disparo permitido
        nextFireTime = Time.time + fireRate;
    }
}
    void ShootHitscan()
    {
        Vector2 mousePos = cam.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        Vector2 direction = (mousePos - (Vector2)firePoint.position).normalized;

        // --- LÓGICA DE RETROCESO ---
        if (playerRb != null)
        {
            // Aplicamos la fuerza en la dirección opuesta (-direction)
            // Usamos Impulse porque es un disparo instantáneo
            playerRb.AddForce(-direction * recoilForce, ForceMode2D.Impulse);
        }

        // --- LÓGICA DEL RAYO (Igual que antes) ---
        RaycastHit2D hit = Physics2D.Raycast(firePoint.position, direction, maxDistance, collisionLayers);
        Vector2 endPoint = hit.collider != null ? hit.point : (Vector2)firePoint.position + (direction * maxDistance);

        StartCoroutine(ShowTrail(firePoint.position, endPoint));
    }

    IEnumerator ShowTrail(Vector3 start, Vector3 end)
    {
        lineRenderer.positionCount = 2;
        lineRenderer.SetPosition(0, start);
        lineRenderer.SetPosition(1, end);
        yield return new WaitForSeconds(trailDuration);
        lineRenderer.positionCount = 0;
    }
}