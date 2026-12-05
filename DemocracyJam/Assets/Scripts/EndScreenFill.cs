using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class EndScreenFill : MonoBehaviour
{
    [SerializeField]
    TMP_Text numberOfPostsInHerFavor;

    [SerializeField]
    TMP_Text numberOfPostsInHisFavor;

    [SerializeField]
    TMP_Text numberOfHerPosts;

    [SerializeField]
    TMP_Text numberOfHisPosts;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Setup()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    public void FillScreen(Dictionary<PostTag, int> numberOfPostsShown, Dictionary<PostTag, int> numberOfLikes)
    {
        numberOfPostsInHerFavor.text = numberOfPostsShown[PostTag.Her] + " posts in her favor";
        numberOfPostsInHisFavor.text = numberOfPostsShown[PostTag.His] + " posts in her favor";
        numberOfHerPosts.text = numberOfLikes[PostTag.His] + " of her posts";
        numberOfHisPosts.text = numberOfLikes[PostTag.His] + " of his posts";
    }

}
