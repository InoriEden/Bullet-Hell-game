using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Stage main loop
/// </summary>
public class StageLoop : MonoBehaviour
{
	#region static 
	static public StageLoop Instance { get; private set; }
	#endregion

	//
	public TitleLoop m_title_loop;

	[Header("Layout")]
	public Transform m_stage_transform;
	public Text m_stage_score_text;

	[Header("Prefab")]
	public Player m_prefab_player;

    [Header("Enemy List")]
    public EnemyData[] m_enemy_list;

    bool m_is_game_over = false;
    bool m_is_returning = false;
	Coroutine m_stage_coroutine = null;
	public Text m_stage_message_text;
    //
    int m_game_score = 0;
    [Header("HP UI")]
    public Image[] m_hp_images;


    [System.Serializable]
    public class EnemyData
    {
        public EnemySpawner enemyPrefab; 
        public Vector3 spawnPosition;      
    }
    int m_current_enemy_index = 0;
    //------------------------------------------------------------------------------

    #region loop
    public void StartStageLoop()
	{
        if (m_stage_coroutine != null) return;
        m_stage_coroutine = StartCoroutine(StageCoroutine());
    }

	/// <summary>
	/// stage loop
	/// </summary>
	private IEnumerator StageCoroutine()
	{
		Debug.Log("Start StageCoroutine");

		SetupStage();

		while (true)
		{
			if (m_is_game_over)
            {
                if (!m_is_returning && Input.GetKeyDown(KeyCode.Space))
                {
                    ReturnToTitle();
                    yield break;
                }

                yield return null;
                continue;
            }
            if (!m_is_returning && Input.GetKeyDown(KeyCode.Escape))
            {
                ReturnToTitle();
                yield break;
            }
   //         if (Input.GetKeyDown(KeyCode.Escape))
			//{
			//	//exit stage
			//	CleanupStage();
			//	m_title_loop.StartTitleLoop();
			//	yield break;
			//}
			yield return null;
		}
	}
    #endregion

    void ReturnToTitle()
    {
        if (m_is_returning) return;

        m_is_returning = true;
        CleanupStage();
        m_title_loop.StartTitleLoop();
    }
    void SetupStage()
	{
		Instance = this;
        m_is_game_over = false;
        m_is_returning = false;
        m_game_score = 0;
        m_current_enemy_index = 0;
        RefreshScore();
        if (m_stage_message_text != null)
        {
            m_stage_message_text.text = "";
            m_stage_message_text.gameObject.SetActive(false);
        }
        //create player
        {
			Player player = Instantiate(m_prefab_player, m_stage_transform);
			if (player)
			{
				player.transform.position = new Vector3(0, -4, 0);
				player.SetHPUI(m_hp_images);
				player.StartRunning();
			}
		}

		//create enemy spawner
		{
			{
                SpawnNextEnemy();
            }
		}
	}
    void SpawnNextEnemy()
    {
        if (m_is_game_over || m_is_returning) return;

        //gamesuccess
        if (m_current_enemy_index >= m_enemy_list.Length)
        {

            if (m_stage_message_text != null)
            {
                m_stage_message_text.gameObject.SetActive(true);
                m_stage_message_text.text = "STAGE CLEAR\nPress Space Key";
            }

            m_is_game_over = true;
            return;
        }

        EnemyData data = m_enemy_list[m_current_enemy_index];

        EnemySpawner enemy = Instantiate(data.enemyPrefab, m_stage_transform);
        if (enemy)
        {
            enemy.transform.position = data.spawnPosition;
            enemy.StartRunning();
        }
    }
    public void OnEnemyDead()
    {
        if (m_is_game_over || m_is_returning) return;

        m_current_enemy_index++;
        SpawnNextEnemy();
    }
    void CleanupStage()
	{
        //delete all object in Stage
        for (int n = m_stage_transform.childCount - 1; n >= 0; --n)
        {
            Transform temp = m_stage_transform.GetChild(n);
            Destroy(temp.gameObject);
        }

        Instance = null;
        m_stage_coroutine = null;
    }

	//------------------------------------------------------------------------------

	public void AddScore(int a_value)
	{
		m_game_score += a_value;
		RefreshScore();
	}

	void RefreshScore()
	{
		if (m_stage_score_text)
		{
			m_stage_score_text.text = $"Score {m_game_score:00000}";
		}
	}
    public void OnPlayerDead()
    {
        if (m_is_game_over) return;

        m_is_game_over = true;

        Debug.Log("GAME OVER");
        if (m_stage_message_text != null)
        {
            m_stage_message_text.gameObject.SetActive(true);
            m_stage_message_text.text = "";
        }
    }
}
