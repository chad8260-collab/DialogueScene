using UnityEngine;
using System.Collections.Generic;
[CreateAssetMenu(fileName = "Dialoguedata", menuName = "Scriptable Objects/Dialoguedata")]
public class Dialoguedata : ScriptableObject
{
    [Header("캐릭터 정보")]
    public string characterName = " 캐릭터";
  
[Header("대화 내용")]
    [TextArea(3, 10)]
    public List<string> dialogueLines = new List<string>();
}
