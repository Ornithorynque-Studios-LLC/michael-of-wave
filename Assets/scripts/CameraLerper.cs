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

        public IEnumerator lerpTwoCameras() {
            Camera cam = Instantiate(this.source);
            cam.name = "lerpmaster";
            cam.gameObject.SetActive(true);
            this.target.gameObject.SetActive(false);
            this.source.gameObject.SetActive(false);
            float elasped = 0f;
            while (elasped < this.time) {
                float prog = elasped / this.time;
                cam.fieldOfView = Mathf.Lerp(this.source.fieldOfView, this.target.fieldOfView, prog);
                cam.gameObject.transform.rotation = Quaternion.Lerp(this.source.gameObject.transform.rotation, this.target.gameObject.transform.rotation, prog);
                cam.gameObject.transform.position = Vector3.Lerp(this.source.gameObject.transform.position, this.target.gameObject.transform.position, prog);
                elasped += Time.deltaTime;
                yield return null;
            }
            this.target.gameObject.SetActive(true);
            cam.gameObject.SetActive(false);
            Destroy(cam.gameObject);
        }
    }

    // testing
    public Camera player;
    public Camera micro;
    public bool toMicro = true;

    private Queue<CameraLerp> lerpQueue = new Queue<CameraLerp>(); // ze queue is here just in case shit tries to get fucky. in most case shit will not get fucky. but in some case it might. and so we queue
    private bool lerping = false;

    public IEnumerator thing() { // testing
        Debug.Log("yay");
        yield return this.lerpCameras(toMicro ? player : micro, !(this.toMicro = !this.toMicro) ? micro : player, 1f);
    }

    public IEnumerator lerpCameras(Camera one, Camera two, float time) {
        this.lerpQueue.Enqueue(new CameraLerp(one, two, time));
        if (!this.lerping) yield return this.lerpLoop();
        yield return null;
    }

    private IEnumerator lerpLoop() { // queue tastes better than linked list
        this.lerping = true;
        while (this.lerpQueue.Count > 0) {
            CameraLerp lerp = this.lerpQueue.Dequeue();
            yield return lerp.lerpTwoCameras();
        }
        this.lerping = false;
    }
}
