using UnityEngine;

public class PlayerSound : MonoBehaviour
{
    [SerializeField] private AudioClip attackSE;

    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void PlayAttackSE()
    {
        if (audioSource != null && attackSE != null)
        {
            audioSource.PlayOneShot(attackSE);
        }
    }
}
