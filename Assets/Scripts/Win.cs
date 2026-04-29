using UnityEngine;

public class WinZone : MonoBehaviour
{
    public RectTransform winText;   // drag the WinText or WinPanel here
    public Vector2 onScreenPosition = new Vector2(0, 0);   // where it should appear
    public Vector2 offScreenPosition = new Vector2(0, -2000); // starting position

    private void Start()
    {
        winText.anchoredPosition = offScreenPosition;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            winText.anchoredPosition = onScreenPosition;
            Time.timeScale = 0f;

        }
    }
}
