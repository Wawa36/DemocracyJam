using UnityEngine;

[CreateAssetMenu(fileName = "Post", menuName = "Scriptable Objects/Post")]
public class Post : ScriptableObject
{
	[SerializeField]
	public Texture2D[] m_images;

	public bool Liked
	{
		get => m_liked;
		set => m_liked = value;
	}
	bool m_liked = false;
}
