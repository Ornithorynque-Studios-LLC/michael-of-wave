using UnityEngine;
using System.Collections;

public class Microwave : Interactable {
    public MicrowaveDoor theDoor;
    public GameObject theLight;
    public GameObject theDish;
    public GameObject thePoint;
    public Camera theCamera;

    // Use this for initialization
    void Start() {

    }

    // Update is called once per frame
    void Update() {

    }

    public override void interact() {
        base.interact();
        this.theDoor.interact();
    }
}
