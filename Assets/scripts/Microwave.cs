using UnityEngine;
using System.Collections;

public class Microwave : Interactable {

    public GameObject theDoor;
    public GameObject theLight;
    public GameObject theDish;
    public GameObject thePoint;
    public Camera theCamera;

    private bool doorOpen = false;
    private bool doorIsChanging = false;

    // Use this for initialization
    void Start() {

    }

    // Update is called once per frame
    void Update() {
        if (Input.GetMouseButtonDown(1)) this.setDoorOpen(!this.doorOpen);
    }

    private IEnumerator lerpDoor(float targetAngle, float startAngle, int steps) { // jank as shit function but fuck you, i didn't copy it from anywhere, so i win, motherfuckers
        this.doorIsChanging = true;
        float chunks = System.Math.Abs(targetAngle - startAngle) / steps * (this.doorOpen ? -1 : 1);
        Vector3 rot = new Vector3(0.0f, 0.0f, startAngle);
        this.theDoor.transform.localEulerAngles = rot;
        for (int i = 0; i < steps && ((int)System.Math.Floor(rot.z) != targetAngle) && ((int)System.Math.Ceiling(rot.z) != targetAngle); i++) { // math ops cause fuck yo IEEE floating point errors
            rot.z += chunks;
            this.theDoor.transform.localEulerAngles = rot;
            yield return new WaitForSeconds(0.075f);
        }
        this.theLight.SetActive(this.doorOpen); // NOW we set it to be properly if on/off
        this.doorIsChanging = false;
    }

    public void setDoorOpen(bool doorOpen) {
        if (this.doorIsChanging) return;
        this.doorOpen = doorOpen;
        this.theLight.SetActive(true); // if it's open, light is on
        this.StartCoroutine(this.lerpDoor(doorOpen ? -135.0f : -0.0f, !doorOpen ? -135.0f : -0.0f, 10));
    } 
}
