using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Sources")]
    public AudioSource musicSource;
    public AudioSource sfxSource;

    [Header("Music")]
    public AudioClip ambientLoop;

    [Header("SFX")]
    public AudioClip clickSound;
    public AudioClip brewSound;
    public AudioClip correctSound;
    public AudioClip wrongSound;
    public AudioClip coinSound;
    public AudioClip cupSound;
    public AudioClip trashSound;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        if (ambientLoop != null)
        {
            musicSource.clip = ambientLoop;
            musicSource.loop = true;
            musicSource.Play();
        }
    }

    public void PlayClick() => PlaySfx(clickSound, 0.8f);
    public void PlayBrew() => PlaySfx(brewSound, 1.4f);
    public void PlayCorrect() => PlaySfx(correctSound, 0.3f);
    public void PlayWrong() => PlaySfx(wrongSound, 1.1f);
    public void PlayCoin() => PlaySfx(coinSound, 0.6f);
    public void PlayCupPlace() => PlaySfx(cupSound, 1.0f);
    public void PlayTrash() => PlaySfx(trashSound, 1.0f);
    private void PlaySfx(AudioClip clip, float volume = 1f)
    {
        if (clip != null)
            sfxSource.PlayOneShot(clip, volume);
    }
}