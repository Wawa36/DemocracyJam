using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_Box : MonoBehaviour
{
	[SerializeField]
	RawImage m_texture;

	[SerializeField]
	Image m_liked, m_notLiked;

	[SerializeField]
	GameObject m_arrowLeft, m_arrowRight, m_arrowUp, m_arrowDown;

	[SerializeField]
	Image[] m_carousel;

	[SerializeField]
	TMP_Text m_likes;

	[SerializeField]
	GameManager m_gameManager;
	public Post m_currentPost;
	int CarouselIndex
	{
		get => m_carouselIndex;
		set
		{
			if (value < 0)
				value = 0;
			else if (value >= m_currentPost.m_images.Length)
				value = m_currentPost.m_images.Length - 1;

			m_carouselIndex = value;
			SetToCarousel(m_carouselIndex);
		}
	}
	int m_carouselIndex = 0;

	[SerializeField]
	Color m_grey;

	[SerializeField]
	Color m_fadeColor;

	public void Initialize()
	{
		Next();
		m_arrowUp.SetActive(false);
	}

	private void ResetTemplate()
	{
		m_liked.transform.parent.gameObject.SetActive(m_currentPost.m_showLikes);
		m_likes.text = m_currentPost.m_likes;
		UpdateLiked(m_currentPost.Liked);

		SetCarouselDots();

		CarouselIndex = 0;
	}

	public void CarouselNext()
	{
		CarouselIndex++;
	}

	public void CarouselPrevious()
	{
		CarouselIndex--;
	}

	public void Next()
	{
		var nextPost = m_gameManager.NextPost();
		m_arrowUp.SetActive(true);
		SetToPost(nextPost);
	}

	public void Previous()
	{
		SetToPost(m_gameManager.PreviousPost(m_currentPost));
	}

	void SetToCarousel(int i)
	{
		foreach (var image in m_carousel)
		{
			image.gameObject.GetComponent<Image>().color = m_grey;
		}
		m_carousel[i].gameObject.GetComponent<Image>().color = Color.white;
		m_arrowLeft.SetActive(i > 0);
		m_arrowRight.SetActive(i < m_currentPost.m_images.Length - 1);
		m_texture.texture = m_currentPost.m_images[i];
	}

	public void Like()
	{
		m_currentPost.Liked = !m_currentPost.Liked;
		UpdateLiked(m_currentPost.Liked);

		if (m_currentPost.Liked)
		{
			m_gameManager.m_algorithm.Like(m_currentPost);
			StartCoroutine(LikeEffect());
		}
		else
		{
			m_gameManager.m_algorithm.Unlike(m_currentPost);
		}
	}

	void UpdateLiked(bool liked)
	{
		m_liked.gameObject.SetActive(liked);
		m_notLiked.gameObject.SetActive(!liked);
	}

	void SetToPost(Post post)
	{
		if (post == null)
		{
			Debug.LogError("No more posts available.");
			return;
		}

		m_currentPost = post;
		ResetTemplate();
	}


	void SetCarouselDots()
	{
		if (m_currentPost.m_images.Length == 1)
		{
			for (int i = 0; i < m_carousel.Length; i++)
			{
				m_carousel[i].gameObject.SetActive(false);
			}
			return;
		}

		for (int i = 0; i < m_carousel.Length; i++)
		{
			if (i < m_currentPost.m_images.Length)
			{
				m_carousel[i].gameObject.SetActive(true);
			}
			else
			{
				m_carousel[i].gameObject.SetActive(false);
			}
		}
	}

	public void Offset(float offset)
	{
		var rectTransform = GetComponent<RectTransform>();
		var anchoredPosition = rectTransform.anchoredPosition;
		anchoredPosition.y = offset;
		rectTransform.anchoredPosition = anchoredPosition;
		m_texture.color = Color.Lerp(Color.white, m_fadeColor, Mathf.Abs(offset) / 300f);
	}

	public void ResetOffset()
	{
		var rectTransform = GetComponent<RectTransform>();
		var anchoredPosition = rectTransform.anchoredPosition;
		anchoredPosition.y = 0;
		rectTransform.anchoredPosition = anchoredPosition;

		if (this.isActiveAndEnabled)
			StartCoroutine(FadeIn());
	}

	IEnumerator LikeEffect()
	{
		m_liked.transform.localScale = Vector3.zero;
		m_liked.gameObject.SetActive(true);
		float duration = 0.25f;
		float elapsedTime = 0f;
		while (elapsedTime < duration)
		{
			elapsedTime += Time.deltaTime;
			float t = Mathf.Clamp01(elapsedTime / duration);
			float sineValue = Mathf.Lerp(0, Mathf.PI, t);
			Debug.Log($"Sine Value: {Mathf.Sin(sineValue)}");
			m_liked.transform.localScale = Vector3.one * (1 + Mathf.Sin(sineValue));
			yield return null;
		}
		m_liked.transform.localScale = Vector3.one;
	}

	IEnumerator FadeIn()
	{
		m_texture.color = m_fadeColor;
		var startOffset = -35f;
		var endOffset = 0f;
		var rectTransform = GetComponent<RectTransform>();
		var anchoredPosition = rectTransform.anchoredPosition;
		anchoredPosition.y = startOffset;
		rectTransform.anchoredPosition = anchoredPosition;

		float duration = 0.15f;
		float elapsedTime = 0f;
		while (elapsedTime < duration)
		{
			elapsedTime += Time.deltaTime;
			float t = Mathf.Clamp01(elapsedTime / duration);
			m_texture.color = Color.Lerp(m_fadeColor, Color.white, t);
			anchoredPosition.y = Mathf.Lerp(startOffset, endOffset, t);
			rectTransform.anchoredPosition = anchoredPosition;
			yield return null;
		}
		m_texture.color = Color.white;
	}
}
