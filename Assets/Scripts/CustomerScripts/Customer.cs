using UnityEngine;

public class Customer : MonoBehaviour
{
    public enum CustomerState //states
    {
        Entering,
        Waiting,
        Served,
        Leaving
    }
    //variables
    [Header("State")]
    public CustomerState currentState;

    [Header("Movement")]
    public float moveSpeed = 2f;

    private Transform targetPoint;

    [Header("Requests")]
    public Item[] possibleRequests;

    public Item itemRequested;

    [Header("Dialogue")]//will be changed soon to dialogue manager
    public string negativeReaction = "NO! ";
    public string greeting = "Hello! ";
    public string request = "I would like something that's ";
    public string correctReaction = "Thank you!";
    public string wrongReaction = "That isn't what I requested.";

    [HideInInspector]
    public CustomerSpawner spawner;

    [HideInInspector]
    public DialogueManager dialogueManager;

    private void Start()
    {
        GenerateRequest();
    }

    private void Update()
    {
        MoveCustomer();
    }

    public void GenerateRequest()//how it randomises requests for a list + displays it
    {
        if (possibleRequests.Length == 0)
        {
            Debug.LogError("No possible requests assigned!");
            return;
        }

        itemRequested = possibleRequests[Random.Range(0, possibleRequests.Length)];

        if (dialogueManager != null)
        {
            dialogueManager.UpdateRequest(greeting + request + itemRequested.ItemDescription);
        }


        Debug.Log("Requested: " + itemRequested.ItemName);
    }

    public void RepeatRequest()
    {
        if (itemRequested == null)
        {
            Debug.LogError("Requested Item is NULL");
            return;
        }

        if (dialogueManager != null)
        {
            dialogueManager.UpdateRequest(request + itemRequested.ItemDescription);
        }

        Debug.Log("Requested again: " + itemRequested.ItemName);
    }

    public void MoveTo(Transform destination)
    {
        targetPoint = destination;
    }

    private void MoveCustomer()//moving customers to points
    {
        if (targetPoint == null)
            return;

        transform.position = Vector3.MoveTowards( transform.position,targetPoint.position,moveSpeed * Time.deltaTime);

        if (Vector3.Distance(transform.position,targetPoint.position) < 0.1f)
        {
            ReachedDestinations();//refs
        }
    }

    private void ReachedDestinations()//changes state once customer is at different points
    {
        if (currentState == CustomerState.Entering)
        {
            currentState = CustomerState.Waiting;
            targetPoint = null;

            Debug.Log("Customer waiting.");
        }

        else if (currentState == CustomerState.Leaving)
        {
            //makes sure once reached point and in leaving state it destroys object
            Destroy(gameObject);
        }
    }

    public void ReactToCorrectItem()
    {
        if (dialogueManager != null)
        {
            dialogueManager.UpdateRequest(correctReaction);
        }

        Debug.Log(correctReaction);
        currentState = CustomerState.Served;
    }

    public void ReactToIncorrectItem()
    {
        if (dialogueManager != null)
        {
            dialogueManager.UpdateRequest(negativeReaction + wrongReaction);
        }

        Debug.Log(negativeReaction + wrongReaction);
    }
}