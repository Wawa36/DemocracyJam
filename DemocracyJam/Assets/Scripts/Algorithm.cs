using System.Collections.Generic;
using UnityEngine;

public class Algorithm
{
	AlgorithmData m_data;
	Dictionary<PostTag, float> scores = new Dictionary<PostTag, float>();
	public Algorithm(AlgorithmData data)
	{
		m_data = data;
	}

	int likeValue = 5;

	public void Like(Post post)
	{
		if (!scores.ContainsKey(post.tag))
			scores.Add(post.tag, 0);

		scores[post.tag] += likeValue;
	}

	public void Unlike(Post post)
	{
		if (!scores.ContainsKey(post.tag))
			scores.Add(post.tag, 0);

		scores[post.tag] -= likeValue;
	}

	public Post NextPost(List<Post> availablePosts)
	{
		if (!m_data.m_usedFirstPost)
		{
			m_data.m_usedFirstPost = true;
			return m_data.m_firstPost;
		}

		Dictionary<PostTag, List<Post>> posts = new Dictionary<PostTag, List<Post>>();
		posts.Add(PostTag.Her, new List<Post>());
		posts.Add(PostTag.His, new List<Post>());

		foreach (Post post in availablePosts)
		{
			if (post.tag == PostTag.Neutral)
			{
				posts[PostTag.Her].Add(post);
				posts[PostTag.His].Add(post);
				continue;
			}

			posts[post.tag].Add(post);
		}

		//chances

		float herScore = scores.ContainsKey(PostTag.Her) ? scores[PostTag.Her] : 0;
		float hisScore = scores.ContainsKey(PostTag.His) ? scores[PostTag.His] : 0;
		float herPercentage = herScore / (herScore + hisScore);
		Debug.Log("herpercentage " + herPercentage);

		float randomValue = Random.Range(0f, 1f);

		if (randomValue < herPercentage)
		{
			Debug.Log("choose her");
			if (posts[PostTag.Her].Count != 0)
			{
				return posts[PostTag.Her][Random.Range(0, (posts[PostTag.Her].Count - 1))];
			}
			else
			{
				return m_data.m_lastPost;
			}
		}
		else
		{
			Debug.Log("choose his");
			if (posts[PostTag.His].Count != 0)
			{
				return posts[PostTag.His][Random.Range(0, (posts[PostTag.His].Count - 1))];
			}
			else
			{
				return m_data.m_lastPost;
			}
		}
	}
}

[System.Serializable]
public class AlgorithmData
{
	[SerializeField]
	public Post m_firstPost;
	public Post m_lastPost;
	[System.NonSerialized]
	public bool m_usedFirstPost = false;
}


