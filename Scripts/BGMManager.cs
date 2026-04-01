using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BGMManager : MonoBehaviour
{

    public AudioSource m_audio_source;

    [Header("BGM")]
    public AudioClip m_title_bgm;
    public AudioClip m_stage_bgm;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    // titlemusic
    public void PlayTitleBGM()
    {
        m_audio_source.clip = m_title_bgm;
        m_audio_source.loop = true;
        m_audio_source.volume = 0.3f;
        m_audio_source.Play();
    }

    // stagemusic
    public void PlayStageBGM()
    {
        m_audio_source.clip = m_stage_bgm;
        m_audio_source.loop = true;
        m_audio_source.volume = 1f;
        m_audio_source.Play();
    }
}
