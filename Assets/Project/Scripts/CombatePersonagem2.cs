using System.Collections;
using UnityEngine;

/// <summary>
/// Combate do Personagem 2.
/// Botão esquerdo = chute (corpo a corpo) | Botão direito = onda de energia (distância)
/// Animações: Slow Run (chute), Jump (onda), Crouched Walking (tomar hit)
/// </summary>
public class CombatePersonagem2 : MonoBehaviour
{
    const string AnimacaoChute = "Slow Run";
    const string AnimacaoOnda = "Jump";
    const string AnimacaoHit = "Crouched Walking";

    public float alcanceChute = 2.2f;
    public float alcanceOnda = 12f;
    public float tempoAnimacaoChute = 0.7f;
    public float tempoAnimacaoOnda = 0.6f;
    public float tempoAnimacaoHit = 0.9f;

    CombatePersonagem1 oponente;
    Animator animator;
    bool ativo;
    bool emAnimacao;

    public bool EstaEmAnimacao => emAnimacao;

    public void Configurar(CombatePersonagem1 oponenteCombate)
    {
        oponente = oponenteCombate;
    }

    public void DefinirAtivo(bool personagemAtivo)
    {
        ativo = personagemAtivo;
    }

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (!ativo || emAnimacao)
            return;

        if (Input.GetMouseButtonDown(0))
            StartCoroutine(Chute());

        if (Input.GetMouseButtonDown(1))
            StartCoroutine(Onda());
    }

    IEnumerator Chute()
    {
        emAnimacao = true;
        animator.Play(AnimacaoChute, 0, 0f);

        CriarEfeitoChute();

        yield return new WaitForSeconds(tempoAnimacaoChute * 0.5f);

        if (oponente != null && DistanciaAte(oponente.transform) <= alcanceChute)
            oponente.ReceberHit();

        yield return new WaitForSeconds(tempoAnimacaoChute * 0.5f);
        emAnimacao = false;
    }

    IEnumerator Onda()
    {
        emAnimacao = true;
        animator.Play(AnimacaoOnda, 0, 0f);

        Vector3 origem = transform.position + Vector3.up * 1f;
        CriarOnda(origem, transform.forward);

        yield return new WaitForSeconds(tempoAnimacaoOnda * 0.35f);

        if (Physics.Raycast(origem, transform.forward, out RaycastHit hit, alcanceOnda))
        {
            CombatePersonagem1 alvo = hit.collider.GetComponentInParent<CombatePersonagem1>();
            if (alvo != null)
                alvo.ReceberHit();
        }

        yield return new WaitForSeconds(tempoAnimacaoOnda * 0.65f);
        emAnimacao = false;
    }

    public void ReceberHit()
    {
        if (!emAnimacao)
            StartCoroutine(TomarHit());
    }

    IEnumerator TomarHit()
    {
        emAnimacao = true;
        animator.Play(AnimacaoHit, 0, 0f);

        CriarEfeitoHit();

        yield return new WaitForSeconds(tempoAnimacaoHit);
        emAnimacao = false;
    }

    float DistanciaAte(Transform alvo)
    {
        return Vector3.Distance(transform.position, alvo.position);
    }

    void CriarEfeitoChute()
    {
        GameObject prefabSoco = Resources.Load<GameObject>("EfeitoSocoPrefab");

        Vector3 posicaoEfeito = transform.position + transform.forward * 1.2f + Vector3.up * 0.5f;
        GameObject novaParticulaGO = Instantiate(prefabSoco, posicaoEfeito, transform.rotation);

        ConfigurarEDestruirParticula(novaParticulaGO);
    }

    void CriarOnda(Vector3 origem, Vector3 direcao)
    {
        GameObject prefabTiro = Resources.Load<GameObject>("EfeitoTiroPrefab");

        Vector3 posicaoEfeito = origem + direcao * 1.5f;
        Quaternion rotacaoOnda = Quaternion.LookRotation(direcao);
        GameObject novaParticulaGO = Instantiate(prefabTiro, posicaoEfeito, rotacaoOnda);

        ConfigurarEDestruirParticula(novaParticulaGO);

        Debug.DrawRay(origem, direcao * alcanceOnda, Color.cyan, 0.5f);
    }

    void CriarEfeitoHit()
    {
        GameObject prefabParticula = Resources.Load<GameObject>("EfeitoHitPrefab");

        Vector3 posicaoEfeito = transform.position + Vector3.up * 1.2f;
        GameObject novaParticulaGO = Instantiate(prefabParticula, posicaoEfeito, Quaternion.identity);

        ConfigurarEDestruirParticula(novaParticulaGO);
    }

    void ConfigurarEDestruirParticula(GameObject objetoParticula)
    {
        ParticleSystem ps = objetoParticula.GetComponent<ParticleSystem>();

        if (ps != null)
        {
            ps.Play();
            Destroy(objetoParticula, ps.main.duration + ps.main.startLifetime.constantMax);
        }
        else
        {
            ParticleSystem psFilho = objetoParticula.GetComponentInChildren<ParticleSystem>();
            if (psFilho != null)
            {
                psFilho.Play();
                Destroy(objetoParticula, psFilho.main.duration + psFilho.main.startLifetime.constantMax);
            }
            else
            {
                Destroy(objetoParticula, 1f);
            }
        }
    }
}
