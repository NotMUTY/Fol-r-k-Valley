using UnityEngine;

public class CollisionSound : MonoBehaviour
{
    private AudioSource audioSource;
    public float minVelocity = 1.0f; // Sesin çalması için gereken minimum düşüş hızı

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void OnCollisionEnter(Collision collision)
    {
        // Çarpışma hızını kontrol et (çok hafif temaslarda ses çalmaması için)
        if (collision.relativeVelocity.magnitude > minVelocity)
        {
            // Eğer ses zaten çalıyorsa baştan başlatır veya üst üste bindirir
            audioSource.PlayOneShot(audioSource.clip);
        }
    }
}