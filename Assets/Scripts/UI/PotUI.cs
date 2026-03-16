using UnityEngine;

public class PotUI : MonoBehaviour {
	[Header("References")]
	[SerializeField] private RectTransform _rectTransform;

	[Header("Data")]
	[SerializeField] private float xOffset;

	private void OnEnable() {
		GameManager.Instance.OnPlayerMove.AddListener(UpdatePosition);
	}

	private void OnDisable() {
		GameManager.Instance?.OnPlayerMove.AddListener(UpdatePosition);
	}

	private void UpdatePosition(Vector2 playerPosition) {
		_rectTransform.anchoredPosition = new Vector2(xOffset + playerPosition.x, _rectTransform.anchoredPosition.y);
	}
}