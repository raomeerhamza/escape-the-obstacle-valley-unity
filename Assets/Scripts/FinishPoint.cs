using UnityEngine;

/// <summary>Trigger placed at the end of the level.</summary>
public class FinishPoint : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<PlayerController>() == null) return;
        if (GameManager.Instance != null) GameManager.Instance.ReachFinish();
    }
}
