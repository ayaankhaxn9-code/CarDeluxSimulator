
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour {
    public Text moneyText;

    void Update() {
        moneyText.text = "Money: $" + GameManager.Instance.playerMoney;
    }
}
