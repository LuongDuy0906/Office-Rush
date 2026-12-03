using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(PlayerSwipe))]
public class PlayerCollision : MonoBehaviour
{
    public static event Action GameOver;
    private readonly HashSet<Collider> groundContacts = new HashSet<Collider>();
    private PlayerSwipe playerSwipe;
    private Rigidbody body;
    private GameManager gameManager;
    private AudioManager audioManager;
    private ObjectPooler pooler;
    private Animator animator;

    private void Awake()
    {
        playerSwipe = GetComponent<PlayerSwipe>();
        body = GetComponent<Rigidbody>();
        gameManager = FindAnyObjectByType<GameManager>();
        audioManager = FindAnyObjectByType<AudioManager>();
        animator = GetComponentInChildren<Animator>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        UpdateGroundContact(collision);

        if (collision.gameObject.CompareTag("Obstacle"))
        {
            animator.SetBool("isContact", true);
            audioManager.PlayGameOverSfx();
            GameOver?.Invoke();
        }
    }

    private void OnCollisionStay(Collision collision) => UpdateGroundContact(collision);

    private void OnCollisionExit(Collision collision)
    {
        if (groundContacts.Remove(collision.collider))
            playerSwipe.SetGrounded(groundContacts.Count > 0);
    }

    void OnTriggerEnter(Collider collider)
    {
        if (collider.TryGetComponent<CoinSpin>(out var coin))
        {
            audioManager.PlayEarnedCoinSfx();
            gameManager.UpdateCoin(1);
            pooler = coin.GetComponentInParent<ObjectPooler>();
            pooler.RestorePool(coin.gameObject);
        }
    }

    private void UpdateGroundContact(Collision collision)
    {
        if (!collision.gameObject.CompareTag("Ground")) return;
        if (body.linearVelocity.y <= 0.1f)
        {
            for (int i = 0; i < collision.contactCount; i++)
            {
                if (collision.GetContact(i).normal.y <= 0.5f) continue;

                groundContacts.Add(collision.collider);
                playerSwipe.SetGrounded(true);
                return;
            }
        }

        if (groundContacts.Remove(collision.collider))
            playerSwipe.SetGrounded(groundContacts.Count > 0);
    }
}
