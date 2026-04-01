using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NewBehaviourScript : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();

        float worldHeight = Camera.main.orthographicSize * 2;
        float worldWidth = worldHeight * Screen.width / Screen.height;

        Vector3 scale = transform.localScale;

        scale.x = worldWidth / sr.bounds.size.x;
        scale.y = worldHeight / sr.bounds.size.y;

        transform.localScale = scale;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
