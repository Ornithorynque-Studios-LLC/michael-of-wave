using UnityEngine;
using System.Collections;

public class Microwave : Interactable {
    public Door theDoor;
    public GameObject theLight;
    public GameObject theDish;
    public GameObject thePoint;
    public Camera theCamera;

    // Use this for initialization
    void Start() {
        this.theDoor.onOpen.AddListener(() => { this.theLight.SetActive(true); });
        this.theDoor.onClose.AddListener(() => { this.theLight.SetActive(false); });
    }

    // Update is called once per frame
    void Update() {

    }

    public override void interact() {
        base.interact();
        this.theDoor.interact();
    }
}
