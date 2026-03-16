using PrimeTween;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI : MonoBehaviour {
	protected void DisableUI() {
		gameObject.SetActive(false);
	}

	/** Image Transparency Methods **/

	protected static Tween FadeInCanvasGroup(CanvasGroup text, float endAlpha = 1, float duration = 0.7f, bool unscaledTime = false) {
		return Tween.Custom(text.alpha, endAlpha, duration, newVal => text.alpha = endAlpha, Ease.InOutSine, useUnscaledTime: unscaledTime);
	}

	protected static Tween FadeOutCanvasGroup(CanvasGroup text, float endAlpha = 0, float duration = 0.7f, bool unscaledTime = false) {
		return Tween.Custom(text.alpha, 0, duration, newVal => text.alpha = newVal, Ease.InOutSine, useUnscaledTime: unscaledTime);
	}

	protected static Tween FadeInText(TextMeshProUGUI text, bool unscaledTime = false) {
		return Tween.Custom(text.color, Color.white, 1.5f, newVal => text.color = newVal, Ease.InOutSine, useUnscaledTime: unscaledTime);
	}

	protected static Tween FadeInText(TextMeshProUGUI text, Color endColor, float duration = 0.7f, bool unscaledTime = false) {
		return Tween.Custom(text.color, endColor, duration, newVal => text.color = newVal, Ease.InOutSine, useUnscaledTime: unscaledTime);
	}

	protected static Tween FadeOutText(TextMeshProUGUI text, float duration = 0.7f) {
		return Tween.Custom(text.color, new Color(0f, 0f, 0f, 0f), duration, newVal => text.color = newVal, Ease.InOutSine);
	}

	protected static Tween FadeOutImage(Image image, float duration) {
		return Tween.Custom(image.color.a, 0, duration, newVal => image.color = new Color(image.color.r, image.color.g, image.color.b, newVal));
	}

	protected static Tween FadeOutImage(Image image, float opacityFinal, float duration) {
		return Tween.Custom(image.color.a, opacityFinal, duration, newVal => image.color = new Color(image.color.r, image.color.g, image.color.b, newVal));
	}

	protected static Tween FadeInImage(Image image, float duration) {
		return Tween.Custom(image.color.a, 1, duration, newVal => image.color = new Color(image.color.r, image.color.g, image.color.b, newVal));
	}

	protected static Tween FadeInImage(Image image, float opacityFinal, float duration) {
		return Tween.Custom(image.color.a, opacityFinal, duration, newVal => image.color = new Color(image.color.r, image.color.g, image.color.b, newVal));
	}

	protected static Sequence FadeInOutImage(Image image, float opacityFinal, float fadeInOutDuration) {
		return Sequence.Create()
						.Chain(Tween.Custom(image.color.a, opacityFinal, fadeInOutDuration / 2, newVal => image.color = new Color(image.color.r, image.color.g, image.color.b, newVal)))
						.Chain(Tween.Custom(image.color.a, 0, fadeInOutDuration / 2 , newVal => image.color = new Color(image.color.r, image.color.g, image.color.b, newVal)));
	}

	protected static Sequence FadeInOutImage(Image image, float opacityFinal, float fadeInDuration, float fadeOutDuration) {
		return Sequence.Create()
						.Chain(Tween.Custom(image.color.a, opacityFinal, fadeInDuration, newVal => image.color = new Color(image.color.r, image.color.g, image.color.b, newVal)))
						.Chain(Tween.Custom(image.color.a, 0, fadeOutDuration, newVal => image.color = new Color(image.color.r, image.color.g, image.color.b, newVal)));
	}

	protected static void SetImageTransparent(Image image) {
		image.color = new Color(image.color.r, image.color.g, image.color.b, 0);
	}

	protected static void SetImageVisible(Image image) {
		image.color = new Color(image.color.r, image.color.g, image.color.b, 1);
	}

	/** Position Methods **/

	protected static Tween TweenPosition(RectTransform transform, Vector3 oldPos, Vector3 newPos, float duration) {
		return Tween.Custom(oldPos, newPos, duration, newVal => transform.anchoredPosition3D = newVal, Ease.InOutSine);
	}

	protected static Tween TweenPosition(RectTransform transform, Vector2 oldPos, Vector2 newPos, float duration) {
		return Tween.Custom(oldPos, newPos, duration, newVal => transform.anchoredPosition = newVal, Ease.InOutSine);
	}

	protected static Tween TweenPositionFromOriginal(RectTransform transform, Vector3 newPos, float duration, bool unscaledTime = false) {
		return Tween.Custom(transform.position, transform.position + newPos, duration, newVal => transform.anchoredPosition3D = newVal, useUnscaledTime: unscaledTime);
	}

	protected static Tween TweenYPositionFromOriginal(RectTransform transform, float offset, float duration) {
		return Tween.Custom(transform.anchoredPosition, new Vector2(transform.anchoredPosition.x, transform.anchoredPosition.y + offset), duration, newVal => transform.anchoredPosition = newVal);
	}

	/** Scale Methods **/

	protected static Tween TweenScaleFromOriginal(RectTransform transform, float scaleMult, float duration, bool unscaledTime = false) {
		return Tween.Custom(transform.localScale, transform.localScale * scaleMult, duration, newVal => transform.localScale = newVal, useUnscaledTime: unscaledTime);
	}

	protected static Tween TweenSizeDeltaFromOriginal(RectTransform transform, Vector2 scale, float duration, bool unscaledTime = false) {
		return Tween.Custom(transform.sizeDelta, scale, duration, newVal => transform.sizeDelta = newVal, useUnscaledTime: unscaledTime);
	}

	/** Color Methods **/

	protected static Tween TweenColor(Image image, Color originalColor, Color endingColor, float duration) {
		return Tween.Custom(originalColor, endingColor, duration, newVal => image.color = newVal);
	}

	protected static Sequence FlashColor(Image image, Color originalColor, Color flashColor, float riseDuration, float fallDuration) {
		return Sequence.Create()
					.Chain(TweenColor(image, originalColor, flashColor, riseDuration))
					.Chain(TweenColor(image, flashColor, originalColor, fallDuration));
	}

	/** Slider Methods **/

	protected static Tween TweenSlider(Slider slider, float originalVal, float newVal, float duration) {
		return Tween.Custom(originalVal, newVal, duration, newVal => slider.value = newVal, Ease.OutSine);
	}

	/** Helper Methods **/

	protected static float Lerp(float a, float b, float t) {
		return (1.0f - t) * a + b * t;
	}

	protected static float InverseLerp(float a, float b, float v) {
		return (v - a) / (b - a);
	}
}