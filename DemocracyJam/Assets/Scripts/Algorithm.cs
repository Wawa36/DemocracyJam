using System.Collections.Generic;
using UnityEngine;

public class Algorithm
{
	AlgorithmData m_data;

	public Algorithm(AlgorithmData data)
	{
		m_data = data;
	}

    public int herScore = 1;
    public int hisScore = 1;

    int likeValue = 5;

    public void Like(Post post)
	{
        if (post.tag == PostTag.Her)
        {
            herScore += likeValue;
            Debug.Log(herScore);
        }
        else
        {
            hisScore += likeValue;
        }
    }

	public void Unlike(Post post)
	{
        if (post.tag == PostTag.Her)
        {
            herScore -= likeValue;
        }
        else
        {
            hisScore -= likeValue;
        }
    }

	public Post NextPost(List<Post> availablePosts)
	{
        if (!m_data.m_usedFirstPost)
        {
            m_data.m_usedFirstPost = true;
            return m_data.m_firstPost;
        }

        List<Post> herPosts = new List<Post>();
        List<Post> hisPosts = new List<Post>();

        foreach (Post post in availablePosts)
        {
            if (post.tag == PostTag.Her)
            {
                herPosts.Add(post);
            }
            else
            {
                hisPosts.Add(post);
            }
        }

        //chances
        float herPercentage = herScore / (herScore + hisScore);

        if (Random.value < herPercentage)
        {
            return herPosts[0]; //todo check if still there
        }
        else
        {
            return hisPosts[0];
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
}


