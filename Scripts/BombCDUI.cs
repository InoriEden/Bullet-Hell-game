using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;

public class BombCDUI : MonoBehaviour
{
    [Header("UI")]
    public Sprite[] m_cd_sprites;

    private Image m_cd_image;
    private Player m_player;

    private void Awake()
    {
        m_cd_image = GetComponent<Image>();
        if (m_cd_image != null)
        {
            m_cd_image.enabled = false;
        }
    }

    private void Update()
    {
        if (m_cd_image == null || m_cd_sprites == null || m_cd_sprites.Length == 0)
            return;

        if (m_player == null)
        {
            m_player = FindObjectOfType<Player>();

            if (m_player == null)
            {
                m_cd_image.enabled = false;
                return;
            }

            m_cd_image.enabled = true;
        }

        UpdateCDUI();
    }

    private void UpdateCDUI()
    {
        float ratio = m_player.GetBombCooldownRatio();

        int index = Mathf.FloorToInt(ratio * (m_cd_sprites.Length - 1));
        index = Mathf.Clamp(index, 0, m_cd_sprites.Length - 1);

        m_cd_image.sprite = m_cd_sprites[index];
    }
}

