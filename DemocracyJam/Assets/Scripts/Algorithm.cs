using System.Collections.Generic;
using UnityEngine;

public class Algorithm
{
	AlgorithmData m_data;
	Dictionary<PostTag, float> scores = new Dictionary<PostTag, float>();
	Dictionary<PostTag, int> numberOfPostsShown = new Dictionary<PostTag, int>();
	Dictionary<PostTag, int> numberOfLikes = new Dictionary<PostTag, int>();
	public Algorithm(AlgorithmData data)
	{
		m_data = data;
		scores.Add(PostTag.Her, 1);
		scores.Add(PostTag.His, 1);
		scores.Add(PostTag.Neutral, 0);
        numberOfPostsShown.Add(PostTag.Her, 0);
        numberOfPostsShown.Add(PostTag.His, 0);
        numberOfPostsShown.Add(PostTag.Neutral, 0);
        numberOfLikes.Add(PostTag.Her, 0);
        numberOfLikes.Add(PostTag.His, 0);
        numberOfLikes.Add(PostTag.Neutral, 0);
    }

	int likeValue = 5;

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
			else if(!m_data.m_usedEnd)
			{
                m_data.m_usedEnd = true;
                m_data.endScreen.SetActive(true);
                m_data.questionScreen.SetActive(true);
                m_data.endScreen.GetComponent<EndScreenFill>().FillScreen(numberOfPostsShown, numberOfLikes);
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
                m_data.endScreen.GetComponent<EndScreenFill>().FillScreen(numberOfPostsShown, numberOfLikes);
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
	public Post m_firstPost;

	[System.NonSerialized]
	public bool m_usedFirstPost = false;
	public bool m_usedEnd = false;

	public GameObject questionScreen;
	public GameObject endScreen;
}


