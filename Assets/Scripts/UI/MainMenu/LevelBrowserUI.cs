using UnityEngine;

public class LevelBrowserUI : MonoBehaviour {
	[Header("References")]
	[SerializeField] private RectTransform _rectTransform;
	[SerializeField] private MainMenuUI _mainMenu;
	[SerializeField] private Animator _animator;

	[Header("Default Values")]
	[SerializeField] private float defaultYPos = 1345;

	// Private Variables
	private bool _isInteractable = false;

	// Animator Hash Variables
	private int ENABLE_LEVEL_BROWSER;
	private int DISABLE_LEVEL_BROWSER;

	private void Start() {
		ENABLE_LEVEL_BROWSER = Animator.StringToHash("EnableLevelBrowser");
		DISABLE_LEVEL_BROWSER = Animator.StringToHash("DisableLevelBrowser");

		_animator.enabled = false;
		_rectTransform.anchoredPosition = new Vector3(_rectTransform.anchoredPosition3D.x, defaultYPos, _rectTransform.anchoredPosition3D.z);
	}

	private void OnEnable() {
		InputManager.Instance.OnEscapePerformed.AddListener(ReturnToMainMenu);
	}

	private void OnDisable() {
		InputManager.Instance?.OnEscapePerformed.RemoveListener(ReturnToMainMenu);
	}

	public void EnableLevelBrowser() {
		_animator.SetTrigger(ENABLE_LEVEL_BROWSER);
		_animator.enabled = true;
		_isInteractable = false;
	}

	public void DisableLevelBrowser() {
		_animator.SetTrigger(DISABLE_LEVEL_BROWSER);
		_animator.enabled = true;
		_isInteractable = false;
	}

	public void ReturnToMainMenu() {
		if (_isInteractable) {
			AudioManager.PlayOneShot(FMODEvents.Instance.Click_sfx);
			DisableLevelBrowser();
			_mainMenu.EnableMainMenu();
		}
	}

	public void Level1Selected() {
		if (_isInteractable) {
			AudioManager.PlayOneShot(FMODEvents.Instance.Click_sfx);
			LevelManager.Instance.StartLoadLevel(LevelManager.Levels.level1);
			_isInteractable = false;
		}
	}

	public void Level2Selected() {
		if (_isInteractable) {
			AudioManager.PlayOneShot(FMODEvents.Instance.Click_sfx);
			LevelManager.Instance.StartLoadLevel(LevelManager.Levels.level2);
			_isInteractable = false;
		}
	}

	public void Level3Selected() {
		if (_isInteractable) {
			AudioManager.PlayOneShot(FMODEvents.Instance.Click_sfx);
			LevelManager.Instance.StartLoadLevel(LevelManager.Levels.level3);
			_isInteractable = false;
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