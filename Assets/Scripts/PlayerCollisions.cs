using UnityEngine;
using System.Collections;

public class PlayerCollisions : MonoBehaviour
{
    // Door animator
    [SerializeField] private GameObject door; // An open slot in the inspector to drag the hinge object into

    private Animator doorAnimator;

    // Door timer
    [Header("Door timer")]
    private bool startDoorTimer = false;
    private float doorTimer = 0.0f;
    [SerializeField] private float doorOpenTime = 3.0f;

    // Door sounds
    [SerializeField] private AudioClip doorOpenSound;
    [SerializeField] private AudioClip doorShutSound;
    private new AudioSource audio; //Will hold the AudioSource Component

    private bool doorIsOpen = false; // To determine current state of door

    // Battery Sound
    [SerializeField] private AudioClip pickupCollectSound;

    /* Spawn point
    [SerializeField] private Transform spawnPoint;

    private bool isRespawning = false; */


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        doorAnimator = door.GetComponent<Animator>();
        audio = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        // Run a door timer
        if(startDoorTimer)
        {
            doorTimer += Time.deltaTime;
        }

        // Automatically shit door after timer
        if(doorTimer >= doorOpenTime)
        {
            ShutDoor(); // This calls the custom method below

            doorTimer = 0.0f;
        }

    }

    // Collision detection
    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.gameObject.CompareTag("starterDoor"))
        {
            OpenDoor();
        }

        // Check if the player hits an object with the houseDoor tag
        if (hit.gameObject.CompareTag("houseDoor") && PickupCollect.pickupAmount >= 4)
        {
            //print("hit the door");
            OpenDoor();

            PickupCollect.hud.enabled = false;
        }
        else if(hit.gameObject.CompareTag("houseDoor") && PickupCollect.pickupAmount < 4)
        {
            PickupCollect.hud.enabled = true;

            TextHints.message = "This door needs power to open...";

            TextHints.textOn = true;
        }

        if(hit.gameObject.CompareTag("lockedDoor1")) //&& !isRespawning)
        {
            // isRespawning = true;

            TextHints.message = "It's late, I shouldn't bother the neighbors.";

            TextHints.textOn = true;

            // StartCorouting(Respawn(2.0f));

            // Time.timeScale = 0;
        }

        if (hit.gameObject.CompareTag("lockedDoor2"))
        {

            TextHints.message = "I can't go in there, I should get going.";

            TextHints.textOn = true;

        }

        if (hit.gameObject.CompareTag("lockedDoor3"))
        {

            TextHints.message = "I should head to the cemetary.";

            TextHints.textOn = true;

        }
    }

    // Custom open door method
    private void OpenDoor()
    {
        if(!doorIsOpen)
        {
            audio.PlayOneShot(doorOpenSound);

            doorIsOpen = true;
        }

        // Set animator parameter
        doorAnimator.SetBool("doorOpen", true);

        startDoorTimer = true;
    }

    // Custom shut door method
    private void ShutDoor()
    {
        if(doorIsOpen)
        {
            audio.PlayOneShot(doorShutSound);

            doorIsOpen = false;
        }

        doorAnimator.SetBool("doorOpen", false);
    }

    // Pickup collection
    void OnTriggerEnter(Collider coll)
    {
        if(coll.gameObject.CompareTag("pickup"))
        {
            PickupCollect.pickupAmount++;

            audio.PlayOneShot(pickupCollectSound);

            Destroy(coll.gameObject);
        }

        //Starter Hint
        if (coll.gameObject.CompareTag("startHint"))
        {
            TextHints.message = "I should head to the cemetary for clues about the book of the dead.";

            TextHints.textOn = true;

            Destroy(coll.gameObject);
        }
    } 

    /* private IEnumerator Respawn(float delay)
    {
        yield return new WaitForSecondsRealtime(delay);

        transform.position = spawnPoint.position;

        isRespawning = false;

        Time.timeScale = 1;
    } */
}
