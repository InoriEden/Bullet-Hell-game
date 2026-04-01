using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Title Screen Loop
/// </summary>
public class TitleLoop : MonoBehaviour
{
	public StageLoop m_stage_loop;

	[Header("Layout")]
	public Transform m_ui_title;
    Coroutine m_title_coroutine = null;
	public BGMManager m_bgm_manager;
	//------------------------------------------------------------------------------

	private void Start()
	{
		//default start
		StartTitleLoop();
        m_bgm_manager.PlayTitleBGM();
		

	}

    //
    #region loop
    public void StartTitleLoop()
	{
        if (m_title_coroutine != null) return;
        m_title_coroutine = StartCoroutine(TitleCoroutine());
    }

	/// <summary>
	/// Title loop
	/// </summary>
	private IEnumerator TitleCoroutine()
	{
		Debug.Log($"Start TitleCoroutine");

		SetupTitle();

		//waiting game start
		while (true)
		{
			if (Input.GetKeyDown(KeyCode.Space))
			{
				CleanupTitle();
				m_title_coroutine = null;
				//Start StageLoop
				m_bgm_manager.PlayStageBGM();
				m_stage_loop.StartStageLoop();
				
				yield break;
			}
			yield return null;
		}
	}
	#endregion

	//
	void SetupTitle()
	{
		m_ui_title.gameObject.SetActive(true);
	}

	void CleanupTitle()
	{
		m_ui_title.gameObject.SetActive(false);
	}
}
