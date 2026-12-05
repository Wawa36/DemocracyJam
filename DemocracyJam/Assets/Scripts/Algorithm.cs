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
            Debug.Log("herscore "+herScore);
        }
        else
        {
            hisScore += likeValue;
            Debug.Log("hisscore " + hisScore);
        }
    }

	public void Unlike(Post post)
	{
        if (post.tag == PostTag.Her)
        {
            herScore -= likeValue;
            Debug.Log("herscore " + herScore);
        }
        else
        {
            hisScore -= likeValue;
            Debug.Log("hisscore " + hisScore);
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
        float herPercentage = (float)herScore / ((float)herScore + (float)hisScore);
        Debug.Log("herpercentage " + herPercentage);

        float randomValue = Random.value;
        Debug.Log("randomvalue " + randomValue);

        if (randomValue < herPercentage)
        {
            Debug.Log("choose her");
            if(herPosts.Count != 0)
            {
                return herPosts[0];
            }
            else
            {
                return m_data.m_lastPost;
            }
        }
        else
        {
            Debug.Log("choose his");
            if(herPosts.Count != 0)
            {
                return hisPosts[0];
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


