using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class SlotAudio : MonoBehaviour
{
    [SerializeField] private AudioClip spin, stop, win;

    public void PlaySpin() => Play(spin);
    public void PlayStop() => Play(stop);
    public void PlayWin() => Play(win);

    private void Play(AudioClip clip) => GetComponent<AudioSource>().PlayOneShot(clip);
}
