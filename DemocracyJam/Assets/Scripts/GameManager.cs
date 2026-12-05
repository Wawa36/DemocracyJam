using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class GameManager : MonoBehaviour
{
	[SerializeField]
	Post[] m_allPosts;
	List<Post> m_remainingPosts = new List<Post>();
	List<Post> m_previousPosts = new List<Post>();
	public Algorithm m_algorithm;

	private void Start()
	{
		m_algorithm = new Algorithm();
		m_remainingPosts = m_allPosts.ToList();
	}

	public Post NextPost()
	{
		var nextPost = m_algorithm.NextPost(m_remainingPosts);
		m_remainingPosts.Remove(nextPost);
		m_previousPosts.Add(nextPost);
		return nextPost;
	}

	public Post PreviousPost(Post currentPost)
	{
		int index = GetIndexOfPreviousPost(currentPost) - 1;

		return m_previousPosts[index];
	}

	int GetIndexOfPreviousPost(Post post)
	{
		for (int i = 0; i < m_previousPosts.Count; i++)
		{
			if (m_previousPosts[i] == post)
			{
				return i;
			}
		}
		return -1;
	}
}
