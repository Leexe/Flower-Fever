using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class LevelManager : PersistantSingleton<LevelManager> {
	public enum Levels {
		initialScene,
		mainMenu,
		level1,
		level2,
		level3,
	}

	// Private Variables
	private Levels _levelToLoad = Levels.mainMenu;

	// Events
	[HideInInspector] public Levels CurrentLevel;
	[HideInInspector] public UnityEvent<Levels> OnLevelLoaded;
	[HideInInspector] public UnityEvent<Levels> OnTransitionLevel;

	override protected void Awake() {
		base.Awake();
		CurrentLevel = (Levels)SceneManager.GetActiveScene().buildIndex;
		SceneManager.sceneLoaded += OnSceneLoaded;
	}

	private void OnSceneLoaded(Scene scene, LoadSceneMode mode = LoadSceneMode.Single) {
		Time.timeScale = 1f;
		CurrentLevel = (Levels)scene.buildIndex;
		DealWithSceneLoadSounds(CurrentLevel);
		OnLevelLoaded?.Invoke(CurrentLevel);
	}

	public void DealWithSceneLoadSounds(Levels scene) {
		if (CurrentLevel == Levels.mainMenu) {
			AudioManager.PlayOneShot(FMODEvents.Instance.ScribbleTransition_sfx);
		}
		else if (CurrentLevel == Levels.level1) {
			AudioManager.PlayOneShot(FMODEvents.Instance.SunflowerTransition_sfx);
		}
		else if (CurrentLevel == Levels.level2) {
			AudioManager.PlayOneShot(FMODEvents.Instance.LavenderTransition_sfx);
		}
		else if (CurrentLevel == Levels.level3) {
			AudioManager.PlayOneShot(FMODEvents.Instance.RoseTransition_sfx);
		}
	}

	public void StartLoadMainMenu() {
		_levelToLoad = Levels.mainMenu;
		OnTransitionLevel?.Invoke(_levelToLoad);
	}

	public void StartRestartLevel() {
		_levelToLoad = GetCurrentScene();
		OnTransitionLevel?.Invoke(_levelToLoad);
	}

	public void StartLoadLevel(Levels scenes) {
		_levelToLoad = scenes;
		OnTransitionLevel?.Invoke(_levelToLoad);
	}

	public void StartLoadNextLevel() {
		if (CurrentLevel == Levels.level3) {
			Debug.LogError("Can't go to the next level, this is the last level");
			return;
		}
		_levelToLoad = CurrentLevel + 1;
		OnTransitionLevel?.Invoke(_levelToLoad);
	}

	public void LoadBufferedLevel() {
		SceneManager.LoadScene((int)_levelToLoad);
	}

	public Levels GetCurrentScene() {
		return (Levels)SceneManager.GetActiveScene().buildIndex;
	}

	public static string GetHighScoreProgressAsString(Levels level) {
		return GetLevelNameAsString(level) + "_HighScoreProgress";
	}

	public static string GetHighScoreBlundersAsString(Levels level) {
		return GetLevelNameAsString(level) + "_HighScoreBlunders";
	}

	public static string GetLevelNameAsString(Levels level) {
		return level.ToString();
	}
}