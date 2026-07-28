using UnityEngine; // namespace principal do Unity
using UnityEngine.InputSystem; // novo Input System do Unity
using System.Collections;

public class PlayerMove : MonoBehaviour // componente que controla o movimento do jogador
{
    [SerializeField] float speed = 5f; // velocidade do jogador, ajustável no Inspector
    [SerializeField] public GameObject GameOverUI; // objeto que será habilitado quando ocorrer o trigger

    InputAction moveAction; // ação de input que representa o movimento (2D vector)

    Rigidbody2D rb2d; // referência opcional ao Rigidbody2D (para jogos 2D)

    [SerializeField] private Score scoreScript; // referência ao script de pontuação (Score)

    [SerializeField] private Animator animator; // animator para tocar animações (ex: morte)
    [SerializeField] private string deathTriggerName = "Die"; // nome do trigger de morte no Animator
    [SerializeField] private float destroyDelay = 1f; // tempo de espera antes de destruir o gameObject

    void Awake() // chamado quando o script é inicializado
    {
        rb2d = GetComponent<Rigidbody2D>(); // tenta obter um Rigidbody2D anexado

        scoreScript = GameObject.FindFirstObjectByType<Score>();

        moveAction = new InputAction("Move", InputActionType.Value); // cria a ação de movimento do tipo Value
        moveAction.AddCompositeBinding("2DVector") // binding composto para ler vetores 2D (x,y)
            .With("up", "<Keyboard>/upArrow") // mapeia a parte "up" para a tecla seta para cima
            .With("down", "<Keyboard>/downArrow") // mapeia a parte "down" para a tecla seta para baixo
            .With("left", "<Keyboard>/leftArrow") // mapeia a parte "left" para a tecla seta para esquerda
            .With("right", "<Keyboard>/rightArrow"); // mapeia a parte "right" para a tecla seta para direita
    }

    void OnEnable() => moveAction.Enable(); // habilita a ação quando o componente é ativado
    void OnDisable() => moveAction.Disable(); // desabilita a ação quando o componente é desativado

    void FixedUpdate() // chamado em intervalos de tempo fixos (uso para física)
    {
        Vector2 input = moveAction.ReadValue<Vector2>(); // lê o valor atual do input (x horizontal, y vertical)
        Vector2 movement2D = input * speed * Time.fixedDeltaTime; // calcula deslocamento 2D
        rb2d.MovePosition(rb2d.position + movement2D); // move o Rigidbody2D de forma física
        
    }

    private void OnTriggerEnter2D(Collider2D collision) // chamado quando o jogador colide com outro collider
    {
        if (collision.CompareTag("Vehicle")) // verifica se o objeto colidido tem a tag "Vehicle"
        {
            

            // Toca animação de morte (se houver) antes de destruir o jogador
            if (animator != null)
            {
                animator.SetTrigger(deathTriggerName);
                // desabilita o input e a física para evitar movimento durante a animação
                moveAction.Disable();
                if (rb2d != null) rb2d.simulated = false;

                StartCoroutine(DestroyAfterDelay());
            }
            else
            {
                Destroy(gameObject); // destrói o jogador (game over)
            }
            
            scoreScript.StopScoring(); // para a pontuação

            if (GameOverUI != null)
            {
                GameOverUI.SetActive(true);
            }
        }
    }

    IEnumerator DestroyAfterDelay()
    {
        yield return new WaitForSeconds(destroyDelay);
        Destroy(gameObject);
    }
}
