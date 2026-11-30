using UnityEngine;
using UnityEngine.UI;

// Articulated vector characters: animation changes the artwork, never the physics root.
public class MenuOrbit : MonoBehaviour
{
    public float speed = 7f;
    void Update() { transform.Rotate(0,0,speed*Time.unscaledDeltaTime); }
}

