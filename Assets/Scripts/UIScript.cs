using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIScript : MonoBehaviour
{
    [SerializeField] private Transform ballSpawn;
    [SerializeField] private GameObject ballPrefab;
    [SerializeField] private Image icon;
    [SerializeField] private Sprite playIcon;
    [SerializeField] private Sprite pauseIcon;
    [SerializeField] private LevelInfo lvlInfo;


    [SerializeField] private GameObject backButton;
    [SerializeField] private GameObject playToggle;
    [SerializeField] private GameObject levelPassed;
    [SerializeField] private TextMeshProUGUI levelName;

    private GameObject ball;
    private Text label;

    private void Awake()
    {
        label = playToggle.GetComponentInChildren<Text>();
        OnChange(false);
    }

    private void Start()
    {
        levelName.text = lvlInfo.levels[lvlInfo.currentLevel].name;
    }

    public void OnChange(bool play)
    {
        playToggle.GetComponent<Toggle>().isOn = play;
        if (play)
        {
            Physics2D.simulationMode = SimulationMode2D.FixedUpdate;
            foreach (TMP_InputField inputField in FindObjectsByType<TMP_InputField>())
            {
                inputField.interactable = false;
            }
            label.text = "Pausar";
            icon.sprite = pauseIcon;
        }
        else
        {
            Physics2D.simulationMode = SimulationMode2D.Script;
            if (ball) Destroy(ball);
            foreach (TMP_InputField inputField in FindObjectsByType<TMP_InputField>())
            {
                inputField.interactable = true;
            }
            ball = Instantiate(ballPrefab, ballSpawn.position, Quaternion.identity);
            label.text = "Iniciar";
            icon.sprite = playIcon;
        }
    }

    public void ReturnToMenu()
    {
        lvlInfo.currentLevel = -1;
        SceneManager.LoadScene("Menu");
    }

    public void LevelPassed(bool pass)
    {
        backButton.SetActive(!pass);
        playToggle.SetActive(!pass);

        if (pass)
        {
            Physics2D.simulationMode = SimulationMode2D.Script;
            foreach (TMP_InputField inputField in FindObjectsByType<TMP_InputField>())
            {
                inputField.interactable = false;
            }
        }

        levelPassed.SetActive(pass);
    }

    public void Next()
    {
        if (lvlInfo.currentLevel < lvlInfo.levels.Length - 1)
        {
            lvlInfo.currentLevel++;
            SceneManager.LoadScene(lvlInfo.levels[lvlInfo.currentLevel].sceneName);
        }
        else
        {
            ReturnToMenu();
        }
    }

    public void Retry()
    {
        LevelPassed(false);
        OnChange(false);
    }
}
