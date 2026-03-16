using System.Collections.Generic;
using System.Linq;
using Unity.SharpZipLib.Zip;
using UnityEngine;

public class FallingItemsController : MonoBehaviour {
	[Header("References")]
	[SerializeField] private GameObject _dropletPrefab;
	[SerializeField] private GameObject _flyPrefab;

	[Header("Default Values")]
	[Tooltip("The amount of rows that are visible on screen")]
	[SerializeField] private int _numVisibleRows = 5;
	[Tooltip("The amount of rows that are non-visible on screen, there will be at least one row above that is non visible")]
	[SerializeField] private int _numNonvisibleRows = 3;
	[SerializeField] private float _spawnPosYOffset = 27;

	private List<GameObject> _flyPool = new List<GameObject>();
	private List<GameObject> _dropletPool = new List<GameObject>();
	private List<int> _charting = new List<int>();
	private int _chartIndex = 0;
	private int _dropletIndex = 0;
	private int _flyIndex = 0;
	private int _maxLanes;
	private int _numRows;
	private float _itemSize;
	private float _verticalSpawnPosition;
	private float _gapBetweenLanesVert;

	private void Awake() {
		_numRows = _numNonvisibleRows + _numVisibleRows;

		for (int i = 0; i < _numRows; i++) {
			_flyPool.Add(Instantiate(_flyPrefab, transform));
			_flyPool[i].GetComponent<ItemController>().DisableItem();
		}

		for (int i = 0; i < _numRows; i++) {
			_dropletPool.Add(Instantiate(_dropletPrefab, transform));
			_dropletPool[i].GetComponent<ItemController>().DisableItem();
		}
	}

	private void OnEnable() {
		_itemSize = _dropletPrefab.GetComponent<RectTransform>().sizeDelta.x;
		_maxLanes = GameManager.Instance.GetMaxLanes;
		_gapBetweenLanesVert = GameManager.Instance.GetPlayAreaMaxHeight / _numVisibleRows;
		_verticalSpawnPosition = _spawnPosYOffset + _itemSize / 2 + _gapBetweenLanesVert * (_numRows - _numNonvisibleRows);

		GameManager.Instance.OnTick.AddListener(SpawnFallingItems);
	}

	private void OnDisable() {
		GameManager.Instance?.OnTick.RemoveListener(SpawnFallingItems);
	}

	private void Start() {
		_maxLanes = GameManager.Instance.GetMaxLanes;

		_charting = ChartingSaveData.Instance.GetChartingData(LevelManager.Instance.CurrentLevel);
	}

	private void SpawnFly(Vector2 spawnPosition, int laneIndex) {
		_flyPool[_flyIndex].GetComponent<ItemController>().EnableItem(spawnPosition, _gapBetweenLanesVert, _numRows, laneIndex);

		_flyIndex = (_flyIndex + 1) % _numRows;
	}

	private void SpawnDroplet(Vector2 spawnPosition, int laneIndex) {
		_dropletPool[_dropletIndex].GetComponent<ItemController>().EnableItem(spawnPosition, _gapBetweenLanesVert, _numRows, laneIndex);

		_dropletIndex = (_dropletIndex + 1) % _numRows;
	}

	private void SpawnFallingItems() {
		if (_chartIndex >= _charting.Count) {
			return;
		}

		int laneToSpawn = _charting[_chartIndex] % _maxLanes;
		int typeMapping = _charting[_chartIndex];
		Vector2 spawnPosition = GameManager.Instance.GetObjectPositionInLanes(laneToSpawn, _verticalSpawnPosition);

		if (typeMapping < 4) {
			SpawnDroplet(spawnPosition, laneToSpawn);
		}
		else {
			SpawnFly(spawnPosition, laneToSpawn);
		}

		_chartIndex++;
	}
}