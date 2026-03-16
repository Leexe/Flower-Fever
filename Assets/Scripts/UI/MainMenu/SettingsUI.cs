using UnityEngine;
using UnityEngine.Events;

public class SettingsUI : MonoBehaviour {
	[Header("References")]
	[SerializeField] private MainMenuUI _mainMenu;
	[SerializeField] private Animator _animator;
	[SerializeField] private RectTransform _settingsArea;

	[Header("Default Values")]
	[SerializeField] private float defaultYPos = 1345;

	// Events
	[HideInInspector] public UnityEvent OnButtonClick;

	// Animator Names
	private int ENABLE_SETTINGS;
	private int DISABLE_SETTINGS;

	private bool _isInteractable = false;

	private void OnEnable() {
		InputManager.Instance.OnEscapePerformed.AddListener(ReturnToMainMenu);
	}

	private void OnDisable() {
		InputManager.Instance?.OnEscapePerformed.RemoveListener(ReturnToMainMenu);
		AudioManager.Instance?.SaveAudioPref();
	}

	private void Start() {
		ENABLE_SETTINGS = Animator.StringToHash("EnableSettings");
		DISABLE_SETTINGS = Animator.StringToHash("DisableSettings");

		_animator.enabled = false;
		_settingsArea.anchoredPosition = new Vector3(_settingsArea.anchoredPosition3D.x, defaultYPos, _settingsArea.anchoredPosition3D.z);
	}

	public void EnableSettings() {
		_animator.SetTrigger(ENABLE_SETTINGS);
		_isInteractable = false;
		_animator.enabled = true;
	}

	public void DisableSettings() {
		_animator.SetTrigger(DISABLE_SETTINGS);
		_isInteractable = false;
		_animator.enabled = true;
	}

	public void ReturnToMainMenu() {
		if (_isInteractable) {
			AudioManager.PlayOneShot(FMODEvents.Instance.Click_sfx);
			DisableSettings();
			_mainMenu.EnableMainMenu();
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