using Unity.VisualScripting; // Importa o namespace do Visual Scripting do Unity
using UnityEngine; // Importa o namespace principal do Unity para MonoBehaviour e Time
using TMPro; // Importa o namespace do TextMeshPro para manipulação de texto na interface do usuário

public class Score: MonoBehaviour // Declara a classe Score que herda de MonoBehaviour
{
    public int score; // Variável pública que guarda a pontuação atual
    public float pointsPerSecond = 10f; // Pontos ganhos por segundo
    private float scoreAccumulator;
    public bool isScoring = true; // Controla se a pontuação está ativa
    
    public TextMeshProUGUI scoreText; // Referência ao componente TextMeshProUGUI para exibir a pontuação

    private void Start() // Método chamado uma vez quando o componente é iniciado
    {
        // Este método está vazio porque não há inicialização necessária
    }

    private void Update() // Método chamado uma vez por frame
    {
        if (isScoring) // Verifica se a pontuação deve ser atualizada neste frame
        {
            scoreAccumulator += pointsPerSecond * Time.deltaTime;
            score = (int)scoreAccumulator;
            //scoreAccumulator -= (int)scoreAccumulator;

            scoreText.text = score.ToString(); // Atualiza o texto da pontuação na interface do usuário
        }
    }

    public void StopScoring() // Método público para parar o sistema de pontuação
    {
        isScoring = false; // Desativa a atualização da pontuação
    }
}