using System;
using UnityEngine;

public class MainMenuUI : Singleton<MainMenuUI> {
	[Header("References")]
	[SerializeField] private Animator _animator;
	[SerializeField] private SettingsUI _settingsUI;
	[SerializeField] private LevelBrowserUI _levelBrowserUI;
	[SerializeField] private TutorialUI _tutorialUI;

	private bool _isInteractable = true;

	private int ENABLE_MAIN_MENU;
	private int DISABLE_MAIN_MENU;

	private void Start() {
		ENABLE_MAIN_MENU = Animator.StringToHash("EnableMainMenu");
		DISABLE_MAIN_MENU = Animator.StringToHash("DisableMainMenu");
		_animator.enabled = false;
		_isInteractable = true;
	}

	public void EnableMainMenu() {
		_animator.enabled = true;
		_animator.SetTrigger(ENABLE_MAIN_MENU);
		_isInteractable = false;
	}

	public void DisableMainMenu() {
		_animator.enabled = true;
		_animator.SetTrigger(DISABLE_MAIN_MENU);
		_isInteractable = false;
	}

	public void OpenLevelBrower() {
		if (_isInteractable) {
			AudioManager.PlayOneShot(FMODEvents.Instance.Click_sfx);
			DisableMainMenu();
			_levelBrowserUI.EnableLevelBrowser();
		}
	}

	public void OpenSettings() {
		if (_isInteractable) {
			AudioManager.PlayOneShot(FMODEvents.Instance.Click_sfx);
			DisableMainMenu();
			_settingsUI.EnableSettings();
		}
	}

	public void OpenTutorial() {
		if (_isInteractable) {
			AudioManager.PlayOneShot(FMODEvents.Instance.Click_sfx);
			DisableMainMenu();
			_tutorialUI.EnableTutorial();
		}
	}

	public void ExitGame() {
		if (_isInteractable) {
			AudioManager.PlayOneShot(FMODEvents.Instance.Click_sfx);
			Application.Quit();
		}
	}

	// Animator Events

	public void EnableInteractableButtons() {
		_isInteractable = true;
	}

	public void DisableAnimator() {
		_animator.enabled = false;
	}
}