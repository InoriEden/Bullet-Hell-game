using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;

public class BombEffect : MonoBehaviour
{
    public static BombEffect Instance;

    [Header("UI")]
    public RectTransform m_awakening_rect;

    public Image m_flash_image;
    [Header("Effect")]
    public GameObject m_clear_effect_prefab;

    [Header("Time")]
    public float m_image_slide_time = 0.65f;     
    public float m_image_stay_time = 0.8f;       
    public float m_flash_time = 0.5f;           
    public float m_bomb_duration = 3.0f;

    [Header("Position")]
    public Vector2 m_image_start_pos = new Vector2(-1200f, 0f);
    public Vector2 m_image_end_pos = new Vector2(0f, 0f);

    [Header("Time")]
    public float m_image_show_time = 1.0f;    
    public float m_clear_time = 3.0f;         

    private bool m_is_bomb_active = false;

    private void Awake()
    {
        Instance = this;

        if (m_awakening_rect != null)
        {
            m_awakening_rect.anchoredPosition = m_image_start_pos;
            m_awakening_rect.gameObject.SetActive(false);
        }
        if (m_flash_image != null)
        {
            Color c = m_flash_image.color;
            c.a = 0f;
            m_flash_image.color = c;
        }
    }

    public void TriggerBomb()
    {
        if (m_is_bomb_active)
            return;

        StartCoroutine(BombCoroutine());
    }

    private IEnumerator BombCoroutine()
    {
        m_is_bomb_active = true;
        Enemy.isBombActive = true;

       
        yield return StartCoroutine(FlashCoroutine());

       
        ClearAllEnemyBullets();

       
        yield return StartCoroutine(SlideInImageCoroutine());

       
        yield return new WaitForSeconds(m_image_stay_time);

        
        yield return StartCoroutine(SlideOutImageCoroutine());

        
        float remainTime = m_bomb_duration - (m_flash_time + m_image_slide_time * 2f + m_image_stay_time);
        if (remainTime > 0f)
        {
            yield return new WaitForSeconds(remainTime);
        }

        Enemy.isBombActive = false;
        m_is_bomb_active = false;
    }
    private IEnumerator FlashCoroutine()
    {
        if (m_flash_image == null)
            yield break;

        Color c = m_flash_image.color;

       
        float t = 0f;
        while (t < m_flash_time * 0.5f)
        {
            t += Time.deltaTime;
            float a = Mathf.Lerp(0f, 0.85f, t / (m_flash_time * 0.5f));
            c.a = a;
            m_flash_image.color = c;
            yield return null;
        }

        
        t = 0f;
        while (t < m_flash_time * 0.5f)
        {
            t += Time.deltaTime;
            float a = Mathf.Lerp(0.85f, 0f, t / (m_flash_time * 0.5f));
            c.a = a;
            m_flash_image.color = c;
            yield return null;
        }

        c.a = 0f;
        m_flash_image.color = c;
    }
    private IEnumerator SlideInImageCoroutine()
    {
        if (m_awakening_rect == null)
            yield break;

        m_awakening_rect.gameObject.SetActive(true);
        m_awakening_rect.anchoredPosition = m_image_start_pos;

        float t = 0f;
        while (t < m_image_slide_time)
        {
            t += Time.deltaTime;
            float lerp = t / m_image_slide_time;
            lerp = 1f - Mathf.Pow(1f - lerp, 3f); // ease out

            m_awakening_rect.anchoredPosition =
                Vector2.Lerp(m_image_start_pos, m_image_end_pos, lerp);

            yield return null;
        }

        m_awakening_rect.anchoredPosition = m_image_end_pos;
    }

    private IEnumerator SlideOutImageCoroutine()
    {
        if (m_awakening_rect == null)
            yield break;

        Vector2 outPos = new Vector2(1200f, m_image_end_pos.y);

        float t = 0f;
        Vector2 startPos = m_awakening_rect.anchoredPosition;

        while (t < m_image_slide_time)
        {
            t += Time.deltaTime;
            float lerp = t / m_image_slide_time;
            lerp = lerp * lerp; // ease in

            m_awakening_rect.anchoredPosition =
                Vector2.Lerp(startPos, outPos, lerp);

            yield return null;
        }

        m_awakening_rect.anchoredPosition = outPos;
        m_awakening_rect.gameObject.SetActive(false);
        m_awakening_rect.anchoredPosition = m_image_start_pos;
    }
    private void ClearAllEnemyBullets()
    {
        GameObject[] bullets = GameObject.FindGameObjectsWithTag("EnemyBullet");

        foreach (GameObject bullet in bullets)
        {
            if (m_clear_effect_prefab != null)
            {
                Instantiate(
                    m_clear_effect_prefab,
                    bullet.transform.position,
                    Quaternion.identity
                );
            }

            Destroy(bullet);
        }
    }

    public bool IsBombActive()
    {
        return m_is_bomb_active;
    }
}
