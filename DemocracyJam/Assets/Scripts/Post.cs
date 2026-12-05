using UnityEngine;

[CreateAssetMenu(fileName = "Post", menuName = "Scriptable Objects/Post")]
public class Post : ScriptableObject
{
	[SerializeField]
	public Texture2D[] m_images;
}
