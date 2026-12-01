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
    public enum RequestType //what this customer is asking for
    {
        Item,
        Tour
    }
    //variables
    [Header("State")]
    public CustomerState currentState;

    [Header("Request Type")]
    public RequestType requestType;

    [Range(0f, 1f)]
    [SerializeField] private float tourChance = 0.5f; //0 = always item, 1 = always tour

    [Header("Movement")]
    public float moveSpeed = 2f;

    private Transform targetPoint;

    [Header("Requests")]
    public Item[] possibleRequests;

    public Item itemRequested;

    [Header("Tour Requests")] //merged in from NPCRequest
    [SerializeField] private string[] tours = { "PlaceHolder1", "Placeholder2", "Placeholder3" };

    //for anyone not well versed, this just makes it so that it can be read by other scripts but can only be edited here
    public string WantedTour { get; private set; }

    private TourPopup popup;

    [Header("Dialogue")]//will be changed soon to dialogue manager
    public string negativeReaction = "NO! ";
    public string greeting = "Hello! ";
    public string request = "I would like something that's ";
    public string correctReaction = "Thank you!";
    public string wrongReaction = "That isn't what I requested.";
    public string tourRequest = "I would like to go on the ";

    [HideInInspector]
    public CustomerSpawner spawner;

    [HideInInspector]
    public DialogueManager dialogueManager;

    private void Awake()
    {
        popup = FindObjectOfType<TourPopup>();
    }

    private void Start()
    {
        ChooseRequestType();
    }

    private void ChooseRequestType()//randomly decides if this customer wants an item or a tour
    {
        requestType = Random.value < tourChance ? RequestType.Tour : RequestType.Item;

        if (requestType == RequestType.Tour)
            StartTourRequest();
        else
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

    public void StartTourRequest()//picks a random tour and tells the popup this customer is the one asking
    {

        if (tours.Length == 0)
        {
            Debug.LogError("No tours assigned!");
            return;
        }

        WantedTour = tours[Random.Range(0, tours.Length)];
        Debug.Log("Customer wants tour: " + WantedTour);

        if (dialogueManager != null)
        {
            dialogueManager.UpdateRequest(greeting + tourRequest + WantedTour);
        }

        if (popup != null)
        {
            popup.SetNPC(this);
        }
        else
        {
            Debug.LogWarning("No TourPopup found in scene.");
        }
    }

    public bool CheckAnswer(string chosen)//called by the popup with the tour the player picked
    {
        Debug.Log("Chosen: [" + chosen + "] Wanted: [" + WantedTour + "]");
        bool correct = chosen == WantedTour;
        Debug.Log(correct ? "Correct!" : "Wrong Answer");

        if (correct)
            ReactToCorrectItem();
        if (spawner != null)
            {
            spawner.CustomerDespawn();
        }
        else
            ReactToIncorrectItem();

        return correct;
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

        transform.position = Vector3.MoveTowards(transform.position, targetPoint.position, moveSpeed * Time.deltaTime);

        if (Vector3.Distance(transform.position, targetPoint.position) < 0.1f)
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