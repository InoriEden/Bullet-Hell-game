using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    // Start is called before the first frame update
    
    public float m_move_speed = 6f;
    public float m_life_time = 5f;
    public int m_damage = 1;
    private Vector3 m_move_dir = Vector3.down;
    void Start()
    {
        Destroy(gameObject, m_life_time);
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += m_move_dir * m_move_speed * Time.deltaTime;

    }
    public void SetDirection(Vector3 dir)
    {
        m_move_dir = dir.normalized;
    }

    public void SetSpeed(float speed)
    {
        m_move_speed = speed;
    }
    public void DeleteObject()
    {
        Destroy(gameObject);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // on hit player
        Player player = collision.GetComponent<Player>();

        if (player != null)
        {
            player.TakeDamage(m_damage);
            DeleteObject();
            return;
        }

        //// onhit playerbullet
        //PlayerBullet playerBullet = collision.GetComponent<PlayerBullet>();

        //if (playerBullet != null)
        //{
        //    playerBullet.DeleteObject();
        //    DeleteObject();
        //    return;
        //}
    }
}
