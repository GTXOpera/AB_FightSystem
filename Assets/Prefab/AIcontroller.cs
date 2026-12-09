using UnityEngine;

[DefaultExecutionOrder(-10)]            // corre antes que PlayerController
[RequireComponent(typeof(PlayerController))]
public class AIController : MonoBehaviour
{
    [Header("Distancias")]
    public float attackRange = 2f;
    public float tooCloseRange = 0.8f;

    [Header("Dificultad")]
    [Range(0f, 1f)] public float aggression = 0.6f;     // qué tan seguido ataca en rango
    [Range(0f, 1f)] public float blockChance = 0.5f;    // probabilidad de bloquear un golpe del rival
    public float decisionInterval = 0.2f;               // tiempo de reacción
    public float attackCooldown = 0.6f;

    private const float HOLD = 0.12f;   // cuánto "mantiene" la tecla (FixedUpdate necesita verla)

    private PlayerController pc;
    private Animator rivalAnimator;

    private float moveIntent;           // 1 = acercarse, -1 = alejarse, 0 = quieto
    private float nextDecision, nextAttack;
    private float blockUntil, crouchUntil, jabUntil, kickUntil;
    private bool pendingAttack, pendingKick;
    private float attackAt;

    private void Awake()
    {
        pc = GetComponent<PlayerController>();
        pc.isAI = true;                 // antes de que corra Start()
    }

    private void Start()
    {
        rivalAnimator = pc.rival.GetComponent<Animator>();
    }

    private void Update()
    {
        float dx   = pc.rival.position.x - transform.position.x;
        float dir  = Mathf.Sign(dx);
        float dist = Mathf.Abs(dx);

        Debug.DrawLine(transform.position, Vector3.forward, Color.red, attackRange);

        if (Time.time >= nextDecision)
        {
            Decide(dist);
            nextDecision = Time.time + decisionInterval * Random.Range(0.8f, 1.2f);
        }

        // Ataque en espera (los golpes bajos esperan a que el personaje ya esté agachado)
        if (pendingAttack && Time.time >= attackAt)
        {
            pendingAttack = false;
            if (pendingKick) kickUntil = Time.time + HOLD;
            else             jabUntil  = Time.time + HOLD;
        }

        // Escribir las entradas del PlayerController
        pc.inMoveX  = moveIntent * dir;
        pc.inBlock  = Time.time < blockUntil;
        pc.inCrouch = Time.time < crouchUntil;
        pc.inJab    = Time.time < jabUntil;
        pc.inKick   = Time.time < kickUntil;
        pc.inJump   = false;
    }

    private void Decide(float dist)
    {
        moveIntent = 0f;

        bool rivalAttacking = false;
        if (rivalAnimator != null)
        {
            var s = rivalAnimator.GetCurrentAnimatorStateInfo(0);
            rivalAttacking = s.IsName("Jab") || s.IsName("Kick");
        }

        // 1) Defender
        if (rivalAttacking && dist <= attackRange * 1.3f && Random.value < blockChance)
        {
            blockUntil = Time.time + 0.5f;
            return;
        }

        // 2) Lejos: acercarse
        if (dist > attackRange)
        {
            moveIntent = 1f;
            return;
        }

        // 3) Demasiado cerca: a veces retroceder
        if (dist < tooCloseRange && Random.value < 0.3f)
        {
            moveIntent = -1f;
            return;
        }

        // 4) En rango: atacar o esperar un poco
        if (Time.time >= nextAttack && Random.value < aggression)
        {
            StartAttack();
        }
        else if (Random.value < 0.25f)
        {
            moveIntent = -1f;
        }
    }

    private void StartAttack()
    {
        bool low = Random.value < 0.25f;

        pendingKick = Random.value < 0.4f;
        pendingAttack = true;
        nextAttack = Time.time + attackCooldown;

        if (low)
        {
            crouchUntil = Time.time + 0.6f;
            attackAt = Time.time + 0.12f;   // primero agacharse, luego pegar
        }
        else
        {
            attackAt = Time.time;
        }
    }
}