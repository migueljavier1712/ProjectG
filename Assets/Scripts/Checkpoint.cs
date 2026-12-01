using UnityEngine;

public class Checkpoint : MonoBehaviour, IInteractable
{
    private bool isActivated = false;

    public void Interact()
    {
        if (isActivated) return; 

        isActivated = true;

        PlayerPrefs.SetFloat("CheckpointX", transform.position.x);
        PlayerPrefs.SetFloat("CheckpointY", transform.position.y);
        PlayerPrefs.Save();

        GetComponent<SpriteRenderer>().color = Color.green;
        Debug.Log("¡Checkpoint guardado!");
    }
}
