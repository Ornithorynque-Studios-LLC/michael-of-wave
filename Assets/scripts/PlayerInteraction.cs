// script that handles how the player interacts with objects in the world
using UnityEngine;
using System.Collections;

public class PlayerInteraction : MonoBehaviour {
    [SerializeField]
    private Player player;
    

    // Use this for initialization
    void Start() {

    }

    // Update is called once per frame
    void Update() {
        if (!this.player.playerEnabled) return;

        if (Input.GetMouseButtonDown(1)) {
            Ray looking = this.player.playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f));
            RaycastHit hit;
            if (Physics.Raycast(looking, out hit, 2.5f * (this.player.playerCamera.gameObject.transform.localEulerAngles.x > 45 ? 2 : 1))) {
                Interactable interactable = hit.collider.gameObject.GetComponent<Interactable>();
                if (interactable != null) interactable.interact();
            }
        }
    }

    private void interactWithItem() {
       
    }
}
