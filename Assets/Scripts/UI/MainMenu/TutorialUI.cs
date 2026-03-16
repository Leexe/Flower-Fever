using UnityEngine;

public class TutorialUI : MonoBehaviour {
	[Header("References")]
	[SerializeField] private RectTransform _rectTransform;
	[SerializeField] private MainMenuUI _mainMenu;
	[SerializeField] private Animator _animator;

	[Header("Default Values")]
	[SerializeField] private float defaultYPos = 1345;

	// Private Variables
	private bool _isInteractable = false;

	// Animator Hash Variables
	private int ENABLE_TUTORIAL;
	private int DISABLE_TUTORIAL;

	private void Start() {
		ENABLE_TUTORIAL = Animator.StringToHash("Enable");
		DISABLE_TUTORIAL = Animator.StringToHash("Disable");

		_animator.enabled = false;
		_rectTransform.anchoredPosition = new Vector3(_rectTransform.anchoredPosition3D.x, defaultYPos, _rectTransform.anchoredPosition3D.z);
	}

	private void OnEnable() {
		InputManager.Instance.OnEscapePerformed.AddListener(ReturnToMainMenu);
	}

	private void OnDisable() {
		InputManager.Instance?.OnEscapePerformed.RemoveListener(ReturnToMainMenu);
	}

	public void EnableTutorial() {
		_animator.SetTrigger(ENABLE_TUTORIAL);
		_animator.enabled = true;
		_isInteractable = false;
	}

	public void DisableTutorial() {
		_animator.SetTrigger(DISABLE_TUTORIAL);
		_animator.enabled = true;
		_isInteractable = false;
	}

	public void ReturnToMainMenu() {
		if (_isInteractable) {
			AudioManager.PlayOneShot(FMODEvents.Instance.Click_sfx);
			DisableTutorial();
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
