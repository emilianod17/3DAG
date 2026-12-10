using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class PlayerInteraction : MonoBehaviour
{
    public Camera playerCamera;
    public float interactionDistance = 3f;

    public GameObject interactionPrompt;
    public GameObject dialoguePanel;

    public TMP_Text npcNameText;
    public TMP_Text dialogueText;

    private NpcDialogue currentNPC;
    private bool dialogueActive = false;
    private int dialogueIndex = 0;

    void Start()
    {
        interactionPrompt.SetActive(false);
        dialoguePanel.SetActive(false);
    }

    void Update()
    {
        if (dialogueActive)
        {
            if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
            {
                NextDialogue();
            }

            return;
        }

        CheckInteraction();
    }

    void CheckInteraction()
    {
        RaycastHit hit;

        Ray ray = new Ray(
            playerCamera.transform.position,
            playerCamera.transform.forward
        );

        if (Physics.Raycast(ray, out hit, interactionDistance))
        {
            NpcDialogue npc =
                hit.collider.GetComponentInParent<NpcDialogue>();

            if (npc != null)
            {
                interactionPrompt.SetActive(true);

                if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
                {
                    StartDialogue(npc);
                }

                return;
            }
        }

        interactionPrompt.SetActive(false);
    }

    void StartDialogue(NpcDialogue npc)
    {
        if (npc.dialogueLines == null ||
            npc.dialogueLines.Length == 0)
        {
            return;
        }

        currentNPC = npc;
        dialogueActive = true;
        dialogueIndex = 0;

        currentNPC.SetTalking(true);

        interactionPrompt.SetActive(false);
        dialoguePanel.SetActive(true);

        npcNameText.text = currentNPC.npcName;
        dialogueText.text = currentNPC.dialogueLines[0];
    }

    void NextDialogue()
    {
        dialogueIndex++;

        if (dialogueIndex < currentNPC.dialogueLines.Length)
        {
            dialogueText.text =
                currentNPC.dialogueLines[dialogueIndex];
        }
        else
        {
            EndDialogue();
        }
    }

    void EndDialogue()
    {
        if (currentNPC != null)
        {
            currentNPC.SetTalking(false);
        }

        dialoguePanel.SetActive(false);
        dialogueActive = false;
        currentNPC = null;
    }
}
