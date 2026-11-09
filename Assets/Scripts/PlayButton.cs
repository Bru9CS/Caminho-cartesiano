using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayButton : MonoBehaviour
{
    [SerializeField] private Transform ballSpawn;
    [SerializeField] private GameObject ballPrefab;
    [SerializeField] private Image icon;
    [SerializeField] private Sprite playIcon;
    [SerializeField] private Sprite pauseIcon;
    private GameObject ball;
    private Text label;

    private void Awake()
    {
        label = GetComponentInChildren<Text>();
        OnChange(false);
    }

    public void OnChange(bool play)
    {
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
}
