using PrimeTween;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class ItemController : UI {
	[Header("References")]
	[SerializeField] private RectTransform _rectTransform;
	[SerializeField] private BoxCollider2D _boxCollider;
	[SerializeField] private Animator _animator;
	[SerializeField] private Image _image;
	[SerializeField] private Items _itemType;
	[ShowIf("_itemType", Items.fly)]
	[SerializeField] private RuntimeAnimatorController _flyAnimatorController;
	[ShowIf("_itemType", Items.fly)]
	[SerializeField] private RuntimeAnimatorController _nerdFlyAnimatorController;
	[ShowIf("_itemType", Items.droplet)]
	[Tooltip("At what life time is a droplet considered missed")]
	[SerializeField] private int _failedLifetime = 1;

	[Header("Data")]
	[Tooltip("How long to tween the position of the water droplets relative to the BPM of the game")]
	[Range(0, 0.95f)]
	[SerializeField] private float _tweenDurationMult = 0.4f;

	// Unity Events
	[HideInInspector] public UnityEvent OnTouchedPlayer;

	// Animator Hashes
	private int COLLECTED;
	private int TICK;
	private int TICK_SPEED;
	private int RESET;
	private int SECONDS_PER_BEAT;

	private Sequence _positionSequence;
	private Sequence _collectSequence;
	private int _laneIndex;
	private float _movePerTick;
	private float _tickLifetime;
	private bool _isActive;
	private float _secondsPerBeat;

	private void Start() {
		_secondsPerBeat = GameManager.Instance.GetSecondsPerBeat;

		_animator.enabled = true;
		COLLECTED = Animator.StringToHash("Collected");
		TICK_SPEED = Animator.StringToHash("TickSpeed");
		TICK = Animator.StringToHash("Tick");
		RESET = Animator.StringToHash("Reset");
		SECONDS_PER_BEAT = Animator.StringToHash("SecondsPerBeat");

		_animator.SetFloat(SECONDS_PER_BEAT, 1 / _secondsPerBeat);
		_animator.SetFloat(TICK_SPEED, 1 / (_secondsPerBeat * _tweenDurationMult * 0.7f));
	}

	private void OnEnable() {
		OnTouchedPlayer.AddListener(PlayerTouched);
		GameManager.Instance.OnTick.AddListener(UpdateItem);
	}

	private void OnDisable() {
		_collectSequence.Stop();
		_positionSequence.Stop();
		GameManager.Instance?.OnTick.RemoveListener(UpdateItem);
		DisableItem();
	}

	private void UpdateItem() {
		if (_isActive) {
			// Move Downwards
			Vector2 newPos = new Vector2(_rectTransform.anchoredPosition.x, _rectTransform.anchoredPosition.y - _movePerTick);
			_positionSequence = Sequence.Create()
								.Group(TweenPosition(_rectTransform, _rectTransform.anchoredPosition, newPos, _secondsPerBeat * _tweenDurationMult))
								.ChainCallback(() => CheckMissedDroplet());
			_tickLifetime--;
			if (_tickLifetime <= 0) {
				DisableItem();
			}

			// Trigger Animation
			_animator.SetTrigger(TICK);
		}
	}

	public void EnableItem(Vector2 position, float movePerTick, int tickLifetime, int lane) {
		if (_itemType == Items.fly) {
			ChangeAnimatorFly();
		}

		transform.localScale = Vector3.one;
		_rectTransform.anchoredPosition = position;
		_movePerTick = movePerTick;
		_tickLifetime = tickLifetime;
		_laneIndex = lane;
		_animator.SetTrigger(RESET);

		_boxCollider.enabled = true;
		_image.enabled = true;
		_isActive = true;
	}

	public void CollectItem() {
		_boxCollider.enabled = false;
		_isActive = false;

		if (_tickLifetime == _failedLifetime) {
			_positionSequence.Stop();
		}

		_collectSequence = Sequence.Create()
			.ChainCallback(() => _animator.SetTrigger(COLLECTED))
			.Group(Tween.Delay(_secondsPerBeat))
			.ChainCallback(() => DisableItem());
	}

	private void PlayerTouched() {
		if (_itemType == Items.fly) {
			_boxCollider.enabled = false;

			GameManager.Instance.OnFlyTouched?.Invoke();
			ChangeAnimatorNerdFly();
			_animator.SetTrigger(TICK);

			_collectSequence = Sequence.Create()
				.Group(Tween.Delay(_secondsPerBeat))
				.ChainCallback(() => DisableItem());
		}
	}

	public void DisableItem() {
		_positionSequence.Stop();
		_boxCollider.enabled = false;
		_image.enabled = false;
		_isActive = false;
	}

	private void CheckMissedDroplet() {
		if (_itemType == Items.droplet && _tickLifetime == _failedLifetime && _isActive) {
			GameManager.Instance.OnMissedDroplet?.Invoke(_laneIndex);
		}
	}

	private void ChangeAnimatorFly() {
		_animator.runtimeAnimatorController = _flyAnimatorController;
		_animator.SetFloat(SECONDS_PER_BEAT, 1 / _secondsPerBeat);
		_animator.SetFloat(TICK_SPEED, 1 / (_secondsPerBeat * _tweenDurationMult * 0.7f));
	}

	private void ChangeAnimatorNerdFly() {
		_animator.runtimeAnimatorController = _nerdFlyAnimatorController;
		_animator.SetFloat(SECONDS_PER_BEAT, 1 / _secondsPerBeat);
		_animator.SetFloat(TICK_SPEED, 1 / (_secondsPerBeat * _tweenDurationMult * 0.7f));
	}
}