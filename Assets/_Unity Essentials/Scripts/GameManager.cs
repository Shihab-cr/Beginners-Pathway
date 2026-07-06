using UnityEngine;
using TMPro;
public class GameManager : MonoBehaviour
{
    private bool isGameOver = false;
    private bool isGamePaused = false;
    [SerializeField] private Collectible[] collectiblesList;
    [SerializeField] private Canvas pauseCanvas;

    [SerializeField] private PlayerController player1;
    [SerializeField] private Camera player1Camera;
    [SerializeField] private TextMeshProUGUI score1;
    [SerializeField] private GameObject vfxSpawnPoint1;

    [SerializeField] private PlayerController player2;
    [SerializeField] private Camera player2Camera;
    [SerializeField] private TextMeshProUGUI score2;
    [SerializeField] private GameObject vfxSpawnPoint2;

    [SerializeField] private GameObject completedVFX;
    private Vector3 offset = new Vector3(-1f, 0f, -1f);
    private AudioSource audioSource;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player2.gameObject.SetActive(false);
        score1.text = "Score: 0";
        score2.text = "Score: 0";
        score2.gameObject.SetActive(false);
        pauseCanvas.gameObject.SetActive(false);
        //Invoke("HandleWin", 3f);
        audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        float userInput = Input.GetAxis("Submit");
        if (!isGameOver && emptyArray(collectiblesList))
        {
            isGameOver = true;
            HandleWin();
            Debug.Log("Game Over: All collectibles have been collected!");
        }
        if(Input.GetKeyDown(KeyCode.Escape))
        {
            isGamePaused = !isGamePaused;
            if(isGamePaused)
            {
                Time.timeScale = 0f;
                pauseCanvas.gameObject.SetActive(true);
                Debug.Log("Game Paused");
            }
            else
            {
                pauseCanvas.gameObject.SetActive(false);
                Time.timeScale = 1f;
                Debug.Log("Game Resumed");
            }
        }
        if (userInput != 0f)
        {
            player2.gameObject.SetActive(true);
            player1Camera.rect = new Rect(0f, 0f, 0.5f, 1f);
            player2Camera.rect = new Rect(0.5f, 0f, 0.5f, 1f);
            score2.gameObject.SetActive(true);

        }
        if(player2.gameObject.activeSelf)
            score2.text = "Score: " + player2.playerScore.ToString();
        score1.text = "Score: " + player1.playerScore.ToString();
    }
    public void BackToMainMenu()
    {
        Time.timeScale = 1f;
        UnityEngine.SceneManagement.SceneManager.LoadScene("0_MainMenu_Scene");
    }
    public void RestartGame()
    {
        Time.timeScale = 1f;
        pauseCanvas.gameObject.SetActive(false);
        UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
    }
    public void ResumeGame()
    {
        isGamePaused = false;
        pauseCanvas.gameObject.SetActive(false);
        Time.timeScale = 1f;
        Debug.Log("Game Resumed");
    }
    private bool emptyArray(Collectible[] array)
    {
        for (int i = 0; i < array.Length; i++)
        {
            if (array[i] != null)
            {
                return false;
            }
        }
        return true;
    }
    private void HandleWin()
    {
        Vector3 playerTransform = vfxSpawnPoint1.transform.position;
        Vector3 playerTransform2 = new Vector3(-1f, -1f, -1f);
        if (player2.gameObject.activeSelf)
        {
            playerTransform = (player1.playerScore > player2.playerScore) ? vfxSpawnPoint1.transform.position : vfxSpawnPoint2.transform.position;
            if(player1.playerScore == player2.playerScore)
            {
                playerTransform = vfxSpawnPoint1.transform.position;
                playerTransform2 = vfxSpawnPoint2.transform.position;
            }
        }
        if(completedVFX != null)
        {
            audioSource.Play();
            Quaternion spawnRot = Quaternion.Euler(-90, 0, 0);
            Instantiate(completedVFX, playerTransform, spawnRot);
            if(playerTransform2 != new Vector3(-1f, -1f, -1f))
            {
                Instantiate(completedVFX,playerTransform2, spawnRot);
            }
            ParticleSystem ps = completedVFX.GetComponent<ParticleSystem>();
            if (ps != null)
            {
                ps.Play();
            }
            else
            {
                // If the Particle System is on a child object, use this:
                ps = completedVFX.GetComponentInChildren<ParticleSystem>();
                if (ps != null) ps.Play();
            }
        }
    }
}
