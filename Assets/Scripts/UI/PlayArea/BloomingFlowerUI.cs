using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BloomingFlowerUI : UI {
	[Header("References")]
	[SerializeField] private List<Sprite> _lavenderSprites;
	[SerializeField] private List<Sprite> _roseSprites;
	[SerializeField] private List<Sprite> _sunflowerSprites;
	[SerializeField] private Image _image;

	[Header("Progress Triggers")]
	[SerializeField] private List<float> _lavenderTriggers;
	[SerializeField] private List<float> _roseTriggers;
	[SerializeField] private List<float> _sunflowerTriggers;

	private LevelManager.Levels _currentLevel;

	private void Start() {
		_currentLevel = LevelManager.Instance.CurrentLevel;
		UpdateImage(0, 1);
	}

	private void OnEnable() {
		GameManager.Instance.OnCollectDropletUI.AddListener(UpdateImage);
	}

	private void OnDisable() {
		GameManager.Instance?.OnCollectDropletUI.AddListener(UpdateImage);
	}

	private void UpdateImage(int dropletsCollected, int maxDroplets) {
		float progress = (float)dropletsCollected / maxDroplets;

		if (_currentLevel == LevelManager.Levels.mainMenu) {
			Debug.LogError("Can not bloom a flower in main menu");
			return;
		}
		else if (_currentLevel == LevelManager.Levels.level1) {
			_image.sprite = GetGrowthImage(progress, ref _sunflowerSprites, ref _sunflowerTriggers);
		}
		else if (_currentLevel == LevelManager.Levels.level2) {
			_image.sprite = GetGrowthImage(progress, ref _lavenderSprites, ref _lavenderTriggers);
		}
		else {
			_image.sprite = GetGrowthImage(progress, ref _roseSprites, ref _roseTriggers);
		}
	}

	private Sprite GetGrowthImage(float progress, ref List<Sprite> flowerSprites, ref List<float> triggersList) {
		for (int i = 0; i < triggersList.Count; i++) {
			if (progress < triggersList[i]) {
				return flowerSprites[i];
			}
		}

		return flowerSprites[flowerSprites.Count - 1];
	}
}

