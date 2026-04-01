using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
/// <summary>
/// Player Character
/// </summary>
public class Player : MonoBehaviour
{
	[Header("Prefab")]
	public PlayerBullet m_prefab_player_bullet;

	[Header("Parameter")]
	public float m_move_speed = 3;
    [Header("HP")]
    public int m_max_hp = 3;
    public int m_current_hp;

    [Header("HP UI")]
    public Image[] m_hp_image;

    [Header("SE")]
    public AudioSource m_audio_source;
    public AudioClip m_shoot_se;
    //------------------------------------------------------------------------------
    Vector3 m_face_dir = Vector3.up;

    [Header("Damage")]
    public float m_invincible_time = 1.0f;   
    public float m_flash_interval = 0.1f;    

    private bool m_is_invincible = false;
    private SpriteRenderer m_sprite_renderer;

    [Header("Bomb SE")]
    public AudioClip Bomb_SE_se;

    [Header("Bomb Cooldown")]
    public float m_bomb_cooldown = 5f;
    private float m_bomb_cooldown_timer = 0f;

     
    private void Awake()
    {
        m_sprite_renderer = GetComponentInChildren<SpriteRenderer>();
    }
    public void StartRunning()
	{
		m_current_hp = m_max_hp;
        UpdateHPUI();
        m_bomb_cooldown_timer = 0f;
        
        StartCoroutine(MainCoroutine());
	}
    private void Update()
    {
        UpdateBombCooldown();
    }
    //
    private IEnumerator MainCoroutine()
	{
		while (true)
		{
			// accelerated move
			float speed = m_move_speed;
            if (Input.GetKey(KeyCode.LeftShift))
            {
                speed = m_move_speed * 2f;
            }
            // faceing
            Vector3 move_dir = Vector3.zero;

            if (Input.GetKey(KeyCode.LeftArrow))
            {
                move_dir += Vector3.left;
            }
            if (Input.GetKey(KeyCode.RightArrow))
            {
                move_dir += Vector3.right;
            }
            if (Input.GetKey(KeyCode.UpArrow))
            {
                move_dir += Vector3.up;
            }
            if (Input.GetKey(KeyCode.DownArrow))
            {
                move_dir += Vector3.down;
            }

            if (move_dir != Vector3.zero)
            {
                move_dir = move_dir.normalized;
                transform.position += move_dir * speed * Time.deltaTime;

                //updatefacing
                m_face_dir = move_dir;
            }

            Vector3 GetInputDirection()
            {
                Vector3 dir = Vector3.zero;

                if (Input.GetKey(KeyCode.LeftArrow))
                {
                    dir += Vector3.left;
                }
                if (Input.GetKey(KeyCode.RightArrow))
                {
                    dir += Vector3.right;
                }
                if (Input.GetKey(KeyCode.UpArrow))
                {
                    dir += Vector3.up;
                }
                if (Input.GetKey(KeyCode.DownArrow))
                {
                    dir += Vector3.down;
                }

                if (dir != Vector3.zero)
                {
                    return dir.normalized;
                }

                return m_face_dir;
            }
            //shoot
            {
				if (Input.GetKeyDown(KeyCode.Z))
				{
                    Vector3 shoot_dir = GetInputDirection();

                    PlayerBullet bullet = Instantiate(
                        m_prefab_player_bullet,
                        transform.position,
                        Quaternion.identity
                    );
                    bullet.m_damage = 3;
                    bullet.m_move_dir = shoot_dir;
                    bullet.transform.up = shoot_dir;

                    if (m_audio_source != null && m_shoot_se != null)
                    {
                        m_audio_source.PlayOneShot(m_shoot_se);
                    }

                }
			}
			// scatter shoot
			if (Input.GetKeyDown(KeyCode.X))
            {
                Vector3 shoot_dir = GetInputDirection();

                for (int i = -2; i <= 2; i++)
                {
                    Vector3 dir = Quaternion.Euler(0, 0, i * 12f) * shoot_dir;

                    PlayerBullet bullet = Instantiate(
                        m_prefab_player_bullet,
                        transform.position,
                        Quaternion.identity
                    );
                    bullet.m_damage = 1;
                    bullet.m_move_dir = dir;
                    bullet.transform.up = dir;
                }

                if (m_audio_source != null && m_shoot_se != null)
                {
                    m_audio_source.PlayOneShot(m_shoot_se);
                }
            }
            if (Input.GetKeyDown(KeyCode.C))
            {
                if (CanUseBomb())
                {
                    if (BombEffect.Instance != null)
                    {
                        BombEffect.Instance.TriggerBomb();
                        m_audio_source.PlayOneShot(Bomb_SE_se);
                    }

                    m_bomb_cooldown_timer = m_bomb_cooldown;
                    
                }
            }

            yield return null;
		}
	}
    private void UpdateBombCooldown()
    {
        if (m_bomb_cooldown_timer > 0f)
        {
            m_bomb_cooldown_timer -= Time.deltaTime;

            if (m_bomb_cooldown_timer < 0f)
            {
                m_bomb_cooldown_timer = 0f;
            }

            
        }
    }
    public float GetBombCooldownRatio()
    {
        if (m_bomb_cooldown <= 0f)
            return 1f;

        float ratio = 1f - (m_bomb_cooldown_timer / m_bomb_cooldown);
        return Mathf.Clamp01(ratio);
    }

    private bool CanUseBomb()
    {
        return m_bomb_cooldown_timer <= 0f;
    }
  
    public void SetHPUI(Image[] hpStars)
    {
        m_hp_image = hpStars;
        UpdateHPUI();
    }
    void UpdateHPUI()
    {
        for (int i = 0; i < m_hp_image.Length; i++)
        {
            if (i < m_current_hp)
            {
                m_hp_image[i].gameObject.SetActive(true);
            }
            else
            {
                m_hp_image[i].gameObject.SetActive(false);
            }
        }
    }
    public void TakeDamage(int damage)
    {
        if (m_is_invincible)
        {
            return;
        }
        m_current_hp -= damage;

        Debug.Log("Player HP = " + m_current_hp);
        UpdateHPUI();

        if (m_current_hp <= 0)
        {
            m_current_hp = 0;

            if (StageLoop.Instance != null)
            {
                StageLoop.Instance.OnPlayerDead();
            }

            Destroy(gameObject);
            return;
        }
        StartCoroutine(DamageInvincibleCoroutine());
    }
    private IEnumerator DamageInvincibleCoroutine()
    {
        m_is_invincible = true;

        float timer = 0f;

        while (timer < m_invincible_time)
        {
            if (m_sprite_renderer != null)
            {
                Color c = m_sprite_renderer.color;
                c.a = 0.3f;
                m_sprite_renderer.color = c;
            }

            yield return new WaitForSeconds(m_flash_interval);

            if (m_sprite_renderer != null)
            {
                Color c = m_sprite_renderer.color;
                c.a = 1f;
                m_sprite_renderer.color = c;
            }

            yield return new WaitForSeconds(m_flash_interval);

            timer += m_flash_interval * 2f;
        }

        if (m_sprite_renderer != null)
        {
            Color c = m_sprite_renderer.color;
            c.a = 1f;
            m_sprite_renderer.color = c;
        }

        m_is_invincible = false;
    }
}
