using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HighscoresUI : MonoBehaviour {
	[Header("References")]
	[SerializeField] private GameObject _highScoreGameObject;
	[SerializeField] private TextMeshProUGUI _blundersText;
	[SerializeField] private Slider _progressSlider;
	[SerializeField] private TextMeshProUGUI _progressText;

	[Header("Data")]
	[SerializeField] private LevelManager.Levels level;

	private void Start() {
		LoadDataOntoUI();
	}

	private void LoadDataOntoUI() {
		string highScoreProgressName = LevelManager.GetHighScoreProgressAsString(level);
		string highScoreBlunderName = LevelManager.GetHighScoreBlundersAsString(level);
		float currentHighScoreProgress = PlayerPrefs.GetFloat(highScoreProgressName, 0f);
		int currentHighScoreBlunder = PlayerPrefs.GetInt(highScoreBlunderName, 0);

		if (currentHighScoreProgress >= 0.01f) {
			_progressText.text = Mathf.Floor(currentHighScoreProgress * 100).ToString() + "%";
			_progressSlider.value = currentHighScoreProgress;
			_blundersText.text = currentHighScoreBlunder.ToString();
		}
		else {
			_highScoreGameObject.SetActive(false);
		}
	}
}