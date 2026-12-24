// script that handles how the player interacts with objects in the world
using UnityEngine;
using System.Collections;

public class PlayerInteraction : MonoBehaviour {
    [SerializeField]
    private Player player;
    [SerializeField]
    private LayerMask placeableLayer;

    // Use this for initialization
    void Start() {

    }

    // Update is called once per frame
    void Update() {
        if (!this.player.playerEnabled) return;

        if (Input.GetMouseButtonDown(0)) {
            RaycastHit hit;
            GameObject obj = this.itemWhoseSoulYouAreCurrentlyPeeringInto(out hit);
            if (obj != null) {
                Item item = obj.GetComponent<Item>();
                if (item != null) {
                    if (this.player.heldObject != null) this.swapItem(item);
                    else this.yoinkItem(item);
                } else if (obj.layer == this.placeableLayer.value && this.player.heldObject != null) {

                }

            }
        }

        if (Input.GetMouseButtonDown(1)) {
            GameObject obj = this.itemWhoseSoulYouAreCurrentlyPeeringInto();
            if (obj != null) {
                Interactable interactable = obj.GetComponent<Interactable>();
                if (interactable != null) interactable.interact();
            }
        }
    }

    private GameObject itemWhoseSoulYouAreCurrentlyPeeringInto() {
        RaycastHit hit;
        return this.itemWhoseSoulYouAreCurrentlyPeeringInto(out hit);
    }

    private GameObject itemWhoseSoulYouAreCurrentlyPeeringInto(out RaycastHit hit) {
        Ray looking = this.player.playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f));
        return Physics.Raycast(looking, out hit, 2.5f * (this.player.playerCamera.gameObject.transform.localEulerAngles.x > 45 ? 2 : 1)) ? hit.collider.gameObject : null;
    }

    private void placeItem() {

    }

    private void swapItem(Item item) {

    }

    private void yoinkItem(Item item) {
        this.player.heldObject = item.gameObject;
        item.transform.SetParent(this.player.playerHand.transform);
        item.transform.localPosition = Vector3.zero;
        item.originalScale = item.transform.localScale;
        item.transform.localScale = item.heldScale;
        Rigidbody itemRB = item.gameObject.GetComponent<Rigidbody>();
        if (itemRB != null) itemRB.isKinematic = true;
    }

    private void interactWithItem() {
       
    }
}
