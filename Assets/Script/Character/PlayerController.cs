using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    // 删除 cameraOffset 变量
    // 删除 CameraFollow 引用

    private PlayerCharacterMovement playerCharacter;

    private void Start()
    {
        // 获取PlayerCharacter组件
        playerCharacter = GetComponent<PlayerCharacterMovement>();
        
        if (playerCharacter == null)
        {
            Debug.LogError("PlayerCharacter component not found on the same GameObject!");
        }

        // 删除 CameraFollow.Create 调用，现在交给 Cinemachine 接管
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
                playerCharacter.SetJumpInput(true);
            }
        }
    }
}