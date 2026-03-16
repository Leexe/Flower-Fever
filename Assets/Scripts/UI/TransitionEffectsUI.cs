using UnityEngine;

public class TransitionEffects : Singleton<TransitionEffects> {
	[Header("References")]
	[SerializeField] private Animator _animator;

	private bool _isTransitioning = true;
	private int FADE_IN;
	private int FADE_OUT;

	protected override void Awake() {
		base.Awake();

		FADE_IN = Animator.StringToHash("FadeIn");
		FADE_OUT = Animator.StringToHash("FadeOut");
	}

	public void OnEnable() {
		LevelManager.Instance.OnTransitionLevel.AddListener(FadeInTransition);
		LevelManager.Instance.OnLevelLoaded.AddListener(FadeOutTransition);
	}

	public void OnDisable() {
		LevelManager.Instance?.OnTransitionLevel.RemoveListener(FadeInTransition);
		LevelManager.Instance?.OnLevelLoaded.RemoveListener(FadeOutTransition);
	}

	private void FadeInTransition(LevelManager.Levels scenes) {
		_isTransitioning = true;
		AudioManager.PlayOneShot(FMODEvents.Instance.ScribbleTransition_sfx);
		_animator.SetTrigger(FADE_IN);
	}

	private void FadeOutTransition(LevelManager.Levels scenes) {
		_isTransitioning = true;
		_animator.SetTrigger(FADE_OUT);
	}

	// Animator Events

	public void TriggerLoadNewLevel() {
		LevelManager.Instance.LoadBufferedLevel();
	}

	public void FadeOutFinished() {
		_isTransitioning = false;
	}

	// Getters and Setters

	public bool GetIsTransitioning => _isTransitioning;
}