using UnityEngine;
using System.Collections;

public class Lexi : Item {
    [SerializeField]
    private GameObject lightSpinny;
    [SerializeField]
    private GameObject lightPulsey;

    public Camera cam;

    // Use this for initialization
    void Start() {

    }

    // Update is called once per frame
    void Update() {

    }

    public override void interact() {
        this.lightSpinny.SetActive(!this.lightSpinny.activeInHierarchy);
        this.lightPulsey.SetActive(!this.lightPulsey.activeInHierarchy);
    }
}
