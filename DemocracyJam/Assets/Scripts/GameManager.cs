using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class GameManager : MonoBehaviour
{
	[SerializeField]
	AlgorithmData m_algoData;

	[SerializeField]
	Post[] m_allPosts;
	List<Post> m_remainingPosts = new List<Post>();
	public List<Post> m_previousPosts = new List<Post>();
	public Algorithm m_algorithm;
	public InputTracker m_inputTracker;
	public Post CurrentPost
	{
		get => m_currentPost;
		set
		{
			m_currentPost = value;
		}
	}
	Post m_currentPost;

	[SerializeField]
	UI_Box m_box;

	[SerializeField]
	PLaySOunds sounds;
	bool didfirstNextPost;

    private void Start()
	{
		foreach (var post in m_allPosts)
		{
			post.Clear();
		}

		m_algoData.m_gameManager = this;
		m_algorithm = new Algorithm(m_algoData);
		m_inputTracker = new InputTracker(m_box);
		m_remainingPosts = m_allPosts.ToList();
		m_box.Initialize();
		m_algorithm.sounds = sounds;

    }

	public void Update()
	{
		m_inputTracker.Update();

		if (m_box.m_currentPost != null)
		{
			m_box.m_currentPost.m_watchTime += Time.deltaTime;
		}
	}

	public Post NextPost()
	{
		UpdateScoreFromWatchTime();

		if(!didfirstNextPost)
		{
			didfirstNextPost = true;
		}
		else
		{
            sounds.swipeSound.Stop();
            sounds.swipeSound.Play();
        }
			

        if (!PostIsLastPost(m_box.m_currentPost))
		{
			int index = GetIndexOfPreviousPost(m_box.m_currentPost);
			return m_previousPosts[index + 1];
		}

		var nextPost = m_algorithm.NextPost(m_remainingPosts);
		if (nextPost == null)
		{
			Debug.Log("No more posts available.");
			return null;
		}

		m_remainingPosts.Remove(nextPost);
		m_previousPosts.Add(nextPost);
		return nextPost;
	}

	public Post PreviousPost(Post currentPost)
	{
		UpdateScoreFromWatchTime();

        sounds.swipeSound.Stop();
        sounds.swipeSound.Play();

        int index = GetIndexOfPreviousPost(currentPost) - 1;

		if (m_previousPosts.Count == 0 || index < 0)
		{
			Debug.Log("No previous posts available.");
			return null;
		}

		return m_previousPosts[index];
	}

	bool PostIsLastPost(Post post)
	{
		if (m_previousPosts.Count == 0)
			return true;

		return m_previousPosts[m_previousPosts.Count - 1] == post;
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

	void UpdateScoreFromWatchTime()
	{
		if (m_box.m_currentPost != null)
		{
			Debug.Log(m_box.m_currentPost.m_watchTime + " this post was wathced");

			if (m_box.m_currentPost.m_watchTime < 3)
			{
				//do nothing
			}
			else if (m_box.m_currentPost.m_watchTime > 3 && m_box.m_currentPost.m_watchTime < 6)
			{
				m_algorithm.scores[m_box.m_currentPost.tag] += 1;
				Debug.Log("watchtime adding " + 1);
			}
			else if (m_box.m_currentPost.m_watchTime > 6)
			{
				m_algorithm.scores[m_box.m_currentPost.tag] += 3;
				Debug.Log("watchtime adding " + 3);
			}

			m_algorithm.totalWatchTime[m_box.m_currentPost.tag] += m_box.m_currentPost.m_watchTime;

            Debug.Log(m_algorithm.totalWatchTime[m_box.m_currentPost.tag] + "total time for him/her");

            m_box.m_currentPost.m_watchTime = 0;
		}
	}
}
