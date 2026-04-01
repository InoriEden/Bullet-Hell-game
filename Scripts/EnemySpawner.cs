using System.Collections;
using System.Collections.Generic;
using UnityEngine;


/// <summary>
/// Enemy SpawnPoint
/// </summary>
public class EnemySpawner : MonoBehaviour
{
	[Header("Prefab")]
	public Enemy m_prefab_enemy;



	//------------------------------------------------------------------------------

	public void StartRunning()
	{
		StartCoroutine(MainCoroutine());
	}

	private IEnumerator MainCoroutine()
	{
       
            //spawn enemy
            //if (m_prefab_enemy)
            //{
            //    Enemy enemy = Instantiate(m_prefab_enemy, transform.parent);
            //    float randomX = Random.Range(-8f, 8f);
            //    float randomY = Random.Range(3f, 5f);
            //    enemy.transform.position = new Vector3(randomX, randomY, 0);
            //}
			yield break;



	}

	//------------------------------------------------------------------------------

	private void OnDrawGizmos()
	{
		Gizmos.color = Color.red;
		Gizmos.DrawWireSphere(transform.position, 1.0f);
	}
}
