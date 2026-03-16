using UnityEngine;
using PrimeTween;

public class PauseMenuUI : UI {
	[Header("References")]
	[SerializeField] private CanvasGroup _canvasGroup;
	[SerializeField] private Animator _animator;

	[Header("Tween Data")]
	[SerializeField] private float _tweenDuration = 0.7f;

	// Private Variables
	private Sequence _transitionTweens;
	private bool _isInteractable;

	// Animator Names
	private int OPEN;
	private int CLOSE;

	private void Start() {
		_canvasGroup.alpha = 0;

		OPEN = Animator.StringToHash("Open");
		CLOSE = Animator.StringToHash("Close");
	}

	private void OnEnable() {
		GameManager.Instance.OnPause.AddListener(EnablePauseMenu);
		GameManager.Instance.OnResume.AddListener(DisablePauseMenu);
	}

	private void OnDisable() {
		GameManager.Instance?.OnPause.RemoveListener(EnablePauseMenu);
		GameManager.Instance?.OnPause.RemoveListener(DisablePauseMenu);
		_transitionTweens.Stop();
	}

	private void EnablePauseMenu() {
		_isInteractable = false;
		_animator.SetTrigger(OPEN);
		_transitionTweens = Sequence.Create(useUnscaledTime: true)
							.Group(FadeInCanvasGroup(_canvasGroup, 0.3f, _tweenDuration, true))
							.ChainCallback(() => _isInteractable = true);
	}

	private void DisablePauseMenu() {
		_isInteractable = false;
		_animator.SetTrigger(CLOSE);
		_transitionTweens = Sequence.Create(useUnscaledTime: true)
							.Group(FadeOutCanvasGroup(_canvasGroup, 0, _tweenDuration, true));
	}

	public void ResumeGame() {
		if (_isInteractable && !TransitionEffects.Instance.GetIsTransitioning) {
			AudioManager.PlayOneShot(FMODEvents.Instance.Click_sfx);
			GameManager.Instance.TogglePauseGame();
		}
	}

	public void ReturnToMainMenu() {
		if (_isInteractable && !TransitionEffects.Instance.GetIsTransitioning) {
			_isInteractable = false;
			AudioManager.PlayOneShot(FMODEvents.Instance.Click_sfx);
			GameManager.Instance.ReturnToMainMenu();
		}
	}

	public void RestartLevel() {
		if (_isInteractable && !TransitionEffects.Instance.GetIsTransitioning) {
			AudioManager.PlayOneShot(FMODEvents.Instance.Click_sfx);
			GameManager.Instance.RestartLevel();
		}
	}
}