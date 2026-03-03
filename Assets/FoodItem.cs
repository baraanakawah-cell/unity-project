using UnityEngine;

public class FoodItem : MonoBehaviour
{
    public bool isHealthy = true;
    public int pointValue = 10;
    public float fallSpeed = 3f;

    void Update()
    {
        transform.Translate(Vector3.down * fallSpeed * Time.deltaTime);

        if (transform.position.y < -6f)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (isHealthy)
            {
                ScoreManager.instance.AddScore(pointValue);
            }
            else
            {
                ScoreManager.instance.AddScore(-pointValue);
            }
            Destroy(gameObject);
        }
    }
}