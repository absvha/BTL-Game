using UnityEngine;

[System.Serializable]
public class Dialogue
{
    public string npcName; // Tên NPC
    [TextArea(3, 10)]
    public string[] sentences; // Danh sách các câu thoại hướng dẫn
}