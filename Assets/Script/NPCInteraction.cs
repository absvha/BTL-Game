using UnityEngine;
using UnityEngine.InputSystem; // 1. Bắt buộc phải có dòng này để dùng hệ thống Input mới

public class NPCInteraction : MonoBehaviour
{
    public Dialogue dialogueData; 

    private bool isTalking = false;

    // Khi Player chạm vào NPC -> Tự động bật thoại luôn
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isTalking = true;
            DialogueManager.Instance.StartDialogue(dialogueData);
        }
    }

    // Khi Player đứng yên trong vùng NPC và muốn bấm nút đọc tiếp
    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && isTalking)
        {
            // 2. Thay thế Input cũ bằng chuẩn Input System mới:
            // Check nếu phím Space, phím F hoặc Chuột trái vừa được bấm xuống
            if (Keyboard.current.spaceKey.wasPressedThisFrame || 
                Keyboard.current.fKey.wasPressedThisFrame || 
                Pointer.current.press.wasPressedThisFrame)
            {
                DialogueManager.Instance.DisplayNextSentence();
            }
        }
    }

    // Khi Player đi ra xa -> Tự động tắt khung thoại
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isTalking = false;
            DialogueManager.Instance.dialoguePanel.SetActive(false); 
        }
    }
}