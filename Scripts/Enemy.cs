using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class Enemy : MonoBehaviour
{
	[Header("Parameter")]
	public float m_move_speed = 5;
	public float m_rotation_speed = 200;
	public float m_life_time = 5;
	public int m_score = 100;

    //------------------------------------------------------------------------------
    [Header("Move Range")]
    public float m_left_x = -8f;
    public float m_right_x = 8f;

    [Header("Shoot")]
    public EnemyBullet m_prefab_enemy_bullet;
    public float m_shoot_interval = 0.2f;

    private float m_move_dir = 1f;  
    private float m_shoot_timer = 0f;
    float m_change_dir_timer = 0f;

    public int m_max_hp = 100;
    public int m_current_hp;


    private int m_pattern_index = 0;

    [Header("Boss HP UI")]
    public RectTransform m_hp_fill_rect;
    public float m_hp_max_width = 1000f;

    [Header("HP Text")]
    public Text m_hp_text;
    public static bool isBombActive = false;

    [Header("Phase 2")]
    public Vector3 m_phase2_center_pos = new Vector3(0f, 0f, 0f);
    private bool m_has_entered_phase2 = false;
    private bool m_is_phase2 = false;

    public float m_phase2_move_time = 1.5f;     
    public float m_phase2_invincible_time = 5.0f; 


    private bool m_is_phase2_transition = false; 
    private bool m_is_invincible = false;        

    [Header("Windmill Shoot")]
    public float m_windmill_rotate_offset = 0f;
    public int m_windmill_leaf_count = 8;          
    public int m_windmill_bullet_per_leaf = 8;     
    public float m_windmill_leaf_spread = 28f;     
    public float m_windmill_bullet_speed = 4.5f;
    private void Start()
	{
		//StartCoroutine(MainCoroutine());
		m_move_dir = Random.value < 0.5f ? -1f : 1f;
        m_current_hp = m_max_hp;
        UpdateHPUI();
    }
    private void CheckPhase2()
    {
        if (m_has_entered_phase2 || m_is_phase2_transition)
        {
            return;
        }

        if (m_current_hp <= m_max_hp / 2)
        {
            m_has_entered_phase2 = true;
            StartCoroutine(Phase2TransitionCoroutine());
        }
    }
    private IEnumerator Phase2TransitionCoroutine()
    {
        m_is_phase2_transition = true;
        m_is_invincible = true;

        m_move_dir = 0f;

        Vector3 startPos = transform.position;
        Vector3 endPos = m_phase2_center_pos;

        float timer = 0f;

        while (timer < m_phase2_move_time)
        {
            timer += Time.deltaTime;
            float t = timer / m_phase2_move_time;
            t = 1f - Mathf.Pow(1f - t, 3f);

            transform.position = Vector3.Lerp(startPos, endPos, t);
            yield return null;
        }

        transform.position = endPos;

        
        m_is_phase2 = true;
        m_is_phase2_transition = false;
        m_shoot_timer = 0f;

        
        yield return new WaitForSeconds(m_phase2_invincible_time);

        m_is_invincible = false;
    }
    private void Update()
    {
        CheckPhase2();

        if (m_is_phase2_transition)
        {
            return;
        }

        if (!m_is_phase2)
        {
            MoveEnemy();

            m_change_dir_timer -= Time.deltaTime;

            if (m_change_dir_timer <= 0f)
            {
                m_move_dir = Random.value < 0.5f ? -1f : 1f;
                m_change_dir_timer = Random.Range(0.5f, 2f);
            }
        }

        ShootEnemy();
    }
    public void TakeDamage(int damage)
    {
        if (m_is_invincible)
        {
            return;
        }
        m_current_hp -= damage;

        if (m_current_hp < 0)
        {
            m_current_hp = 0;
        }

        UpdateHPUI();

        if (m_current_hp <= 0)
        {
            Destroy(gameObject);
            StageLoop.Instance.OnEnemyDead();
        }
    }
    void UpdateHPUI()
    {
        if (m_hp_fill_rect != null)
        {
            float ratio = (float)m_current_hp / m_max_hp;
            m_hp_fill_rect.sizeDelta =
                new Vector2(m_hp_max_width * ratio, m_hp_fill_rect.sizeDelta.y);
        }
        if (m_hp_text != null)
        {
            m_hp_text.text = m_current_hp + " / " + m_max_hp;
        }
    }
    private void MoveEnemy()
    {
        transform.position += new Vector3(m_move_dir, 0, 0) * m_move_speed * Time.deltaTime;

        // 到边缘就反向
        if (transform.position.x <= m_left_x)
        {
            transform.position = new Vector3(m_left_x, transform.position.y, transform.position.z);
            m_move_dir = 1f;
        }
        else if (transform.position.x >= m_right_x)
        {
            transform.position = new Vector3(m_right_x, transform.position.y, transform.position.z);
            m_move_dir = -1f;
        }
    }

    private void ShootEnemy()
    {
        if (isBombActive)
        {
            return;
        }
        m_shoot_timer += Time.deltaTime;

        if (m_shoot_timer >= m_shoot_interval)
        {
            m_shoot_timer = 0f;
            if (m_is_phase2)
            {
                FireWindmill();
                return;
            }
            if (m_pattern_index == 0)
            {
                FireSingleDown();
            }
            else if (m_pattern_index == 1)
            {
                FireFan();
            }
            else if (m_pattern_index == 2)
            {
                FireCircle();
            }

            m_pattern_index++;
            if (m_pattern_index > 2)
            {
                m_pattern_index = 0;
            }
        }
    }
    private void SpawnBullet(Vector3 pos, Vector3 dir, float speed)
    {
        if (m_prefab_enemy_bullet == null) return;

        EnemyBullet bullet = Instantiate(m_prefab_enemy_bullet, transform.parent);
        bullet.transform.position = pos;
        bullet.SetDirection(dir);
        bullet.SetSpeed(speed);

        
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        bullet.transform.rotation = Quaternion.Euler(0, 0, angle+90f);
    }
    private Vector3 AngleToDirection(float angleDeg)
    {
        float rad = angleDeg * Mathf.Deg2Rad;
        return new Vector3(Mathf.Cos(rad), Mathf.Sin(rad), 0f).normalized;
    }

    //shoottype1
    private void FireSingleDown()
    {
        Vector3 spawnPos = transform.position + new Vector3(0, -0.5f, 0);
        SpawnBullet(spawnPos, Vector3.down, 6f);
    }
    //shoottype2
    private void FireFan()
    {
        if (m_prefab_enemy_bullet == null) return;

        GameObject playerObj = GameObject.FindWithTag("Player");
        if (playerObj == null) return;

        Vector3 spawnPos = transform.position + new Vector3(0, -0.5f, 0);
        Vector3 aimDir = (playerObj.transform.position - spawnPos).normalized;
        float baseAngle = Mathf.Atan2(aimDir.y, aimDir.x) * Mathf.Rad2Deg;

        int bulletCount = 7;
        float totalSpread = 50f;

        for (int i = 0; i < bulletCount; i++)
        {
            float t = (bulletCount == 1) ? 0.5f : (float)i / (bulletCount - 1);
            float angle = baseAngle - totalSpread * 0.5f + totalSpread * t;
            Vector3 dir = AngleToDirection(angle);
            SpawnBullet(spawnPos, dir, 6f);
        }
    }
    //shoottype3
    private float m_circle_offset = 0f;
    private void FireCircle()
    {
        Vector3 spawnPos = transform.position;
        int bulletCount = 16;

        for (int i = 0; i < bulletCount; i++)
        {
            float angle = m_circle_offset + i * (360f / bulletCount);
            Vector3 dir = AngleToDirection(angle);
            SpawnBullet(spawnPos, dir, 3.5f);
        }

        m_circle_offset += 10f;
    }


    private void FireWindmill()
    {
        Vector3 spawnPos = transform.position;
        float leafAngleStep = 360f / m_windmill_leaf_count;

        for (int leaf = 0; leaf < m_windmill_leaf_count; leaf++)
        {
            float angle = m_windmill_rotate_offset + leaf * leafAngleStep;
            Vector3 dir = AngleToDirection(angle);
            SpawnBullet(spawnPos, dir, m_windmill_bullet_speed);
        }

        m_windmill_rotate_offset += 8f;
    }

    private void DeleteObject()
    {
        Destroy(gameObject);
    }


    //------------------------------------------------------------------------------

    private void OnCollisionEnter(Collision collision)
	{
		PlayerBullet player_bullet = collision.transform.GetComponent<PlayerBullet>();
		if (player_bullet)
		{
			DestroyByPlayer(player_bullet);
		}
	}

	void DestroyByPlayer(PlayerBullet a_player_bullet)          
	{
		//add score
		if (StageLoop.Instance)
		{
			StageLoop.Instance.AddScore(m_score);
		}

		//delete bullet
		if (a_player_bullet)
		{
			a_player_bullet.DeleteObject();
		}

		//delete self
		DeleteObject();
	}
}
