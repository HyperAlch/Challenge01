using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] Rigidbody2D rigidbody2D;
    const float SPEED = 0.3f;
    float _timer;

    void Update()
    {
        if (rigidbody2D == null)
            throw new System.Exception("rigidbody2D is null");

        if (rigidbody2D.position.x >= 9f)
        {
            Debug.Log($"Player moved from (-9, 0) to (9, 0) in {_timer} seconds");
            QuitGame();
        }
        else
        {
            Vector2 forwardStep = new Vector2(1f, 0f) * SPEED;
            rigidbody2D.MovePosition(rigidbody2D.position + forwardStep);

            _timer += Time.deltaTime;
        }
    }

    static void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
    }
}