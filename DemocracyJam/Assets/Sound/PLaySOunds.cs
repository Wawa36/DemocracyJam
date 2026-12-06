using UnityEngine;

public class PLaySOunds : MonoBehaviour
{
    [SerializeField] public AudioSource likeSound;
    [SerializeField] public AudioSource swipeSound;
    [SerializeField] public AudioSource newMessage;
    [SerializeField] public AudioSource buttonWhoRuined;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void PlayLikeSOund()
    {
        likeSound.Play();
    }
    public void PLayWhoRuinedButtonSOund()
    {
        buttonWhoRuined.Play();
    }
}
