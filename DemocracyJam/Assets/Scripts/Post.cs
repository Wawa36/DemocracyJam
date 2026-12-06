using UnityEngine;

public enum PostTag { His, Her, Neutral };

[CreateAssetMenu(fileName = "Post", menuName = "Scriptable Objects/Post")]
public class Post : ScriptableObject
{
	[SerializeField]
	public Texture2D[] m_images;

	[SerializeField]
	public PostTag tag;

	[SerializeField]
	public string m_likes;

	[SerializeField]
	public int m_allowedAfterPhase = 0;

	[SerializeField]
	public bool m_showLikes = true;

	public bool Liked
	{
		get => m_liked;
		set => m_liked = value;
	}

	[System.NonSerialized]
	bool m_liked = false;

	[System.NonSerialized]
	public float m_watchTime = 0;

	public void Clear()
	{
		m_liked = false;
		m_watchTime = 0;
	}
}
