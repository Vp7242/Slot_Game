using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class SlotAudio : MonoBehaviour
{
    [SerializeField] private AudioClip spin, reelStop, win, lose;
    private AudioSource source;

    private void Awake() => source = GetComponent<AudioSource>();

    public void PlaySpin() => Play(spin);
    public void PlayStop() => Play(reelStop);
    public void PlayResult(bool won) => Play(won ? win : lose);

    private void Play(AudioClip clip)
    {
        if (clip != null) source.PlayOneShot(clip);
    }
}