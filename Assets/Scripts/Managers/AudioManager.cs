using UnityEngine;
using UnityEngine.SceneManagement;
using FMODUnity;
using FMOD.Studio;
using System.Collections;
using System.Collections.Generic;

public class AudioManager : PersistantSingleton<AudioManager> {
	[Header("Banks")]
	[Tooltip("List of Banks to load")] [FMODUnity.BankRef]
	[SerializeField] private List<string> Banks;

	private float _masterVolume = 1f;
	private float _musicVolume = 1f;
	private float _gameVolume = 1f;

	private Bus _masterBus;
	private Bus _musicBus;
	private Bus _gameBus;

	private List<EventInstance> _eventInstances;
	private List<StudioEventEmitter> _eventEmitters;

	// Music Instances
	private EventInstance _menuMusicTrack;
	private EventInstance _sunFlowerMusicTrack;
	private EventInstance _lavenderMusicTrack;
	private EventInstance _roseMusicTrack;
	private EventInstance _currentMusicTrack;
	private EventInstance _flyLaugh;

	protected override void Awake() {
		base.Awake();

		_eventInstances = new List<EventInstance>();
		_eventEmitters = new List<StudioEventEmitter>();
	}

	private void Start() {
		// Load in Banks 
		StartCoroutine(LoadMusicAsync());

		// Fetch audio preferences
		_masterVolume = PlayerPrefs.GetFloat("MasterVolume", 1f);
		_musicVolume = PlayerPrefs.GetFloat("MusicVolume", 0.7f);
		_gameVolume = PlayerPrefs.GetFloat("GameVolume", 0.7f);
	}

	private void OnDestroy() {
		CleanUp();
		SaveAudioPref();
	}

	private void HandleMusicOnSceneChange(LevelManager.Levels level) {
		_currentMusicTrack.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);

		// Set the track to a level track if possible
		if (level == LevelManager.Levels.mainMenu) {
			SwitchMusicTrack(_menuMusicTrack);
			PlayCurrentMusicTrack();
		}
		else if (level == LevelManager.Levels.level1) {
			SwitchMusicTrack(_sunFlowerMusicTrack);
		}
		else if (level == LevelManager.Levels.level2) {
			SwitchMusicTrack(_lavenderMusicTrack);
		}
		else if (level == LevelManager.Levels.level3) {
			SwitchMusicTrack(_roseMusicTrack);
		}

		_currentMusicTrack.setTimelinePosition(0);
		ModifyGlobalParameter("TrackVol", 0);
	}

	private IEnumerator LoadMusicAsync() {
		// Start an asynchronous operation to load the scene
		AsyncOperation async = SceneManager.LoadSceneAsync((int)LevelManager.Levels.mainMenu);

		// Don't lead the scene start until all Studio Banks have finished loading
		async.allowSceneActivation = false;

		// Iterate all the Studio Banks and start them loading in the background
		// including the audio sample data
		foreach (var bank in Banks) {
			FMODUnity.RuntimeManager.LoadBank(bank, true);
		}

		// Keep yielding the co-routine until all the bank loading is done
		// (for platforms with asynchronous bank loading)
		while (!FMODUnity.RuntimeManager.HaveAllBanksLoaded) {
			yield return null;
		}

		// Keep yielding the co-routine until all the Bank loading is done
		while (FMODUnity.RuntimeManager.AnySampleDataLoading()) {
			yield return null;
		}

		OnBanksLoaded();

		// Allow the scene to be activated. This means that any OnActivated() or Start()
		// methods will be guaranteed that all FMOD Studio loading will be completed and
		// there will be no delay in starting events
		async.allowSceneActivation = true;

		// Keep yielding the co-routine until scene loading and activation is done.
		while (!async.isDone) {
			yield return null;
		}
	}
	
	// Things that should be initialized after banks have been loaded
	private void OnBanksLoaded() {
    // Load all the buses
		_masterBus = RuntimeManager.GetBus("bus:/");
		_musicBus = RuntimeManager.GetBus("bus:/Music");
		_gameBus = RuntimeManager.GetBus("bus:/SFX");

		
		// Assign music instances
		_menuMusicTrack = CreateInstance(FMODEvents.Instance.Menu_Track);
		_sunFlowerMusicTrack = CreateInstance(FMODEvents.Instance.Sunflower_Track);
		_lavenderMusicTrack = CreateInstance(FMODEvents.Instance.Lavender_Track);
		_roseMusicTrack = CreateInstance(FMODEvents.Instance.Rose_Track);
		_flyLaugh = CreateInstance(FMODEvents.Instance.Lose_sfx);

		// Event Listeners
		LevelManager.Instance.OnLevelLoaded.AddListener(HandleMusicOnSceneChange);
		HandleMusicOnSceneChange(LevelManager.Instance.GetCurrentScene());
  }
	

	public void PlayFlyLaughTrack() {
		_flyLaugh.setTimelinePosition(0);
		_flyLaugh.start();
	}

	public void StopFlyLaughTrack() {
		_flyLaugh.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
	}

	// Switches the current music track to another track
	public void SwitchMusicTrack(EventInstance newTrack) {
		_currentMusicTrack.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
		_currentMusicTrack = newTrack;
		_currentMusicTrack.setTimelinePosition(0);
		_currentMusicTrack.start();
		_currentMusicTrack.setPaused(true);
	}

	// Switches one track to another track
	public static void SwitchTrack(ref EventInstance currentTrack, EventInstance newTrack) {
		currentTrack.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
		currentTrack = newTrack;
		currentTrack.setTimelinePosition(0);
		currentTrack.start();
		currentTrack.setPaused(true);
	}

	// Plays the current music track
	public void PlayCurrentMusicTrack() {
		_currentMusicTrack.setPaused(false);
	}

	// Pauses the current music track
	public void PauseCurrentMusicTrack() {
		_currentMusicTrack.setPaused(true);
	}

	// Restarts the current track
	public void RestartCurrentMusicTrack() {
		_currentMusicTrack.setTimelinePosition(0);
	}

	// Restarts the current track
	public void StopCurrentMusicTrack() {
		_currentMusicTrack.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
	}

	// Changes a specific parameter for the current music track
	public void ModifyGlobalParameter(string parameterName, float val) {
		FMODUnity.RuntimeManager.StudioSystem.setParameterByName(parameterName, val);
	}

	// Plays a sound effect
	public static void PlayOneShot(EventReference sound) {
		RuntimeManager.PlayOneShot(sound);
	}

	// Plays a sound effect attached to a game object
	public static void PlayOneShotAttached(EventReference sound, GameObject gameObject) {
		RuntimeManager.PlayOneShotAttached(sound, gameObject);
	}

	// Plays a sound effect at a position in the world
	public static void PlayOneShotAtPos(EventReference sound, Vector3 pos) {
		RuntimeManager.PlayOneShot(sound, position: pos);
	}

	// Initalizes an event emitter
	public StudioEventEmitter InitalizeEventEmitter(EventReference eventReference, GameObject gameObject) {
		StudioEventEmitter emitter = gameObject.GetComponent<StudioEventEmitter>();
		emitter.EventReference = eventReference;
		_eventEmitters.Add(emitter);
		return emitter;
	}

	// Creates an instance of a sound event
	public EventInstance CreateInstance(EventReference eventReference) {
		EventInstance eventInstance = RuntimeManager.CreateInstance(eventReference);
		eventInstance.setTimelinePosition(0);
		_eventInstances.Add(eventInstance);
		return eventInstance;
	}

	// Creates an instance of a sound event and attaches it to a game object
	public EventInstance CreateInstanceAndAttach(EventReference eventReference, GameObject gameObject) {
		EventInstance eventInstance = RuntimeManager.CreateInstance(eventReference);
		RuntimeManager.AttachInstanceToGameObject(eventInstance, gameObject);
		_eventInstances.Add(eventInstance);
		return eventInstance;
	}

	// Delete an event instance
	public void DeleteInstance(EventInstance eventInstance) {
		_eventInstances.Remove(eventInstance);
		eventInstance.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
		eventInstance.release();
	}

	// Play an instant at the start of the instance
	public static void PlayInstanceAtStart(EventInstance instance) {
		instance.setTimelinePosition(0);
		instance.start();
	}

	// Play an instant at the start of the instance
	public static void PlayInstance(EventInstance instance) {
		instance.start();
	}

	// Play an instant at the start of the instance
	public static void StopInstance(EventInstance instance) {
		instance.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
	}

	// Returns a boolean indicating if an instance is playing
	public bool InstanceIsPlaying(EventInstance instance) {
		PLAYBACK_STATE state;
		instance.getPlaybackState(out state);
		return state != PLAYBACK_STATE.STOPPED;
	}

	// Cleans up sound events and event emitters
	private void CleanUp() {
		foreach (EventInstance eventInstance in _eventInstances) {
			eventInstance.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
			eventInstance.release();
		}
		foreach (StudioEventEmitter emitter in _eventEmitters) {
			emitter.Stop();
		}
	}

	// Save audio preferences to file
	public void SaveAudioPref() {
		PlayerPrefs.SetFloat("MasterVolume", _masterVolume);
		PlayerPrefs.SetFloat("MusicVolume", _musicVolume);
		PlayerPrefs.SetFloat("GameVolume", _gameVolume);
	}


	// Getters and Setters


	public float GetMasterVolume() => _masterVolume;
	public float GetMusicVolume() => _musicVolume;
	public float GetGameVolume() => _gameVolume;

	public void SetMasterVolume(float masterVolume) {
		_masterVolume = Mathf.Clamp(masterVolume, 0f, 1f);
		_masterBus.setVolume(_masterVolume);
	}

	public void SetMusicVolume(float musicVolume) {
		_musicVolume = Mathf.Clamp(musicVolume, 0f, 1f);
		_musicBus.setVolume(_musicVolume);
	}

	public void SetGameVolume(float gameVolume) {
		_gameVolume = Mathf.Clamp(gameVolume, 0f, 1f);
		_gameBus.setVolume(_gameVolume);
	}
}

