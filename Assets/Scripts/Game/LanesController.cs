using UnityEngine;

public class LanesController : MonoBehaviour {
	[Header("References")]
	[SerializeField] private GameObject _playArea;
	[SerializeField] private GameObject _lanePrefab;

	private int _maxLanes;

	private void Start() {
		_maxLanes = GameManager.Instance.GetMaxLanes;

		// Instantiate Lanes
		float laneWidth = GameManager.Instance.GetLaneWidth;
		float laneHeight = _playArea.GetComponent<RectTransform>().sizeDelta.y;
		SetUpLanes(_maxLanes, laneWidth, laneHeight);
	}

	private void SetUpLanes(float numLanes, float laneWidth, float laneHeight) {
		// Clear Existing Lanes
		foreach (Transform child in transform) {
			Destroy(child.gameObject);
		}

		// Create Lanes
		for (int i = 0; i < numLanes; i++) {
			GameObject lane = Instantiate(_lanePrefab, transform);
			lane.GetComponent<RectTransform>().sizeDelta = new Vector2(laneWidth, laneHeight);
		}
	}
}