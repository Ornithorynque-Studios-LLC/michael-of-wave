using UnityEngine;
using System.Collections;

public class Player : MonoBehaviour
{

    // Use this for initialization
    void Start() {

    }

    // Update is called once per frame
    void Update() {
        this.gameObject.transform.Rotate(0.4f, 0.4f, 0.4f);
    }
}
