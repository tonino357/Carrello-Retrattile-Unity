using UnityEngine;

public class CarrelloInteraction : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private Transform posizionePlayer;
    [SerializeField] private PlayerMovement playerMovement;

    private bool playerSulCarrello;

    private void OnMouseDown()
    {
        if (!Input.GetMouseButtonDown(0))
        {
            return;
        }

        if (playerSulCarrello || player == null)
        {
            return;
        }

        if (playerMovement == null)
        {
            playerMovement = player.GetComponent<PlayerMovement>();
        }

        Transform destinazione = posizionePlayer != null
            ? posizionePlayer
            : transform;

        CharacterController characterController =
            player.GetComponent<CharacterController>();

        if (characterController != null)
        {
            characterController.enabled = false;
        }

        player.SetPositionAndRotation(
            destinazione.position,
            destinazione.rotation);

        player.SetParent(transform);

        if (characterController != null)
        {
            characterController.enabled = true;
        }

        if (playerMovement != null)
        {
            playerMovement.enabled = false;
        }

        playerSulCarrello = true;
    }
}
