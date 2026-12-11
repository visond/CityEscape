using UnityEngine;

public class Player_Movementt : MonoBehaviour
{
    public float Speed = 5f;
    public float RotationSpeed = 5f;
    public Score_manager scoreValue;
    private Game_controller gameController;

    void Start()
    {
        scoreValue = FindFirstObjectByType<Score_manager>();
        gameController = FindFirstObjectByType<Game_controller>();
    }

    void Update()
    {
        Movement();
        Clamp();
    }

    void Movement()
    {
        bool movingRight = false;
        bool movingLeft = false;

        // keyboard controls (for testing in editor)
        if (Input.GetKey(KeyCode.RightArrow)) movingRight = true;
        if (Input.GetKey(KeyCode.LeftArrow)) movingLeft = true;

        // touch controls (for android)
        if (Input.touchCount > 0)
        {
            foreach (Touch touch in Input.touches)
            {
                if (touch.phase == TouchPhase.Began ||
                    touch.phase == TouchPhase.Stationary ||
                    touch.phase == TouchPhase.Moved)
                {
                    if (touch.position.x > Screen.width / 2)
                        movingRight = true;
                    else
                        movingLeft = true;
                }
            }
        }

        if (movingRight)
        {
            transform.position += new Vector3(Speed * Time.deltaTime, 0, 0);
            transform.rotation = Quaternion.Lerp(transform.rotation,
                Quaternion.Euler(0, 0, -47), RotationSpeed * Time.deltaTime);
        }
        if (movingLeft)
        {
            transform.position += new Vector3(-Speed * Time.deltaTime, 0, 0);
            transform.rotation = Quaternion.Lerp(transform.rotation,
                Quaternion.Euler(0, 0, 47), RotationSpeed * Time.deltaTime);
        }
        if (!movingRight && !movingLeft)
        {
            transform.rotation = Quaternion.Lerp(transform.rotation,
                Quaternion.Euler(0, 0, 0), 10f * Time.deltaTime);
        }
    }

    void Clamp()
    {
        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x, -1.9f, 1.9f);
        transform.position = pos;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "cars")
        {
            // play crash sound
            if (AudioManager.instance != null)
                AudioManager.instance.PlayCrash();

            // save last score
            if (scoreValue != null)
                scoreValue.SaveLastScore();

            // trigger game over
            if (gameController != null)
                gameController.GameOver();
        }

        if (collision.gameObject.tag == "coin")
        {
            // play coin sound
            if (AudioManager.instance != null)
                AudioManager.instance.PlayCoin();

            // add score
            if (scoreValue != null)
                scoreValue.score = scoreValue.score + 5;

            Destroy(collision.gameObject);
        }
    }
}