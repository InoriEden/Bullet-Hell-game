using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Player Bullet
/// </summary>
public class PlayerBullet : MonoBehaviour
{
	[Header("Parameter")]
	public float m_move_speed = 12;
	public float m_life_time = 2;
    //
    public Vector3 m_move_dir = Vector3.up;
    public int m_damage = 1;
    void Update()
	{

        transform.position += m_move_dir * m_move_speed * Time.deltaTime;

        m_life_time -= Time.deltaTime;

        if (m_life_time <= 0)
            DeleteObject();
    }
    void Start()
    {
        Debug.Log("Bullet Spawn Pos = " + transform.position);
    }
    public void DeleteObject()
	{
		GameObject.Destroy(gameObject);
	}
    private void OnTriggerEnter2D(Collider2D collision)
    {
        Enemy enemy = collision.GetComponent<Enemy>();

        if (enemy != null)
        {
            enemy.TakeDamage(m_damage);
            DeleteObject();
        }
    }

}
