using UnityEngine;

public class car_movement : MonoBehaviour
{
    public float baseSpeed = 4f;
    private Score_manager scoreManager;

    void Start()
    {
        scoreManager = GameObject.Find("Canvas").GetComponent<Score_manager>();
    }

    void Update()
    {
        if (scoreManager != null)
        {
            float speed = baseSpeed + (scoreManager.currentLevel - 1) * 2f;
            transform.position -= new Vector3(0, speed * Time.deltaTime, 0);
        }
        else
        {
            transform.position -= new Vector3(0, baseSpeed * Time.deltaTime, 0);
        }

        if (transform.position.y <= -10f)
        {
            Destroy(gameObject);
        }
    }
}