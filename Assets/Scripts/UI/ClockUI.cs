using System;
using TMPro;
using UnityEngine;

public class ClockUI : UI {
	[Header("References")]
	[SerializeField] private TextMeshProUGUI _text;

	[Header("Toggles")]
	[SerializeField] private bool _toggleMilliseconds = false;

	private void Update() {
		HandleClock();
	}

	private void HandleClock() {
		TimeSpan t = TimeSpan.FromSeconds(GameManager.Instance.GetTimeOnLevel);
		if (_toggleMilliseconds) {
			_text.text = t.ToString(@"mm\:ss\:ff");
		}
		else {
			_text.text = t.ToString(@"mm\:ss");
		}
	}
}