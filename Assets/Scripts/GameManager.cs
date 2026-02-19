using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    const int LIVES = 3;
    [SerializeField] TextMeshProUGUI txtScore;
    [SerializeField] TextMeshProUGUI txtMaxScore; 
    [SerializeField] TextMeshProUGUI txtMessage; 
    
    [SerializeField] GameObject[] imgLives;
 
    int score;
    int maxScore; 
    int lives = LIVES; 

    [SerializeField] int scoreForExtraLife = 1000; 
    private int nextExtraLifeScore; 

    private bool isGameOver = false;
    static GameManager instance; 

    public static GameManager GetInstance(){
        return instance;
    }

    void Awake() {
        if(instance == null){
            instance = this;    
            DontDestroyOnLoad(gameObject); 
        } else if(instance != this) {
            Destroy(gameObject);
        }
    }

    void Start() {
        nextExtraLifeScore = scoreForExtraLife;

        // --- NUEVO: Cargamos la puntuación máxima guardada ---
        // El "0" es el valor por defecto si es la primera vez que juegas
        maxScore = PlayerPrefs.GetInt("MaxScore", 0);

        if(txtMessage != null) {
            txtMessage.gameObject.SetActive(false);
        }

        // Forzamos una actualización visual inicial
        ActualizarTextos();
    }

    void Update() {
        if (isGameOver && Input.GetKeyDown(KeyCode.Return)) {
            instance = null;
            Destroy(gameObject);
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    public void AddScore(int points) {
        if (isGameOver) return; // No sumar puntos si ya perdimos

        score += points;

        // --- NUEVO: Si superamos el récord, actualizamos maxScore en tiempo real ---
        if (score > maxScore) {
            maxScore = score;
        }

        if (score >= nextExtraLifeScore) {
            AddLife();
            nextExtraLifeScore += scoreForExtraLife; 
        }
    }

    private void AddLife() {
        if (lives < imgLives.Length) {
            lives++;
            Debug.Log("¡Vida Extra! Vidas: " + lives);
        }
    }

    public bool LoseLife() {
        lives--;

        if (lives <= 0) {
            GameOver();
            return false; 
        }
        
        return true; 
    }

    private void GameOver() {
        isGameOver = true; 
        
        // --- NUEVO: Guardar el récord en el disco duro ---
        PlayerPrefs.SetInt("MaxScore", maxScore);
        PlayerPrefs.Save(); // Asegura que se escriba el archivo
        
        if(txtMessage != null) {
            txtMessage.text = "GAME OVER\nPulsa ENTER para reiniciar";
            txtMessage.gameObject.SetActive(true);
        }
    }

    // He movido la actualización de textos a un método aparte para llamarlo en Start
    private void ActualizarTextos() {
        if (txtScore != null) txtScore.text = string.Format("{0,4:D4}", score);
        if (txtMaxScore != null) txtMaxScore.text = string.Format("{0,4:D4}", maxScore);
    }

    private void OnGUI() {
        // Actualizar los iconos de vidas
        for(int i = 0; i < imgLives.Length; i++){
            if(imgLives[i] != null) {
                imgLives[i].SetActive(i < lives); 
            }
        }

        // Seguimos usando OnGUI para los textos ya que te funciona bien así
        ActualizarTextos();
    } 
}