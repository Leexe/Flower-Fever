using System;
using UnityEngine;

public class PlayerController : UI {
	[Header("References")]
	[SerializeField] private GameObject _playerObject;
	private RectTransform _playerRectTransform;

	[Header("Default Values")]
	[SerializeField] private float _startingHeight = 20f;
	private int _maxLanes;
	private int _currentLane = 0;

	[Header("Collection Tween")]
	[SerializeField] private float _colorRiseDuration;
	[SerializeField] private float _colorFallDuration;
	[Range(0, 1)]
	[SerializeField] private float _colorLightenMult;

	[Header("Layers")]
	[SerializeField] private LayerMask _dropletLayerMask;
	[SerializeField] private LayerMask _enemyLayerMask;

	private GameObject _currentObject;
	private bool _isTouchingDroplet = false;

	private void OnEnable() {
		_maxLanes = GameManager.Instance.GetMaxLanes;
		_playerRectTransform = _playerObject.GetComponent<RectTransform>();

		InputManager.Instance.OnLeftMovePerformed.AddListener(MoveLeft);
		InputManager.Instance.OnRightMovePerformed.AddListener(MoveRight);
		InputManager.Instance.OnCollectPerformed.AddListener(CollectItem);
	}

	private void OnDisable() {
		InputManager.Instance?.OnLeftMovePerformed.RemoveListener(MoveLeft);
		InputManager.Instance?.OnRightMovePerformed.RemoveListener(MoveRight);
		InputManager.Instance?.OnCollectPerformed.RemoveListener(CollectItem);
	}

	private void Start() {
		GameManager.Instance.OnPlayerMove?.Invoke(_playerRectTransform.anchoredPosition);
	}

	/** Movement Methods **/

	private void MoveLeft() {
		if (GameManager.Instance.PlayerCanMove) {
			_currentLane = Mathf.Clamp(_currentLane - 1, 0, _maxLanes - 1);
			_playerRectTransform.anchoredPosition = GameManager.Instance.GetObjectPositionInLanes(_currentLane, _startingHeight);
			GameManager.Instance.OnPlayerMove?.Invoke(_playerRectTransform.anchoredPosition);
		}
	}

	private void MoveRight() {
		if (GameManager.Instance.PlayerCanMove) {
			_currentLane = Mathf.Clamp(_currentLane + 1, 0, _maxLanes - 1);
			_playerRectTransform.anchoredPosition = GameManager.Instance.GetObjectPositionInLanes(_currentLane, _startingHeight);
			GameManager.Instance.OnPlayerMove?.Invoke(_playerRectTransform.anchoredPosition);
		}
	}

	/** Collection Methods **/

	private void CollectItem() {
		if (!GameManager.Instance.PlayerCanMove) {
			return;
		}

		if (_isTouchingDroplet) {
			GameManager.Instance.OnCollectDroplet?.Invoke();
			_currentObject.GetComponent<ItemController>().CollectItem();
		}
		else {
			GameManager.Instance.OnMistimedClick?.Invoke();
		}
	}

	/** Collision Detection **/

	public void OnTriggerEnter2D(Collider2D collision) {
		// Touched Droplet Object
		if (((1 << collision.gameObject.layer) & _dropletLayerMask) > 0) {
			_currentObject = collision.gameObject;
			_isTouchingDroplet = true;
		}

		// Touched Enemy Object
		if (((1 << collision.gameObject.layer) & _enemyLayerMask) > 0) {
			_currentObject = collision.gameObject;
			_currentObject.GetComponent<ItemController>().OnTouchedPlayer?.Invoke();
		}
	}

	public void OnTriggerExit2D(Collider2D collision) {
		// Enemy Droplet Left Collider
		if (((1 << collision.gameObject.layer) & _dropletLayerMask) > 0) {
			_currentObject = null;
			_isTouchingDroplet = false;
		}

		// Enemy Object Left Collider
		if (((1 << collision.gameObject.layer) & _enemyLayerMask) > 0) {
			_currentObject = null;
		}
	}
}