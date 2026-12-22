using UnityEngine;
using System.Collections;

public class Door : Interactable {
    public bool doorOpen = false;
    public bool doorIsChanging = false;

    [SerializeField]
    protected float angleTarget;
    [SerializeField]
    protected float angleStart;
    [SerializeField]
    protected int steps;

    // Use this for initialization
    void Start() {

    }

    // Update is called once per frame
    void Update() {
        
    }

    public override void interact() {
        base.interact();
        this.setDoorOpen(!this.doorOpen);
    }

    protected virtual IEnumerator lerpDoor(float targetAngle, float startAngle) { // jank as shit function but fuck you, i didn't copy it from anywhere, so i win, motherfuckers
        this.doorIsChanging = true;
        float chunks = System.Math.Abs(targetAngle - startAngle) / this.steps * (this.doorOpen ? -1 : 1);
        Vector3 rot = new Vector3(0.0f, 0.0f, startAngle);
        this.gameObject.transform.localEulerAngles = rot;
        for (int i = 0; i < this.steps && ((int)System.Math.Floor(rot.z) != targetAngle) && ((int)System.Math.Ceiling(rot.z) != targetAngle); i++) { // math ops cause fuck yo IEEE floating point errors
            rot.z += chunks;
            this.gameObject.transform.localEulerAngles = rot;
            yield return new WaitForSeconds(0.075f);
        }
        this.doorIsChanging = false;
    }

    public virtual void setDoorOpen(bool doorOpen) {
        if (this.doorIsChanging) return;
        this.doorOpen = doorOpen;
        this.StartCoroutine(this.lerpDoor(this.doorOpen ? this.angleTarget : this.angleStart, !doorOpen ? this.angleTarget : this.angleStart));
    } 
}
