using UnityEngine;
using UnityEngine.UI;

public class EagleWarrior : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public BoxCollider playArea;

    [Header("Game Settings")]
    [SerializeField] private int winCondition = 5;

    [Header("UI")]
    public Text countText;

    private Rigidbody rb;
    private Vector3 charHalfSize;
    private int count = 0;
    private bool isGameOver = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        // Disable gravity for top-down movement
        rb.useGravity = false;

        // Prevent tipping
        rb.constraints = RigidbodyConstraints.FreezeRotation;

        // Get size for boundary clamp
        Collider col = GetComponent<Collider>();
        if (col != null)
            charHalfSize = col.bounds.extents;

        UpdateText();
    }

    private void FixedUpdate()
    {
        if (isGameOver) return;

        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");

        Vector3 movement = new Vector3(x, 0f, z).normalized * moveSpeed;
        rb.velocity = movement;
    }

    private void LateUpdate()
    {
        if (playArea != null && !isGameOver)
        {
            Bounds b = playArea.bounds;
            Vector3 pos = transform.position;

            pos.x = Mathf.Clamp(pos.x, b.min.x + charHalfSize.x, b.max.x - charHalfSize.x);
            pos.z = Mathf.Clamp(pos.z, b.min.z + charHalfSize.z, b.max.z - charHalfSize.z);

            transform.position = pos;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isGameOver) return;

        if (other.CompareTag("Missile"))
        {
            EndGame("You Lose!");
        }
        else if (other.CompareTag("Collectible"))
        {
            Destroy(other.gameObject);
            count++;

            UpdateText();

            if (count >= winCondition)
            {
                EndGame("You Win!");
            }
        }
    }

    private void UpdateText()
    {
        if (countText != null)
        {
            countText.text = "Count: " + count;
        }
    }

    private void EndGame(string message)
    {
        isGameOver = true;

        rb.velocity = Vector3.zero;

        if (countText != null)
        {
            countText.text = message;
        }
    }
}