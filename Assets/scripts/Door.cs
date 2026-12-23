// script that dictates how doors behave
using UnityEngine;
using System.Collections;

public class Door : Interactable {
    public bool doorOpen = false;
    public bool doorIsChanging = false;

    [SerializeField] protected Vector3 angleTarget;
    [SerializeField] protected Vector3 angleStart;
    [SerializeField] protected int steps;

    public UnityEngine.Events.UnityEvent onOpen;
    public UnityEngine.Events.UnityEvent onClose;

    private bool stoppedPrematurely = false;
    private Vector3 stoppedAngle;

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

    protected static float calculateChunks(float target, float start, int steps) {
        if (target == start) return 0.0f;
        return (target - start) / steps;
    }

    protected virtual IEnumerator lerpDoor(Vector3 targetAngle, Vector3 startAngle) { // jank as shit function but fuck you, i didn't copy it from anywhere, so i win, motherfuckers
        this.doorIsChanging = true;
        Vector3 rot = startAngle;
        Vector3 chunk = new Vector3(Door.calculateChunks(targetAngle.x, startAngle.x, this.steps), Door.calculateChunks(targetAngle.y, startAngle.y, this.steps), Door.calculateChunks(targetAngle.z, startAngle.z, this.steps));
        this.gameObject.transform.localEulerAngles = rot;
        for (int i = 0; i < this.steps; i++) {
            this.gameObject.transform.localEulerAngles = (rot += chunk);
            yield return new WaitForSeconds(0.075f);
        }
        this.doorIsChanging = false;
        if (!this.doorOpen) this.onClose.Invoke();
    }

    public virtual void setDoorOpen(bool doorOpen) {
        if (this.doorIsChanging) return;
        this.doorOpen = doorOpen;
        if (this.doorOpen) this.onOpen.Invoke();
        this.StartCoroutine(this.lerpDoor(this.doorOpen ? this.angleTarget : this.angleStart, !doorOpen ? this.angleTarget : this.angleStart));
    } 
}
