using System.Collections;
using UnityEngine;

public class UI_Float : MonoBehaviour
{

	private void Start()
	{
		StartCoroutine(FloatRandomly());
	}

	IEnumerator FloatRandomly()
	{
		RectTransform rectTransform = GetComponent<RectTransform>();
		var startPosition = rectTransform.anchoredPosition;

		while (true)
		{
			var variance = 0.01f * Mathf.Sin(Time.time * 0.001f);
			rectTransform.anchoredPosition = startPosition + Vector2.up * variance;
			yield return null;
		}
	}
}
