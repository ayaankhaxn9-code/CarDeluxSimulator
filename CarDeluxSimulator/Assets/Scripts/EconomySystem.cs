
using UnityEngine;

public class EconomySystem : MonoBehaviour {
    public void BuyCar(int price) {
        if (GameManager.Instance.SpendMoney(price)) {
            Debug.Log("Car purchased!");
        } else {
            Debug.Log("Not enough money!");
        }
    }

    public void SellCar(int price) {
        GameManager.Instance.AddMoney(price);
        Debug.Log("Car sold!");
    }
}
