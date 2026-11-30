using UnityEngine;
using UnityEngine.UI;

// Articulated vector characters: animation changes the artwork, never the physics root.
public class FloatingAccent : MonoBehaviour
{
    public float speed = 2f, amount = .08f, spin;
    private Vector3 home;
    void Start() { home = transform.localPosition; }
    void Update()
    {
        transform.localPosition = home + Vector3.up * Mathf.Sin(Time.time*speed + home.x)*amount;
        if (spin != 0) transform.Rotate(0,0,spin*Time.deltaTime);
    }
}

