using UnityEngine;
using System.Collections.Generic;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    public AudioSource musicSource;
    public AudioSource sfxSource;

    [System.Serializable]
    public class SfxItem { public string name; public AudioClip clip; }
    public List<SfxItem> sfxList = new List<SfxItem>();

    void Awake()
    {
        if (Instance != null && Instance != this) Destroy(gameObject);
        else Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void PlayMusic(AudioClip clip, bool loop = true)
    {
        if (musicSource == null) return;
        musicSource.clip = clip;
        musicSource.loop = loop;
        musicSource.Play();
    }

    public void PlaySfx(string name)
    {
        if (sfxSource == null) return;
        var item = sfxList.Find(x => x.name == name);
        if (item != null && item.clip != null)
        {
            sfxSource.PlayOneShot(item.clip);
        }
    }
}
