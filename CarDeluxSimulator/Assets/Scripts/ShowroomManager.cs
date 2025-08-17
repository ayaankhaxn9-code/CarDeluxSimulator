
using UnityEngine;
using UnityEngine.UI;

public class ShowroomManager : MonoBehaviour {
    public Text showroomNameText;
    public string showroomName = "Car For Sales";

    void Start() {
        UpdateShowroomName();
    }

    public void UpdateShowroomName(string newName = null) {
        if (!string.IsNullOrEmpty(newName)) showroomName = newName;
        showroomNameText.text = showroomName;
    }
}
