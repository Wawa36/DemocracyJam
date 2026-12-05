using System.Collections.Generic;
using UnityEngine;

public class Algorithm
{
	AlgorithmData m_data;

	public Algorithm(AlgorithmData data)
	{
		m_data = data;
	}

	public void Like(Post post)
	{

	}

	public void Unlike(Post post)
	{

	}

	public Post NextPost(List<Post> availablePosts)
	{
		if (!m_data.m_usedFirstPost)
		{
			m_data.m_usedFirstPost = true;
			return m_data.m_firstPost;
		}

		return availablePosts[0];
	}
}

[System.Serializable]
public class AlgorithmData
{
	[SerializeField]
	public Post m_firstPost;
	[System.NonSerialized]
	public bool m_usedFirstPost = false;
}
