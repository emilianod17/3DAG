using UnityEngine;

public class NpcDialogue : MonoBehaviour
{
    public string npcName;

    [TextArea(2, 5)]
    public string[] dialogueLines;

    public Animator animator;

    public void SetTalking(bool talking)
    {
        if (animator != null)
        {
            animator.SetBool("IsTalking", talking);
        }
    }
}