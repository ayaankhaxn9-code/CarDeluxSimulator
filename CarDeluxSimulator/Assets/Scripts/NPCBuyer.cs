
using UnityEngine;

public class NPCBuyer : MonoBehaviour {
    public void AttemptToBuyCar(int price) {
        if (GameManager.Instance.playerMoney >= price) {
            Debug.Log("NPC bought a car for " + price);
            GameManager.Instance.AddMoney(price);
        } else {
            Debug.Log("NPC can't afford this car.");
        }
    }
}
