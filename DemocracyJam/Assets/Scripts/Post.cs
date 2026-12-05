using UnityEngine;

public enum PostTag { His, Her, Neutral };
public enum Event { None, Podcast, HerStatement };

[CreateAssetMenu(fileName = "Post", menuName = "Scriptable Objects/Post")]
public class Post : ScriptableObject
{
	[SerializeField]
	public Texture2D[] m_images;

	[SerializeField]
	public PostTag tag;

	[SerializeField]
	public int m_likes;

	[SerializeField]
	public Event m_triggersEvent;

	[SerializeField]
	public Event m_happensAfterEvent;

	public bool Liked
	{
		get => m_liked;
		set => m_liked = value;
	}

	[System.NonSerialized]
	bool m_liked = false;
}
