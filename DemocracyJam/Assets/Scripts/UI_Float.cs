using System.Collections;
using UnityEngine;

public class UI_Float : MonoBehaviour
{
	bool floating = false;
	private void OnEnable()
	{
		floating = true;
		StartCoroutine(FloatRandomly());
	}

	private void OnDisable()
	{
		floating = false;
	}

	IEnumerator FloatRandomly()
	{
		RectTransform rectTransform = GetComponent<RectTransform>();
		var startPosition = rectTransform.anchoredPosition;

		while (floating)
		{
			var variance = 3 * Mathf.Sin(Time.time * 4.5f);
			rectTransform.anchoredPosition = startPosition + (Vector2.up * variance);
			yield return null;
		}
	}
}
