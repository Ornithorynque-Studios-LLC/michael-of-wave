using UnityEngine;
using System.Collections;

public class PlayerMovement : MonoBehaviour {
    [SerializeField]
    private Rigidbody playerRigidbody;

    public Camera playerCamera;
    public CameraLerper test;
    public Microwave michael;

    private float cameraClamp = 90f;

    private float lookH = 0.0f;
    private float lookV = 0.0f;

    private float speed = 5f;

    public LayerMask floorMask;

    public bool playerEnabled = true;

    // Use this for initialization
    void Start() {
        Cursor.lockState = CursorLockMode.Locked;
        this.lookH = this.gameObject.transform.eulerAngles.y;
        this.lookV = this.playerCamera.transform.eulerAngles.x;
    }

    // Update is called once per frame
    void Update() {
        if (!this.playerEnabled) return;

        if (Input.GetMouseButton(0) && Cursor.lockState != CursorLockMode.Locked) Cursor.lockState = CursorLockMode.Locked;

        if (Input.GetKey(KeyCode.W)) this.gameObject.transform.Translate(0.0f, 0.0f, Time.deltaTime * this.speed);
        if (Input.GetKey(KeyCode.A)) this.gameObject.transform.Translate(-1f * Time.deltaTime * this.speed, 0.0f, 0.0f);
        if (Input.GetKey(KeyCode.S)) this.gameObject.transform.Translate(0.0f, 0.0f, -1f * Time.deltaTime * this.speed);
        if (Input.GetKey(KeyCode.D)) this.gameObject.transform.Translate(Time.deltaTime * this.speed, 0.0f, 0.0f);
        
        if (Input.GetKeyDown(KeyCode.Space) && this.isOnGround()) this.playerRigidbody.AddForce(Vector3.up * 5.0f, ForceMode.Impulse);

        if (Input.GetMouseButtonDown(1)) {
            Ray looking = this.playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f));
            RaycastHit hit;
            bool hitSomething = Physics.Raycast(looking, out hit, 2.5f * (lookV > 45 ? 2 : 1));
            Debug.Log(hitSomething);
            if (hitSomething) {
                Interactable interactable = hit.collider.gameObject.GetComponent<Interactable>();
                if (interactable != null) interactable.interact();
            }
        }

        if (Input.GetKeyDown(KeyCode.C)) {
            this.StartCoroutine(this.test.thing());
        }

        float mouseX = Input.GetAxis("Mouse X");
        float mouseY = Input.GetAxis("Mouse Y");
        if ((mouseY != 0.0f || mouseX != 0.0f) && Cursor.lockState == CursorLockMode.Locked) {
            this.lookV -= mouseY * this.speed;
            if (this.lookV > this.cameraClamp) this.lookV = this.cameraClamp;
            else if (this.lookV < this.cameraClamp * -1f) this.lookV = this.cameraClamp * -1f;
            this.playerCamera.gameObject.transform.localEulerAngles = new Vector3(this.lookV, 0.0f);
            this.lookH += mouseX * this.speed;
            this.gameObject.transform.eulerAngles = new Vector3(0.0f, this.lookH);
        }
    }

    private bool isOnGround() { // jump code from google
        return Physics.Raycast(this.gameObject.transform.position, Vector3.down, 2f, this.floorMask);
    }
}
