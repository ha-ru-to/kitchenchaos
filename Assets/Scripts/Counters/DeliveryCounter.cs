using UnityEngine;

public class DeliveryCounter : BaseCounter {

    public static DeliveryCounter Instance { get; private set; }

    private void Awake() {
        Instance = this;
    }
    public override void Interact(Player player) {
        if(player.GetKitchenObject().TryGetPlate(out PlateKitchenObject plateKitchenObject)) {
            //Only accepts PlateKitchenObject

            DeliveryManager.Instance.DeleverRecipe(plateKitchenObject);

            player.GetKitchenObject().DestroySelf();
        }
    }
}