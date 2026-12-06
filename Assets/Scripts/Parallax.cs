using UnityEngine;

public class Parallax : MonoBehaviour
{
    [SerializeField] private Transform targetCamera;

    [SerializeField, Range(-1, 1)]
    private float parallaxEffect = 0;

    [SerializeField]
    private float spriteLenght;

    [Header("Ajuste Vertical")]
    public bool followCameraY = false; 
    public float offsetY = 0f;

    private float initialPos;

    void Start()
    {
        initialPos = transform.position.x;
    }

    private void LateUpdate()
    {
        float parallaxDistance = targetCamera.position.x * parallaxEffect;

        float newY = followCameraY ? (targetCamera.position.y + offsetY) : transform.position.y;

        transform.position = new Vector3(initialPos + parallaxDistance, newY, transform.position.z);

        float TemporalDistance = targetCamera.position.x * (1 - parallaxEffect);

        if (TemporalDistance > initialPos + spriteLenght)
        {
            initialPos += spriteLenght;
        }
        else if (TemporalDistance < initialPos - spriteLenght)
        {
            initialPos -= spriteLenght;
        }
    }
}
