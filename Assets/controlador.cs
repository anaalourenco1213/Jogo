using UnityEngine;
using UnityEngine.SceneManagement; // Necessário para recarregar e mudar de cena

public class controlador : MonoBehaviour
{
    // Variável para associar o Painel Informativo de Fim de Nível no Inspector
    public GameObject painelFim;

    // Garante que o painel fica escondido e o tempo normal ao arrancar
    void Start()
    {
        Time.timeScale = 1f; // Garante que o tempo está a decorrer normalmente
        if (painelFim != null)
        {
            painelFim.SetActive(false);
        }
    }

    // Função para reiniciar a cena atual
    public void reiniciar()
    {
        Time.timeScale = 1f; // Repõe o tempo antes de reiniciar
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // Função chamada quando o jogador atinge o fim do nível
    public void passou()
    {
        Debug.Log("PASSOU DE NÍVEL");
        if (painelFim != null)
        {
            painelFim.SetActive(true); // Ativa o painel
            Time.timeScale = 0f;       // PAUSA O JOGO (a bola pára e não cai da pista!)
        }
    }

    // Função para carregar a próxima cena na ordem do Build
    public void carregarproximonivel()
    {
        Time.timeScale = 1f; // Repõe o tempo para o próximo nível funcionar
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    // Função para fechar/sair do jogo
    public void sair()
    {
    Debug.Log("SAIR DO JOGO");
    Application.Quit(); // Fecha a aplicação (funciona no jogo exportado / Build)
    }
}