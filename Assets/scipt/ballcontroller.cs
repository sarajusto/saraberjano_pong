
using UnityEngine;

public class ballcontroller : MonoBehaviour
{
    public float velocidad = 10f;
    public float velocidadincrease =1; 
    private Rigidbody2D _rb;
    public game_manager game_Manager;
    float _lastHorizontaalDirection = 1f;
    public float timeAlive = 0f;
    AudioSource _AudioSource;
    void Start()
    {
        _rb = this.gameObject.GetComponent<Rigidbody2D>();
        _AudioSource = GetComponent<AudioSource>();
        LaunchBall(0);
    }
    private void Update()
    {
        timeAlive += Time.deltaTime;
        if (timeAlive > 2f)
        {
            velocidadincrease += 0.25f;
            timeAlive = 0f;
           
        }

    }


    void FixedUpdate()
    {
        if (_rb.velocity.magnitude > velocidad)
        {
            _rb.velocity = _rb.velocity.normalized * velocidad;
        }
        if (Mathf.Abs(_rb.velocity.x) >= velocidad * 0.3f)
        {
            _lastHorizontaalDirection = Mathf.Sign(_rb.velocity.x);
        }
        else
        {
            float yDirection = Mathf.Sign(_rb.velocity.y);
            if (yDirection == 0f)
            {
                yDirection = 1f;
            }
            float minX = 0.3f;
            float y = Mathf.Sqrt(1f - minX * minX);
            _rb.velocity = new Vector2(_lastHorizontaalDirection * minX,
                yDirection * y) * velocidad;




        }

    }
    void LaunchBall(int dir)
    {
        this.transform.position = new Vector3(0, 0, 0);
        if (dir == 0)
        {
            _lastHorizontaalDirection = Random.value > 0.5f ? 1f : -1f;
        }
        else
        {
            _lastHorizontaalDirection = dir; 
        }
        float yVelocity = Random.Range(-0.7f, 0.7f);

        _rb.velocity = new Vector2(
            _lastHorizontaalDirection,
            yVelocity
        ).normalized * velocidad;




    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
       if (collision.gameObject.CompareTag("wall_r"))
       {
            Debug.Log("right wall hited");
            game_Manager.puntosjugador1++;
            LaunchBall(-1);
       }
       if (collision.gameObject.CompareTag("wall_l"))
       {
            Debug.Log("left wall hited");
            game_Manager.puntosjugador2++;
            LaunchBall(1);
       }
        Debug.Log("ball hit");
        _AudioSource.Play();
        _AudioSource. pitch = Random.Range (0.8f, 12f);
        game_Manager.UdeatePointsText();
    }
}