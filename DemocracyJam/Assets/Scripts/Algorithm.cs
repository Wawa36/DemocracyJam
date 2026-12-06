using System.Collections.Generic;
using UnityEngine;

public class Algorithm
{
    public PLaySOunds sounds;

    Dictionary<PostTag, int> phase = new Dictionary<PostTag, int>()
	{
		{ PostTag.Her, 0 },
		{ PostTag.His, 0 },
		{ PostTag.Neutral, 0 }
	};
	AlgorithmData m_data;
	public Dictionary<PostTag, float> scores = new Dictionary<PostTag, float>()
	{
		{ PostTag.Her, 1 },
		{ PostTag.His, 1 },
		{ PostTag.Neutral, 0 }
	};

	Dictionary<PostTag, int> numberOfPostsShown = new Dictionary<PostTag, int>()
	{
		{ PostTag.Her, 0 },
		{ PostTag.His, 0 },
		{ PostTag.Neutral, 0 }
	};

	Dictionary<PostTag, int> numberOfLikes = new Dictionary<PostTag, int>()
	{
		{ PostTag.Her, 0 },
		{ PostTag.His, 0 },
		{ PostTag.Neutral, 0 }
	};

	public Dictionary<PostTag, float> totalWatchTime = new Dictionary<PostTag, float>()
	{
		{ PostTag.Her, 0 },
		{ PostTag.His, 0 },
		{ PostTag.Neutral, 0 }
	};


	public Algorithm(AlgorithmData data)
	{
		m_data = data;
	}

	int likeValue = 3;

	public void Like(Post post)
	{
		scores[post.tag] += likeValue;
		numberOfLikes[post.tag] += 1;
	}

	public void Unlike(Post post)
	{
		scores[post.tag] -= likeValue;
		numberOfLikes[post.tag] -= 1;
	}

	void CheckForPhaseUpgrades(List<Post> availablePosts)
	{
		Dictionary<PostTag, int> remaining = new Dictionary<PostTag, int>()
		{
			{ PostTag.Her, 0 },
			{ PostTag.His, 0 },
			{ PostTag.Neutral, 0 }
		};

		foreach (var post in availablePosts)
		{
			if (CheckPhase(post.tag, post.m_allowedAfterPhase))
			{
				remaining[post.tag] += 1;
			}
		}

		foreach (var tag in remaining.Keys)
		{
			if (remaining[tag] == 0)
			{
				phase[tag] += 1;
			}
		}
	}

	bool CheckPhase(PostTag tag, int allowedAfterPhase)
	{
		return phase[tag] >= allowedAfterPhase;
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

		CheckForPhaseUpgrades(availablePosts);

		foreach (Post post in availablePosts)
		{
			if (post.tag == PostTag.Neutral && CheckPhase(PostTag.Neutral, post.m_allowedAfterPhase))
			{
				posts[PostTag.Her].Add(post);
				posts[PostTag.His].Add(post);
				continue;
			}

			if (CheckPhase(post.tag, post.m_allowedAfterPhase))
				posts[post.tag].Add(post);
		}

		//chances

		float herScore = scores.ContainsKey(PostTag.Her) ? scores[PostTag.Her] : 1;
		float hisScore = scores.ContainsKey(PostTag.His) ? scores[PostTag.His] : 1;
		float herPercentage = herScore / (herScore + hisScore);
		Debug.Log("herpercentage " + herPercentage);

		float randomValue = Random.Range(0f, 1f);

		if (randomValue < herPercentage)
		{
			Debug.Log("choose her");
			if (posts[PostTag.Her].Count != 0)
			{
				numberOfPostsShown[PostTag.Her] += 1;
				return posts[PostTag.Her][Random.Range(0, (posts[PostTag.Her].Count - 1))];
			}
			else if (!m_data.m_usedEnd)
			{
				m_data.m_usedEnd = true;
				m_data.endScreen.SetActive(true);
				m_data.questionScreen.SetActive(true);
				sounds.newMessage.Play();
                m_data.endScreen.GetComponent<EndScreenFill>().FillScreen(m_data.m_gameManager.m_previousPosts, totalWatchTime);
				return null;
			}
			else
			{
				Debug.Log("over");
				return null;
			}
		}
		else
		{
			Debug.Log("choose his");
			if (posts[PostTag.His].Count != 0)
			{
				numberOfPostsShown[PostTag.His] += 1;
				return posts[PostTag.His][Random.Range(0, (posts[PostTag.His].Count - 1))];
			}
			else if (!m_data.m_usedEnd)
			{
				m_data.m_usedEnd = true;
				m_data.endScreen.SetActive(true);
				m_data.questionScreen.SetActive(true);
                sounds.newMessage.Play();
                m_data.endScreen.GetComponent<EndScreenFill>().FillScreen(m_data.m_gameManager.m_previousPosts, totalWatchTime);
				return null;
			}
			else
			{
				Debug.Log("over");
				return null;
			}
		}
	}
}

[System.Serializable]
public class AlgorithmData
{
	[SerializeField]
	public GameManager m_gameManager;
	[SerializeField]
	public Post m_firstPost;

	[System.NonSerialized]
	public bool m_usedFirstPost = false;
	[System.NonSerialized]
	public bool m_usedEnd = false;

	public GameObject questionScreen;
	public GameObject endScreen;
	public GameObject creditsScreen;
}


