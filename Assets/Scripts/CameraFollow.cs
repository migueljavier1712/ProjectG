using UnityEngine;
using UnityEngine.InputSystem;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float followSpeed;
    public Vector2 Offset;
    public float DinamicCamera;

    [Header("Límites de Cámara")]
    public bool useLimits = true;
    public float minX = -10f; 
    public float maxX = 25f;  
    public float minY = 0f;   
    public float maxY = 10f;  

    void Update()
    {
        if (target == null) return;

        Vector3 targetPos = new Vector3(
            target.transform.position.x + Offset.x,
            target.transform.position.y + Offset.y,
            -10);

        Vector3 mousePos = Camera.main.ScreenToViewportPoint(Mouse.current.position.ReadValue()) - new Vector3(0.5f, 0.5f, 0.5f);
        Vector3 DinamicPos = targetPos + mousePos * DinamicCamera;

        if (useLimits)
        {
            DinamicPos.x = Mathf.Clamp(DinamicPos.x, minX, maxX);
            DinamicPos.y = Mathf.Clamp(DinamicPos.y, minY, maxY);
        }

        transform.position = Vector3.Lerp(
            transform.position,
            DinamicPos,
            followSpeed * Time.deltaTime
        );
    }
}
