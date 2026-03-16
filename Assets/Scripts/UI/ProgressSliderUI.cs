using PrimeTween;
using UnityEngine;
using UnityEngine.UI;

public class ProgressSliderUI : UI {
	[Header("Header")]
	[SerializeField] private Slider _slider;

	[Header("Slider Tween")]
	[Tooltip("Time it takes for one percent to fill up in the bar")]
	[SerializeField] private float _timePerPercent = 0.2f;

	private Tween _sliderTween;

	private void Start() {
		UpdateSlider(0, 1);
	}

	private void OnEnable() {
		GameManager.Instance.OnCollectDropletUI.AddListener(UpdateSlider);
	}

	private void OnDisable() {
		GameManager.Instance?.OnCollectDropletUI.RemoveListener(UpdateSlider);
	}

	private void UpdateSlider(int dropletsCollected, int maxDroplets) {
		float completionPercentage = (float)dropletsCollected / maxDroplets;
		if (completionPercentage == 0) {
			_slider.value = 0;
		}
		else {
			_sliderTween.Stop();
			_sliderTween = TweenSlider(_slider, _slider.value, completionPercentage, _timePerPercent * (completionPercentage - _slider.value) * 100);
		}
	}
}