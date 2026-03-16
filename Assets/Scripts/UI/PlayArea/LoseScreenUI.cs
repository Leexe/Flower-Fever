using System.Collections.Generic;
using PrimeTween;
using UnityEngine;
using UnityEngine.UI;

public class LoseScreenUI : UI {
	[Header("References")]
	[SerializeField] private List<Sprite> _loseSprites;
	[SerializeField] private List<Color> _colorForLevels;
	[SerializeField] private RectTransform _rectTransform;
	[SerializeField] private Image _loseScreenImage;
	[SerializeField] private Image _backgroundImage;

	[Header("Tween Data")]
	[SerializeField] private Vector3 _defaultPosition;
	[SerializeField] private float _tweenDuration = 1.6f;
	private Sequence _positionTween;

	private bool _isInteractable = true;

	private void Start() {
		LevelManager.Levels currentLevel = LevelManager.Instance.CurrentLevel;
		_rectTransform.anchoredPosition3D = _defaultPosition;
		UpdateLoseScreenImage(currentLevel);
		UpdateBackgroundImage(currentLevel);
	}

	private void OnEnable() {
		GameManager.Instance.OnLoseGame.AddListener(DisplayLoseScreen);
	}

	private void OnDisable() {
		GameManager.Instance?.OnLoseGame.AddListener(DisplayLoseScreen);
		_positionTween.Stop();
	}

	private void DisplayLoseScreen() {
		_positionTween = Sequence.Create()
							.Group(TweenPosition(_rectTransform, _rectTransform.anchoredPosition3D, Vector3.zero, _tweenDuration));
	}

	private void UpdateLoseScreenImage(LevelManager.Levels level) {
		if (level == LevelManager.Levels.mainMenu) {
			Debug.LogError("Can not display lose screen on main menu");
			return;
		}
		else if (level == LevelManager.Levels.level1) {
			_loseScreenImage.sprite = _loseSprites[0];
		}
		else if (level == LevelManager.Levels.level2) {
			_loseScreenImage.sprite = _loseSprites[1];
		}
		else {
			_loseScreenImage.sprite = _loseSprites[2];
		}
	}

	private void UpdateBackgroundImage(LevelManager.Levels level) {
		if (level == LevelManager.Levels.mainMenu) {
			Debug.LogError("Can not change background color for Lose screen on main menu");
			return;
		}
		else if (level == LevelManager.Levels.level1) {
			_backgroundImage.color = _colorForLevels[0];
		}
		else if (level == LevelManager.Levels.level2) {
			_backgroundImage.color = _colorForLevels[1];
		}
		else {
			_backgroundImage.color = _colorForLevels[2];
		}
	}

	public void ReturnToMainMenu() {
		if (_isInteractable) {
			_isInteractable = false;
			AudioManager.PlayOneShot(FMODEvents.Instance.Click_sfx);
			LevelManager.Instance.StartLoadMainMenu();
		}
	}

	public void RetryLevel() {
		if (_isInteractable) {
			_isInteractable = false;
			AudioManager.PlayOneShot(FMODEvents.Instance.Click_sfx);
			LevelManager.Instance.StartRestartLevel();
		}
	}
}