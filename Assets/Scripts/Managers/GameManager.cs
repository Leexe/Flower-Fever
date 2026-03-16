using UnityEngine;
using UnityEngine.Events;

public class GameManager : Singleton<GameManager> {
	[Header("References")]
	[SerializeField] private RectTransform _playAreaRectTransform;

	[Header("Lane Data")]
	[SerializeField] private int _maxLanes = 4;
	[SerializeField] private float _laneWidth = 140f;

	[Header("Timer Data")]
	[SerializeField] private int BPM = 100;
	private bool _tickingEnabled = true;
	private float _secondsPerBeat;
	private float _BPMTimer = 0;
	private float _numTicks = 0;

	[Header("Game Data")]
	[SerializeField] private int _maxMistakesInARow = 3;
	[SerializeField] private int _tickStartOffset = 3;
	[SerializeField] private int _ticksInSong = 196;
	[SerializeField] private int _tickEndOffset = 6;
	[Range(0f, 1f)]
	[SerializeField] private float _dropletsMult = 0.8f;
	private LevelManager.Levels _currentLevel;
	private int _maxTicks;
	private int _dropletsGoal;
	private int _blunders = 0;
	private int _blundersInARow = 0;
	private int _dropletsCollected = 0;
	private bool _gameEnded = false;

	// Events
	[HideInInspector] public UnityEvent<Vector2> OnPlayerMove; // playerPosition
	[HideInInspector] public UnityEvent OnTick;
	// Events - Music
	[HideInInspector] public UnityEvent OnSongStart;
	[HideInInspector] public UnityEvent OnSongFinish;
	// Events - Blunders
	[HideInInspector] public UnityEvent OnCollectDroplet;
	[HideInInspector] public UnityEvent OnMistimedClick;
	[HideInInspector] public UnityEvent OnFlyTouched;
	[HideInInspector] public UnityEvent<int> OnMissedDroplet; // lanes
	// Events - UI
	[HideInInspector] public UnityEvent<int, int> OnCollectDropletUI; // dropletsCollected, maxDroplets
	[HideInInspector] public UnityEvent<int> OnBlundersUI; // numMissedDroplets
	// Events - Game State
	[HideInInspector] public UnityEvent OnWinGame;
	[HideInInspector] public UnityEvent OnLoseGame;
	[HideInInspector] public UnityEvent OnPause;
	[HideInInspector] public UnityEvent OnResume;

	// Variables
	private bool _isTransition => TransitionEffects.Instance.GetIsTransitioning;
	private bool _gamePaused = false;
	private float _timeOnLevel = 0f;
	private float _playAreaMaxWidth;
	private float _playAreaMaxHeight;
	private float _gapBetweenLanes;

	protected override void Awake() {
		base.Awake();

		_secondsPerBeat = 60f / BPM;
		_maxTicks = _ticksInSong + _tickStartOffset + _tickEndOffset;
		_dropletsGoal = (int) Mathf.Floor(_ticksInSong * _dropletsMult);
		_playAreaMaxWidth = _playAreaRectTransform.sizeDelta.x;
		_playAreaMaxHeight = _playAreaRectTransform.sizeDelta.y;
		_gapBetweenLanes = GetGapBetweenLanes();
	}

	private void OnEnable() {
		OnCollectDroplet.AddListener(AddToScore);
		OnCollectDroplet.AddListener(ResetBlundersInARow);
		OnCollectDropletUI.AddListener(UpdateVolumeParameter);
		OnFlyTouched.AddListener(FlyTouched);
		OnMistimedClick.AddListener(MistimedClick);
		OnSongFinish.AddListener(WinGame);
		OnSongFinish.AddListener(StopTicks);
		OnMissedDroplet.AddListener(WaterDropletMissed);
		OnPause.AddListener(DisableGameInput);
		OnResume.AddListener(EnableGameInput);
		InputManager.Instance.OnEscapePerformed.AddListener(TogglePauseGame);
		InputManager.Instance.OnRestartPerformed.AddListener(RestartLevel);

		LockCursor();
	}

	private void OnDisable() {
		InputManager.Instance?.OnEscapePerformed.RemoveListener(TogglePauseGame);
		SaveHighScore();
		_dropletsCollected = 0;
		UnlockCursor();
	}

	private void Start() {
		_currentLevel = LevelManager.Instance.CurrentLevel;
	}

	private void Update() {
		DealWithLevelTimer(Time.deltaTime, ref _timeOnLevel);
	}

	private void FixedUpdate() {
		DealWithTick(Time.fixedDeltaTime, _secondsPerBeat, _tickingEnabled, ref _BPMTimer);
	}

	private void UpdateVolumeParameter(int _dropletsCollected, int _maxDroplets) {
		AudioManager.Instance.ModifyGlobalParameter("progress", (float) _dropletsCollected / _maxDroplets);
	}

	private void AddToScore() {
		_dropletsCollected++;
		OnCollectDropletUI?.Invoke(_dropletsCollected, _dropletsGoal);
	}

	private void WinGame() {
		_gameEnded = true;
		SaveHighScore();
		UnlockCursor();
		OnWinGame?.Invoke();
	}

	private void LoseGame() {
		_gameEnded = true;
		StopTicks();
		SaveHighScore();
		UnlockCursor();
		OnLoseGame?.Invoke();
	}

	private void WaterDropletMissed(int lane) {
		TriggerBlunder();
	}

	private void FlyTouched() {
		TriggerBlunder();
	}

	private void MistimedClick() {
		TriggerBlunder();
	}

	private void TriggerBlunder() {
		_blunders++;
		_blundersInARow++;
		OnBlundersUI?.Invoke(_blunders);

		if (_blundersInARow >= _maxMistakesInARow && !_gameEnded) {
			LoseGame();
		}
	}

	private void ResetBlundersInARow() {
		_blundersInARow = 0;
	}

	private void EnableGameInput() {
		InputManager.Instance.EnablePlayerInput();
	}

	private void DisableGameInput() {
		InputManager.Instance.DisablePlayerInput();
	}

	/** Tick Methods **/

	private void DealWithLevelTimer(float deltaTime, ref float timeOnLevel) {
		if (_tickingEnabled) {
			timeOnLevel += deltaTime;
		}
	}

	private void DealWithTick(float deltaTime, float secondsPerBeat, bool tickingEnabled, ref float BPMTimer) {
		if (!tickingEnabled)
			return;

		if (BPMTimer > secondsPerBeat) {
			_numTicks++;
			OnTick?.Invoke();
			// AudioManager.PlayOneShot(FMODEvents.Instance.Metronome_sfx);
			DealWithSongEnd();
			BPMTimer -= secondsPerBeat;
		}

		if (_numTicks == _tickStartOffset) {
			AudioManager.Instance.PlayCurrentMusicTrack();
			OnSongStart?.Invoke();
		}

		_BPMTimer += deltaTime;
	}

	private void DealWithSongEnd() {
		if (_numTicks == _maxTicks) {
			OnSongFinish?.Invoke();
		}
	}

	public void TogglePauseGame() {
		if (_gamePaused && !_isTransition) {
			Time.timeScale = 1;
			LockCursor();
			OnResume?.Invoke();
			AudioManager.Instance.PlayCurrentMusicTrack();
			_gamePaused = !_gamePaused;
		}
		else if (!_gameEnded && !_isTransition) {
			UnlockCursor();
			OnPause?.Invoke();
			Time.timeScale = 0;
			AudioManager.Instance.PauseCurrentMusicTrack();
			_gamePaused = !_gamePaused;
		}
	}

	private void StartTick() {
		_tickingEnabled = true;
	}

	private void StopTicks() {
		_tickingEnabled = false;
	}

	public void RestartLevel() {
		if (!TransitionEffects.Instance.GetIsTransitioning) {
			AudioManager.PlayOneShot(FMODEvents.Instance.Click_sfx);
			LevelManager.Instance.StartRestartLevel();
			StopTicks();
			_gameEnded = true;
		}
	}

	public void ReturnToMainMenu() {
		if (!TransitionEffects.Instance.GetIsTransitioning)
    LevelManager.Instance.StartLoadMainMenu();
  }

	private void LockCursor() {
		Cursor.lockState = CursorLockMode.Locked;
		Cursor.visible = false;
	}

	private void UnlockCursor() {
		Cursor.lockState = CursorLockMode.None;
		Cursor.visible = true;
	}

	private void SaveHighScore() {
		string highScoreProgressName = LevelManager.GetHighScoreProgressAsString(_currentLevel);
		string highScoreBlunderName = LevelManager.GetHighScoreBlundersAsString(_currentLevel);
		float currentHighScoreProgress = PlayerPrefs.GetFloat(highScoreProgressName, 0f);
		int currentHighScoreBlunder = PlayerPrefs.GetInt(highScoreBlunderName, 0);

		if (GetProgress > currentHighScoreProgress) {
			PlayerPrefs.SetFloat(highScoreProgressName, GetProgress);
			PlayerPrefs.SetInt(highScoreBlunderName, _blunders);
		}
		else if (GetProgress == currentHighScoreProgress && _blunders < currentHighScoreBlunder) {
			PlayerPrefs.SetInt(highScoreBlunderName, _blunders);
		}
	}

	/** Public Methods **/

	public float GetGapBetweenLanes() {
		return GetGapBetweenLanes(_laneWidth, _playAreaMaxWidth, _maxLanes);
	}

	public static float GetGapBetweenLanes(float laneSize, float playAreaSize, int maxLanes) {
		float sizeOfLines = laneSize;
		float sizeOfEmptyArea = (playAreaSize - laneSize * maxLanes) / maxLanes;
		return (sizeOfLines + sizeOfEmptyArea) / 2;
	}

	public Vector2 GetObjectPositionInLanes(int rowIndex, float yPos) {
		return new Vector2(_playAreaMaxWidth / _maxLanes * rowIndex + _gapBetweenLanes, yPos);
	}

	/** Getters and Setters **/

	public bool PlayerCanMove => !_gamePaused && !_gameEnded;
	public float GetProgress => (float) _dropletsCollected / _dropletsGoal;
	public float GetTimeOnLevel => _timeOnLevel;
	public float GetLaneWidth => _laneWidth;
	public float GetSecondsPerBeat => _secondsPerBeat;
	public float GetPlayAreaMaxHeight => _playAreaMaxHeight;
	public int GetMaxLanes => _maxLanes;
	public int GetMaxTicks => _maxTicks;
	public int GetTicksInSong => _ticksInSong;
	public int GetDropletGoal => _dropletsGoal;
}