using UnityEngine;

public class alienDestruct : MonoBehaviour
{
    public enum PontuacaoInimigo
    {
        P10 = 10,
        P20 = 20,
        P30 = 30
    }

    public PontuacaoInimigo pontuacao = PontuacaoInimigo.P10;
    public bool autoPontuacaoPorLinha = true;

    void Start()
    {
        if (autoPontuacaoPorLinha)
        {
            DefinirPontuacaoPorLinha();
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Bullet"))
        {
            if (gameManager.instance != null)
            {
                gameManager.instance.AdicionarScore((int)pontuacao);
            }

            Destroy(gameObject);
        }
    }

    private void DefinirPontuacaoPorLinha()
    {
        alienDestruct[] aliens = Object.FindObjectsByType<alienDestruct>(FindObjectsSortMode.None);
        if (aliens == null || aliens.Length == 0) return;

        float minY = float.MaxValue;
        float maxY = float.MinValue;

        foreach (alienDestruct alien in aliens)
        {
            float y = alien.transform.position.y;
            if (y < minY) minY = y;
            if (y > maxY) maxY = y;
        }

        if (Mathf.Approximately(maxY, minY))
        {
            pontuacao = PontuacaoInimigo.P10;
            return;
        }

        float normalizedY = Mathf.InverseLerp(minY, maxY, transform.position.y);
        if (normalizedY >= 0.66f)
        {
            pontuacao = PontuacaoInimigo.P30;
        }
        else if (normalizedY >= 0.33f)
        {
            pontuacao = PontuacaoInimigo.P20;
        }
        else
        {
            pontuacao = PontuacaoInimigo.P10;
        }
    }
}
