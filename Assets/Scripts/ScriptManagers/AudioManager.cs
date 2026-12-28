using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [SerializeField] AudioSource musicSource;
    [SerializeField] AudioSource SFXSource;

    public AudioClip background;
    public AudioClip background_Intro;
    public AudioClip background_Challenge;
    public AudioClip background_fail;
    public AudioClip background_Complete;
    public AudioClip click_confirm;
    public AudioClip click_cancel;
    public AudioClip click_quit;
    public AudioClip click;
}
