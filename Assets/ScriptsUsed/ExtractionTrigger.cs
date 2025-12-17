using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class ExtractionTrigger : MonoBehaviour
{
    public string sceneToLoad;
    public float requiredTime = 10f;
    public float activeDuration = 60f;   // Extraction zone stays active for 1 minute
    public float cooldownDuration = 180f;

    public TextMeshProUGUI countdownText;

    private float timer = 0f;
    private bool playerInside = false;
    private bool extractionActive = true;
    private float stateTimer = 0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // Handle active/cooldown states
        if (extractionActive)
        {
            stateTimer += Time.deltaTime;
            if (stateTimer >= activeDuration)
            {
                extractionActive = false;
                stateTimer = 0f;
                Debug.Log("Extraction disabled, cooling down...");
            }
            UpdateCountdownText(activeDuration - stateTimer);
        }
        else // cooldown mode
        {
            stateTimer += Time.deltaTime;
            if (stateTimer >= cooldownDuration)
            {
                extractionActive = true;
                stateTimer = 0f;
                Debug.Log("Extraction reactivated!");
            }
            UpdateCountdownText(cooldownDuration - stateTimer);
        }
        // Handle player extraction
        if (playerInside && extractionActive)
        {
            timer += Time.deltaTime;
            if (timer >= requiredTime)
            {
                SceneManager.LoadScene(sceneToLoad);
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Player Entered");
            playerInside = true;
            timer = 0f; 
        }
    }
    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Player Left");
            playerInside = false;
            timer = 0f; 
        }
    }

    private void UpdateCountdownText(float timeLeft = 0f)
    {
        if (countdownText == null) return;

        int seconds = Mathf.CeilToInt(timeLeft);

        if (extractionActive)
        {
            countdownText.text = $"All Exit Points are on: {seconds}s left";
        }
        else
        {
            countdownText.text = $"Exits are shut down: {seconds}s";
        }
    }
}

