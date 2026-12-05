using UnityEngine;

public enum PostTag { His, Her };

[CreateAssetMenu(fileName = "Post", menuName = "Scriptable Objects/Post")]
public class Post : ScriptableObject
{
    [SerializeField]
    public Texture2D[] m_images;

    [SerializeField]
    public PostTag tag;

    public bool Liked
    {
        get => m_liked;
        set => m_liked = value;
    }

    [System.NonSerialized]
    bool m_liked = false;
}
