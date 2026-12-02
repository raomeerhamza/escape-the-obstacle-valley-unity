using UnityEngine;

/// <summary>Collectible coin. Spins and adds 1 to the score when the player touches it.</summary>
public class Coin : MonoBehaviour
{
    public float spinSpeed = 180f;
    bool collected;

    void Update()
    {
        // Coin is rotated 90 degrees on X (faces forward); spin around world Y like a real coin.
        transform.Rotate(0f, spinSpeed * Time.deltaTime, 0f, Space.World);
    }

    void OnTriggerEnter(Collider other)
    {
        if (collected) return;
        if (other.GetComponent<PlayerController>() == null) return;
        collected = true;
        if (GameManager.Instance != null) GameManager.Instance.AddCoin();
        Destroy(gameObject);
    }
}
