using UnityEngine;

public class Road_Movement : MonoBehaviour
{
    public float baseSpeed = 0.5f;
    private Material mat;
    private Score_manager scoreManager;

    void Start()
    {
        mat = GetComponent<Renderer>().material;
        scoreManager = GameObject.Find("Canvas").GetComponent<Score_manager>();
    }

    void Update()
    {
        float speed = baseSpeed + (scoreManager.currentLevel - 1) * 0.3f;
        mat.mainTextureOffset += new Vector2(0, speed) * Time.deltaTime;
    }
}