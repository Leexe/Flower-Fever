using TMPro;
using UnityEngine;

public class ProgressTextUI : UI {
	[Header("Header")]
	[SerializeField] private TextMeshProUGUI _text;

	private void Start() {
		UpdateText(0, 1);
	}

	private void OnEnable() {
		GameManager.Instance.OnCollectDropletUI.AddListener(UpdateText);
	}

	private void OnDisable() {
		GameManager.Instance?.OnCollectDropletUI.AddListener(UpdateText);
	}

	private void UpdateText(int dropletsCollected, int maxDroplets) {
		_text.text = Mathf.Floor((float) dropletsCollected / maxDroplets * 100).ToString() + "%";
	}
}