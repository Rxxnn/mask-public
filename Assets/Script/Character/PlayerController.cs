using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private Vector3 cameraOffset = new Vector3(0, 1, -5);
    private PlayerCharacterMovement playerCharacter;
    private CameraFollow cameraFollow;

    private void Start()
    {
        // 获取PlayerCharacter组件
        playerCharacter = GetComponent<PlayerCharacterMovement>();
        if (playerCharacter == null)
        {
            Debug.LogError("PlayerCharacter component not found on the same GameObject!");
        }

        // 创建相机跟随脚本
        cameraFollow = CameraFollow.Create(transform, cameraOffset);
    }

    private void Update()
    {
        HandleInput();
    }

    private void HandleInput()
    {
        // 获取移动输入
        float moveInput = Input.GetAxisRaw("Horizontal");
        playerCharacter.SetMoveInput(moveInput);

        // 获取跳跃输入
        if (Input.GetButtonDown("Jump"))
        {
            playerCharacter.SetJumpInput(true);
        }
    }
}