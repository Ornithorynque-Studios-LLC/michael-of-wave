using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class CameraLerper : MonoBehaviour {
    private struct CameraLerp {
        public Camera source;
        public Camera target;
        public float time;

        public CameraLerp(Camera source, Camera target, float time) {
            this.source = source;
            this.target = target;
            this.time = time;
        }
    }

    // testing
    public Camera player;
    public Camera micro;
    public bool toMicro = true;

    private Queue<CameraLerp> lerpQueue; // ze queue is here just in case shit tries to get fucky. in most case shit will not get fucky. but in some case it might. and so we queue
    private bool lerping = false;

    void Start() {
        this.lerpQueue = new Queue<CameraLerp>();
    }

    public void thing() { // testing
        Debug.Log("yay");
        this.lerpCameras(toMicro ? player : micro, toMicro ? micro : player, 1f);
        this.toMicro = !this.toMicro;
    }

    public void lerpCameras(Camera one, Camera two, float time) {
        this.lerpQueue.Enqueue(new CameraLerp(one, two, time));
        if (!this.lerping) this.StartCoroutine(this.lerpLoop());
    }

    private IEnumerator lerpLoop() { // queue tastes better than linked list
        this.lerping = true;
        while (this.lerpQueue.Count > 0) {
            yield return lerpTwoCameras(this.lerpQueue.Dequeue());
        }
        this.lerping = false;
    }

    private static IEnumerator lerpTwoCameras(CameraLerp lerp) {
        Camera cam = Instantiate(lerp.source);
        cam.name = "lerpmaster";
        cam.gameObject.SetActive(true);
        lerp.target.gameObject.SetActive(false);
        lerp.source.gameObject.SetActive(false);
        float elasped = 0f;
        while (elasped < lerp.time) {
            float prog = elasped / lerp.time;
            cam.fieldOfView = Mathf.Lerp(lerp.source.fieldOfView, lerp.target.fieldOfView, prog);
            cam.gameObject.transform.rotation = Quaternion.Lerp(lerp.source.gameObject.transform.rotation, lerp.target.gameObject.transform.rotation, prog);
            cam.gameObject.transform.position = Vector3.Lerp(lerp.source.gameObject.transform.position, lerp.target.gameObject.transform.position, prog);
            elasped += Time.deltaTime;
            yield return null;
        }
        lerp.target.gameObject.SetActive(true);
        cam.gameObject.SetActive(false);
        Destroy(cam.gameObject);
    }
}
