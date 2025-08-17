
using UnityEngine;

public class NPCSeller : MonoBehaviour {
    public int carPrice = 10000;

    public void SellCarToPlayer() {
        if (GameManager.Instance.SpendMoney(carPrice)) {
            Debug.Log("Player bought a car from NPC for " + carPrice);
        } else {
            Debug.Log("Player doesn't have enough money.");
        }
    }
}
