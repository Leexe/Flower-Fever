using System.Collections.Generic;
using PrimeTween;
using UnityEngine;
using UnityEngine.UI;

public class WinScreenUI : UI {
	[Header("References")]
	[SerializeField] private List<Sprite> _winSprites;
	[SerializeField] private List<Color> _colorForLevels;
	[SerializeField] private RectTransform _rectTransform;
	[SerializeField] private Image _winScreenImage;
	[SerializeField] private Image _backgroundImage;

	[Header("Tween Data")]
	[SerializeField] private Vector3 _defaultPosition;
	[SerializeField] private float _tweenDuration = 1.6f;
	private Sequence _positionTween;

	private bool _isInteractable = true;

	private void Start() {
		LevelManager.Levels currentLevel = LevelManager.Instance.CurrentLevel;
		_rectTransform.anchoredPosition3D = _defaultPosition;
		UpdateWinScreenImage(currentLevel);
		UpdateBackgroundImage(currentLevel);
	}

	private void OnEnable() {
		GameManager.Instance.OnWinGame.AddListener(DisplayWinScreen);
	}

	private void OnDisable() {
		GameManager.Instance?.OnWinGame.AddListener(DisplayWinScreen);
		_positionTween.Stop();
	}

	private void DisplayWinScreen() {
		_positionTween = Sequence.Create()
							.Group(TweenPosition(_rectTransform, _rectTransform.anchoredPosition3D, Vector3.zero, _tweenDuration));
	}

	private void UpdateWinScreenImage(LevelManager.Levels level) {
		if (level == LevelManager.Levels.mainMenu) {
			Debug.LogError("Can not display win screen on main menu");
			return;
		}
		else if (level == LevelManager.Levels.level1) {
			_winScreenImage.sprite = _winSprites[0];
		}
		else if (level == LevelManager.Levels.level2) {
			_winScreenImage.sprite = _winSprites[1];
		}
		else {
			_winScreenImage.sprite = _winSprites[2];
		}
	}

	private void UpdateBackgroundImage(LevelManager.Levels level) {
		if (level == LevelManager.Levels.mainMenu) {
			Debug.LogError("Can not change background color for win screen on main menu");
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
			Debug.Log("MainMenu");
			_isInteractable = false;
			AudioManager.PlayOneShot(FMODEvents.Instance.Click_sfx);
			LevelManager.Instance.StartLoadMainMenu();
		}
	}

	public void RetryLevel() {
		if (_isInteractable) {
			Debug.Log("Retry");
			_isInteractable = false;
			AudioManager.PlayOneShot(FMODEvents.Instance.Click_sfx);
			LevelManager.Instance.StartRestartLevel();
		}
	}

	public void NextLevel() {
		if (_isInteractable) {
			Debug.Log("NextLevel");
			_isInteractable = false;
			AudioManager.PlayOneShot(FMODEvents.Instance.Click_sfx);
			LevelManager.Instance.StartLoadNextLevel();
		}
	}
}