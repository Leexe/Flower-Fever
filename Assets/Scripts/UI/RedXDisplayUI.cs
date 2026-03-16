using System.Collections.Generic;
using UnityEngine;

public class RedXDisplayUI : UI {
	[Header("References")]
	[SerializeField] private GameObject _redXPrefab;

	private List<RedXUI> _redXPool = new List<RedXUI>();

	private void Start() {
		for (int i = 0; i < GameManager.Instance.GetMaxLanes; i++) {
			float spawnYPos = -_redXPrefab.GetComponent<RectTransform>().sizeDelta.y / 2;
			Vector2 spawnPos = GameManager.Instance.GetObjectPositionInLanes(i, spawnYPos);
			GameObject redX = Instantiate(_redXPrefab, transform);
			redX.GetComponent<RectTransform>().anchoredPosition = spawnPos;
			_redXPool.Add(redX.GetComponent<RedXUI>());
		}
	}

	private void OnEnable() {
		GameManager.Instance.OnMissedDroplet.AddListener(SpawnRedX);
	}

	private void OnDisable() {
		GameManager.Instance?.OnMissedDroplet.RemoveListener(SpawnRedX);
	}

	private void SpawnRedX(int laneIndex) {
		_redXPool[laneIndex].StartTween();
	}
}

