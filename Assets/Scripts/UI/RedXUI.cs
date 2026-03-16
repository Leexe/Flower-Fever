using PrimeTween;
using UnityEngine;
using UnityEngine.UI;

public class RedXUI : UI {
	[Header("Reference")]
	[SerializeField] private Image _image;
	[SerializeField] private RectTransform _rectTransform;

	[Header("Red X Tween")]
	[SerializeField] private float _finalOpacity;
	[SerializeField] private float _fadeInDuration;
	[SerializeField] private float _fadeOutDuration;

	private Sequence _sequence;
	private Vector2 _initialPos;
	private Vector2 _endPos;

	private void Start() {
		_initialPos = _rectTransform.anchoredPosition;
		_endPos = new Vector2(_rectTransform.anchoredPosition.x, _rectTransform.anchoredPosition.y + _rectTransform.sizeDelta.y * 1.6f);
	}

	public void StartTween() {
		_sequence.Stop();
		_sequence = Sequence.Create()
								.Group(TweenPosition(_rectTransform, _initialPos, _endPos, _fadeInDuration))
								.Chain(TweenPosition(_rectTransform, _endPos, _initialPos, _fadeOutDuration));
	}
}