using Unity.FPS.Game;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class BBController : MonoBehaviour
{
    [Header("Configurações da BB")]
    [Tooltip("Massa da BB em gramas (g). Valor padrão é 0.20g.")]
    public float MassInGrams = 0.20f;

    [Tooltip("Raio da BB em milímetros (mm). Padrão é 3mm para uma BB de 6mm.")]
    public float RadiusInMillimeters = 3f;

    [Tooltip("Quantidade de dano que a BB causa ao atingir um inimigo.")]
    public float Damage = 10f;

    [Header("Efeito Hop-up (Magnus)")]
    [Tooltip("Controla a força do efeito de sustentação (backspin). Ajuste para calibrar a trajetória.")]
    public float BackspinDrag = 0.05f;

    private Rigidbody rb;
    private float radiusInMeters;
    private float crossSectionalArea;

    private const float AirDensity = 1.225f; 
    private const float DragCoefficient = 0.47f;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();

        rb.mass = MassInGrams / 1000f; 
        radiusInMeters = RadiusInMillimeters / 1000f; 

        crossSectionalArea = Mathf.PI * radiusInMeters * radiusInMeters;

        rb.useGravity = true; 
        rb.angularDrag = 0.05f;
        rb.drag = 0f; 
    }

    void FixedUpdate()
    {
        if (rb.velocity.sqrMagnitude > 0.01f)
        {
            ApplyAirDrag();
            ApplyMagnusEffect();
        }
    }

    /// <summary>
    /// Calcula e aplica a força de arrasto do ar, que desacelera a BB.
    /// </summary>
    private void ApplyAirDrag()
    {
        
        float speedSqr = rb.velocity.sqrMagnitude; 
        float dragForceMagnitude = 0.5f * AirDensity * speedSqr * DragCoefficient * crossSectionalArea;

        Vector3 dragForce = -rb.velocity.normalized * dragForceMagnitude;

        rb.AddForce(dragForce, ForceMode.Force);
    }

    /// <summary>
    /// Calcula e aplica a força de sustentação (Efeito Magnus) para simular o Hop-up.
    /// </summary>
    private void ApplyMagnusEffect()
    {
        float speed = rb.velocity.magnitude;
        float liftForceMagnitude = Mathf.Sqrt(speed) * BackspinDrag;

        Vector3 liftDirection = Vector3.Cross(rb.velocity.normalized, transform.right);
        Vector3 liftForce = liftDirection * liftForceMagnitude;

        rb.AddForce(liftForce, ForceMode.Force);
    }

    /// <summary>
    /// Método público para inicializar a BB com a velocidade calculada pela arma.
    /// </summary>
    public void Initialize(Vector3 initialVelocity)
    {
        if (rb == null) rb = GetComponent<Rigidbody>();
        rb.AddForce(initialVelocity, ForceMode.VelocityChange);
    }

    /// <summary>
    /// Chamado automaticamente pelo motor de física da Unity quando esta BB colide com outro objeto.
    /// </summary>
    /// <param name="collision">Contém informações sobre a colisão.</param>
    void OnCollisionEnter(Collision collision)
    {
        Health enemyHealth = collision.gameObject.GetComponentInParent<Health>();

        if (enemyHealth != null)
        {
            enemyHealth.TakeDamage(Damage, this.gameObject);
        }

        Destroy(gameObject);
    }
}