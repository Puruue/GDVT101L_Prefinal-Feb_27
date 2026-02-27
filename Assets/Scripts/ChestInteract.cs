using UnityEngine;

public class Chest : MonoBehaviour
{
    public LevelLoader levelLoader;

    private bool playerNearby;
    private bool opened;

    void Update()
    {
        if (playerNearby && !opened && Input.GetKeyDown(KeyCode.E))
        {
            opened = true;

            // OPTIONAL: play chest animation here
            Animator anim = GetComponent<Animator>();
            if (anim != null)
            {
                anim.SetTrigger("Open");
            }

            // Trigger level completion
            levelLoader.CompleteLevel();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = false;
        }
    }
}
