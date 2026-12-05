using UnityEngine;
using UnityEngine.UI;

public class UI_Box : MonoBehaviour
{
	[SerializeField]
	RawImage m_texture;

	[SerializeField]
	Image m_liked, m_notLiked;

	[SerializeField]
	Image[] m_carousel;

	[SerializeField]
	GameManager m_gameManager;
	Post m_currentPost;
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

	private void ResetTemplate()
	{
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
		SetToPost(m_gameManager.NextPost());
	}

	public void Previous()
	{
		SetToPost(m_gameManager.PreviousPost(m_currentPost));
	}

	void SetToCarousel(int i)
	{
		m_texture.texture = m_currentPost.m_images[i];
	}

	public void Like()
	{
		m_liked.gameObject.SetActive(true);
		m_notLiked.gameObject.SetActive(false);
	}

	public void NotLike()
	{
		m_liked.gameObject.SetActive(false);
		m_notLiked.gameObject.SetActive(true);
	}

	void SetToPost(Post post)
	{
		m_currentPost = post;
		ResetTemplate();
	}
}
