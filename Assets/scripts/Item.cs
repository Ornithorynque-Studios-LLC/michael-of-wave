using UnityEngine;
using System.Collections;

public class Item : Interactable {
    public bool canBeHeld = true;
    public Vector3 heldScale;
    public Vector3 originalScale;

    // Use this for initialization
    void Start() {

    }

    // Update is called once per frame
    void Update() {

    }

    public virtual void pickUp() {

    }

    public virtual void place(Vector3 spot) {

    }

    public virtual void swap(Item swapped) {

    }
}
