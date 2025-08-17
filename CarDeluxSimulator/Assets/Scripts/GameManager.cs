
using UnityEngine;

public class GameManager : MonoBehaviour {
    public static GameManager Instance;
    public int playerMoney = 50000;

    void Awake() {
        if (Instance == null) Instance = this;
    }

    public void AddMoney(int amount) {
        playerMoney += amount;
    }

    public bool SpendMoney(int amount) {
        if (playerMoney >= amount) {
            playerMoney -= amount;
            return true;
        }
        return false;
    }
}
