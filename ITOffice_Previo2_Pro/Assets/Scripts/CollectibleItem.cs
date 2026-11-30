using UnityEngine;

public class CollectibleItem : MonoBehaviour
{
    public string itemName = "Pista técnica";
    [TextArea(2, 4)] public string educationalNote = "Pista recogida.";
    private bool collected;
    private Vector3 startPosition;

    private void Start()
    {
        startPosition = transform.position;
    }

    private void Update()
    {
        float phase = Time.time * 2.2f + startPosition.x * 0.7f;
        transform.position = startPosition + Vector3.up * (Mathf.Sin(phase) * 0.10f);
        transform.localRotation = Quaternion.Euler(0,0,Mathf.Sin(phase*.7f)*8f);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (collected || !other.CompareTag("Player")) return;
        if(GameHUDManager.Instance == null || !GameHUDManager.Instance.CanMove) return;
        collected = true;
        PickupSpark.Burst(transform.position, GetComponent<SpriteRenderer>().color);
        if (GameHUDManager.Instance != null) GameHUDManager.Instance.AddClue(itemName, educationalNote);
        Destroy(gameObject);
    }
}
