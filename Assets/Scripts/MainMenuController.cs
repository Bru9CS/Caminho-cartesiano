using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuControloler : MonoBehaviour
{
    [SerializeField] Transform content;
    [SerializeField] LevelInfo lvlInfo;
    [SerializeField] GameObject button;
    [SerializeField] TextMeshProUGUI playString;
    [SerializeField] GameObject levelSelector;
    [SerializeField] GameObject gameName;
    [SerializeField] ScrollRect scrollRect;
    [SerializeField] GameObject descartes;
    [SerializeField] float velocidade;

    private bool choosingLevel = false;

    private RectTransform imageTransform;
    private RectTransform canvasRectTransform;
    private Vector2 direcao;

    void Start()
    {
        for (int i = 0; i < lvlInfo.levels.Length; i++)
        {
            GameObject b = Instantiate(button, content);
            string sn = lvlInfo.levels[i].sceneName;
            int currentI = i;
            b.GetComponent<Button>().onClick.AddListener(() => { lvlInfo.currentLevel = currentI;  SceneManager.LoadScene(sn); });
            b.GetComponentInChildren<TextMeshProUGUI>().text = string.Format("{0}\n{1}", i + 1, lvlInfo.levels[i].name);
        }

        Canvas canvas = FindAnyObjectByType<Canvas>();
        if (canvas != null)
        {
            canvasRectTransform = canvas.rootCanvas.GetComponent<RectTransform>();
        }
        imageTransform = descartes.GetComponent<RectTransform>();
        float dirX = Random.value > 0.5f ? 1f : -1f;
        float dirY = Random.value > 0.5f ? 1f : -1f;
        direcao = new Vector2(dirX, dirY).normalized;
    }

    public void onPlay()
    {
        choosingLevel = !choosingLevel;
        playString.text = choosingLevel ? "Fechar" : "Jogar";
        levelSelector.SetActive(choosingLevel);
        gameName.SetActive(!choosingLevel);
        scrollRect.verticalNormalizedPosition = 1;
    }

    public void Sair()
    {
        Application.Quit();
    }

    private void Update()
    {
        // Move a imagem usando anchoredPosition (funciona bem com qualquer Canvas Scaler)
        Vector2 novaPosicao = imageTransform.anchoredPosition + direcao * velocidade * Time.deltaTime;

        // Calcula os limites máximos considerando o tamanho do Canvas e o tamanho da própria Imagem
        float limiteX = (canvasRectTransform.rect.width - imageTransform.rect.width) * 0.5f;
        float limiteY = (canvasRectTransform.rect.height - imageTransform.rect.height) * 0.5f;

        // Verifica colisão nas bordas horizontais (Esquerda / Direita)
        if (novaPosicao.x >= limiteX)
        {
            novaPosicao.x = limiteX;
            direcao.x = -Mathf.Abs(direcao.x);
        }
        else if (novaPosicao.x <= -limiteX)
        {
            novaPosicao.x = -limiteX;
            direcao.x = Mathf.Abs(direcao.x);
        }

        // Verifica colisão nas bordas verticais (Cima / Baixo)
        if (novaPosicao.y >= limiteY)
        {
            novaPosicao.y = limiteY;
            direcao.y = -Mathf.Abs(direcao.y);
        }
        else if (novaPosicao.y <= -limiteY)
        {
            novaPosicao.y = -limiteY;
            direcao.y = Mathf.Abs(direcao.y);
        }

        // Aplica a posição final
        imageTransform.anchoredPosition = novaPosicao;
    }
}
