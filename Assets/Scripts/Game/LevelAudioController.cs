using UnityEngine;

public class LevelAudioController : MonoBehaviour {
	private void OnEnable() {
		GameManager.Instance.OnCollectDroplet.AddListener(PlayDropletCatch_sfx);
		GameManager.Instance.OnMistimedClick.AddListener(PlayDropletMiss_sfx);
		GameManager.Instance.OnMissedDroplet.AddListener(PlayDropletFall_sfx);
		GameManager.Instance.OnFlyTouched.AddListener(PlayFlyHurt_sfx);
		GameManager.Instance.OnLoseGame.AddListener(PlayLose_sfx);
		GameManager.Instance.OnLoseGame.AddListener(StopCurrentTrack);
		GameManager.Instance.OnWinGame.AddListener(PlayWin_sfx);
		GameManager.Instance.OnWinGame.AddListener(StopCurrentTrack);
		GameManager.Instance.OnPause.AddListener(PlayPause_sfx);
		GameManager.Instance.OnResume.AddListener(PlayUnpause_sfx);

		LevelManager.Instance.OnTransitionLevel.AddListener(StopLose_sfx);
	}

	private void OnDisable() {
		GameManager.Instance?.OnCollectDroplet.RemoveListener(PlayDropletCatch_sfx);
		GameManager.Instance?.OnMistimedClick.RemoveListener(PlayDropletMiss_sfx);
		GameManager.Instance?.OnMissedDroplet.RemoveListener(PlayDropletFall_sfx);
		GameManager.Instance?.OnFlyTouched.RemoveListener(PlayFlyHurt_sfx);
		GameManager.Instance?.OnLoseGame.RemoveListener(PlayLose_sfx);
		GameManager.Instance?.OnLoseGame.RemoveListener(StopCurrentTrack);
		GameManager.Instance?.OnWinGame.RemoveListener(PlayWin_sfx);
		GameManager.Instance?.OnWinGame.RemoveListener(StopCurrentTrack);
		GameManager.Instance?.OnPause.RemoveListener(PlayPause_sfx);
		GameManager.Instance?.OnResume.RemoveListener(PlayUnpause_sfx);

		LevelManager.Instance?.OnTransitionLevel.RemoveListener(StopLose_sfx);
	}

	private void PlayDropletCatch_sfx() {
		AudioManager.PlayOneShot(FMODEvents.Instance.DropletCatch_sfx);
	}

	private void PlayDropletMiss_sfx() {
		AudioManager.PlayOneShot(FMODEvents.Instance.DropletMiss_sfx);
	}

	private void PlayDropletFall_sfx(int lanes) {
		AudioManager.PlayOneShot(FMODEvents.Instance.DropletFall_sfx);
	}

	private void PlayFlyHurt_sfx() {
		AudioManager.PlayOneShot(FMODEvents.Instance.FlyHurt_sfx);
	}

	private void PlayLose_sfx() {
		AudioManager.Instance.PlayFlyLaughTrack();
	}

	private void StopLose_sfx(LevelManager.Levels level) {
		AudioManager.Instance.StopFlyLaughTrack();
	}

	private void PlayWin_sfx() {
		AudioManager.PlayOneShot(FMODEvents.Instance.Win_sfx);
	}

	private void PlayPause_sfx() {
		AudioManager.PlayOneShot(FMODEvents.Instance.Pause_sfx);
	}

	private void PlayUnpause_sfx() {
		AudioManager.PlayOneShot(FMODEvents.Instance.Unpause_sfx);
	}

	private void StopCurrentTrack() {
		AudioManager.Instance.StopCurrentMusicTrack();
	}
}
