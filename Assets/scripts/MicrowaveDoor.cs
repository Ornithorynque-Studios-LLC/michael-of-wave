using UnityEngine;
using System.Collections;

public class MicrowaveDoor : Door {
    [SerializeField]
    private Microwave microwave;

    // Use this for initialization
    void Start() {

    }

    // Update is called once per frame
    void Update() {

    }

    protected override IEnumerator lerpDoor(Vector3 targetAngle, Vector3 startAngle) { // jank as shit function but fuck you, i didn't copy it from anywhere, so i win, motherfuckers
        yield return this.StartCoroutine(base.lerpDoor(targetAngle, startAngle));
        this.microwave.theLight.SetActive(this.doorOpen);
    }

    public override void setDoorOpen(bool doorOpen) {
        this.microwave.theLight.SetActive(true);
        base.setDoorOpen(doorOpen);
    }
}
