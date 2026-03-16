using TMPro;
using UnityEngine;

public class BlundersUI : UI {
	[SerializeField] private TextMeshProUGUI _text;

	private void Start() {
		UpdateDisplay(0);
	}

	private void OnEnable() {
		GameManager.Instance.OnBlundersUI.AddListener(UpdateDisplay);
	}

	private void OnDisable() {
		GameManager.Instance?.OnBlundersUI.AddListener(UpdateDisplay);
	}

	private void UpdateDisplay(int blunders) {
		_text.text = blunders.ToString();
	}
}

