using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro; // CHỖ SỬA 1: Thêm thư viện TextMeshPro vào đây

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance; 

    public GameObject dialoguePanel;
    
    // CHỖ SỬA 2 & 3: Đổi kiểu dữ liệu từ "Text" thành "TextMeshProUGUI"
    public TextMeshProUGUI nameText;     
    public TextMeshProUGUI dialogueText; 

    private Queue<string> sentences; 
    private bool isTyping = false;
    private string currentSentence = "";
    public float typingSpeed = 0.03f; 

    private void Awake()
    {
        if (Instance == null) Instance = this;
        sentences = new Queue<string>();
    }

    public void StartDialogue(Dialogue dialogue)
    {
        dialoguePanel.SetActive(true);
        nameText.text = dialogue.npcName;

        sentences.Clear();

        foreach (string sentence in dialogue.sentences)
        {
            sentences.Enqueue(sentence);
        }

        DisplayNextSentence();
    }

    public void DisplayNextSentence()
    {
        if (isTyping)
        {
            StopAllCoroutines();
            dialogueText.text = currentSentence;
            isTyping = false;
            return;
        }

        if (sentences.Count == 0)
        {
            EndDialogue();
            return;
        }

        currentSentence = sentences.Dequeue();
        StartCoroutine(TypeSentence(currentSentence));
    }

    IEnumerator TypeSentence(string sentence)
    {
        dialogueText.text = "";
        isTyping = true;

        foreach (char letter in sentence.ToCharArray())
        {
            dialogueText.text += letter;
            yield return new WaitForSeconds(typingSpeed); 
        }

        isTyping = false;
    }

    void EndDialogue()
    {
        dialoguePanel.SetActive(false);
        Debug.Log("Kết thúc hướng dẫn! Người chơi có thể đi tiếp.");
    }
}