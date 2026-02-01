using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private PlayerCharacterMovement playerCharacter;
    private PlayerAudio playerAudio; // ✅ ADDED

    private void Start()
    {
        playerCharacter = GetComponent<PlayerCharacterMovement>();
        playerAudio = GetComponent<PlayerAudio>(); // ✅ ADDED

        if (playerCharacter == null)
        {
            Debug.LogError("PlayerCharacterMovement component not found on the same GameObject!");
        }

        if (playerAudio == null)
        {
            Debug.LogWarning("PlayerAudio not found on the same GameObject! (No sound will play)");
        }
    }

    private void Update()
    {
        HandleInput();
    }

    private void HandleInput()
    {
        // 获取移动输入
        float moveInput = Input.GetAxisRaw("Horizontal");
        if (playerCharacter != null)
        {
            playerCharacter.SetMoveInput(moveInput);
        }

        // 获取跳跃输入
        if (Input.GetButtonDown("Jump"))
        {
            if (playerCharacter != null)
            {
                playerCharacter.SetJumpInput(true); // 只传递输入
            }
        }

    }
}
