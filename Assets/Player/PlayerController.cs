using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Net.Security;
using Mono.Cecil;
using NUnit.Framework;
using UnityEditor.Animations;
using UnityEditor.Build;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class PlayerController : MonoBehaviour
{


    [Serializable]
    public struct HurtBoxEntry
    {
        public string nombreZona;          // Ej: Cabeza, Torso, Piernas Alta, Piernas Baja
        public Collider2D hurtBoxObject;     // Arrastra aquí cada uno de tus 4 objetos
    }

    [Header("HurtBoxes")]
    [SerializeField] private HurtBoxEntry[] hurtBoxes = new HurtBoxEntry[4];

    public enum STATES
    {
        Idle,
        Walk,
        NormalAttack,
        Block,
        Crouch,
        HitStun,
        CommandAttack,
        Air
    }


    public STATES PlayerState;
    private Rigidbody2D rb;
    private SpriteRenderer cl;
    private PlayerInput playerinput;
    private Vector2 walkInput;
    private Animator animator;
    public Transform rival;
    private PlayerMoves playerMoves;


    public float JUMP = 680f;
    public float SPEED = 8f;
    public float HP = 100;
    public float CurrentHP { get; private set; }

    public bool ground;
    private bool crouched;
    public bool invertCtr = false;
    public bool ctrls = true;
    public bool mirror = false;
    public bool block = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        cl = GetComponent<SpriteRenderer>();
        playerinput = GetComponent<PlayerInput>();
        animator = GetComponent<Animator>();

        playerMoves = GetComponent<PlayerMoves>();
        CurrentHP = HP;

        if (invertCtr)
        {
            SPEED = -SPEED;
        }

    }

    // Update is called once per frame
    private void Update()
    {
        GroundCheck();
        walkInput = playerinput.actions["Move"].ReadValue<Vector2>();
        UpdateState();
        RivalCheck();


        if (!ctrls)
        {
            playerinput.actions.Disable();
        }
        else
        {
            playerinput.actions.Enable();
        }


        // Debug.Log(rb.linearVelocity);
        // Debug.Log(PlayerState);
    }

    private void FixedUpdate()
    {


        if (animator.GetCurrentAnimatorStateInfo(0).IsName("Jab") || animator.GetCurrentAnimatorStateInfo(0).IsName("Kick"))
        {
            playerinput.actions.Disable();
        }
        else
        {
            playerinput.actions.Enable();
        }


        switch (PlayerState)
        {
            case STATES.Idle:
                walk();
                jump();
                NormalAttack();
                cl.color = Color.white;
                animator.SetBool("Moving", false);
                animator.SetBool("zkey", false);
                animator.SetBool("xkey", false);

                break;
            case STATES.Walk:
                walk();
                jump();
                NormalAttack();
                animator.SetBool("Moving", true);

                break;
            case STATES.NormalAttack:
                NormalAttack();
                rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);

                // playerinput.actions.Disable();
                // animator.SetBool("zkey", true);
                break;
            case STATES.Crouch:
                crouch();
                NormalAttack();
                rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
                break;
            case STATES.HitStun:
                break;
            case STATES.CommandAttack:
                break;
            case STATES.Block:
                blocking();
                crouch();
                cl.color = Color.gold; //amarillo
                break;
            case STATES.Air:
                NormalAttack();
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y);
                cl.color = Color.blue; //azul
                break;
        }
    }

    private void UpdateState()
    {

        switch (PlayerState)
        {
            case STATES.Idle:


                if (Mathf.Abs(walkInput.x) > 0.1f)
                {
                    PlayerState = STATES.Walk;
                }

                if (!ground)
                {
                    PlayerState = STATES.Air;
                }

                if (playerinput.actions["Crouch"].IsPressed() && ground)
                {
                    PlayerState = STATES.Crouch;
                }
                if (playerinput.actions["Block"].IsPressed() && ground)
                {
                    PlayerState = STATES.Block;
                }

                // Para pasar   1                                                                                                                                                                                                                                                                            al estado de movimientos como comandos. Apena funciona, pero lo hace, no se como
                if (playerinput.actions["Punch"].WasPerformedThisFrame())
                {
                    PlayerState = STATES.NormalAttack;

                    if (Keyboard.current.xKey.IsPressed() && playerinput.actions["Command"].WasPressedThisFrame())
                    {
                        PlayerState = STATES.CommandAttack;
                    }
                }

                break;
            case STATES.Walk:
                if (!ground)
                {
                    PlayerState = STATES.Air;
                }

                if (Mathf.Abs(walkInput.x) < 0.1f)
                {
                    PlayerState = STATES.Idle;
                }

                if (playerinput.actions["Crouch"].IsPressed() && ground)
                {
                    PlayerState = STATES.Crouch;
                }
                if (playerinput.actions["Block"].IsPressed() && ground)
                {
                    PlayerState = STATES.Block;
                }
                // if (playerinput.actions["Punch"].WasPressedThisFrame())
                // {
                //     PlayerState = STATES.NormalAttack;
                // }

                break;
            case STATES.NormalAttack:

                if (this.animator.GetCurrentAnimatorStateInfo(0).IsName("Jab") || this.animator.GetCurrentAnimatorStateInfo(0).IsName("Kick"))
                {
                    PlayerState = STATES.Idle;
                }


                break;
            case STATES.Crouch:
                if (playerinput.actions["Block"].WasReleasedThisFrame() || !crouched)
                {
                    PlayerState = STATES.Idle;
                }
                if (playerinput.actions["Block"].IsPressed() && crouched)
                {
                    PlayerState = STATES.Block;
                }
                // if (playerinput.actions["Punch"].WasPressedThisFrame())
                // {
                //     PlayerState = STATES.NormalAttack;
                // }

                break;
            case STATES.HitStun:
                break;
            case STATES.CommandAttack:
                break;
            case STATES.Block:
                if (playerinput.actions["Block"].WasReleasedThisFrame())
                {
                    PlayerState = STATES.Idle;
                }
                else if (playerinput.actions["Block"].WasReleasedThisFrame() && crouched)
                {
                    PlayerState = STATES.Crouch;
                }
                break;
            case STATES.Air:
                if (ground)
                {
                    PlayerState = STATES.Idle;
                }
                // if (playerinput.actions["Punch"].WasPressedThisFrame())
                // {
                //     PlayerState = STATES.NormalAttack;
                // }

                break;
        }
    }
    public void jump()
    {
        if (playerinput.actions["Jump"].IsPressed())
        {
            rb.AddForce(Vector2.up * JUMP);
        }
    }

    public void walk()
    {
        var moveInput = playerinput.actions["Move"];
        rb.linearVelocity = new Vector2(walkInput.x * SPEED, rb.linearVelocity.y);

        if (!mirror)
        {
            if (playerinput.actions["Move"].activeControl == Keyboard.current.rightArrowKey)
            {
                animator.SetBool("WalkF", true);
                animator.SetBool("WalkB", false);

            }

            else if (playerinput.actions["Move"].activeControl == Keyboard.current.leftArrowKey)
            {
                animator.SetBool("WalkF", false);
                animator.SetBool("WalkB", true);
            }

        }

        else
        {
            if (playerinput.actions["Move"].activeControl == Keyboard.current.rightArrowKey)
            {
                animator.SetBool("WalkF", false);
                animator.SetBool("WalkB", true);

            }

            else if (playerinput.actions["Move"].activeControl == Keyboard.current.leftArrowKey)
            {
                animator.SetBool("WalkF", true);
                animator.SetBool("WalkB", false);
            }

        }


    }

    public void crouch()
    {
        if (playerinput.actions["Crouch"].IsPressed() && ground)
        {
            playerinput.actions["Jump"].Disable();
            rb.transform.localScale = new Vector2(0.8f, 0.4f);

            crouched = true;
        }

        else
        {
            playerinput.actions["Jump"].Enable();
            rb.transform.localScale = new Vector2(0.8f, 0.8f);
            crouched = false;
        }
    }

    public void blocking()
    {
        if (playerinput.actions["Block"].IsPressed() && ground)
        {
            playerinput.actions["Jump"].Disable();
            block = true;
        }
        else
        {
            playerinput.actions["Jump"].Enable();
            block = false;
        }
    }

    public void NormalAttack()
    {
        var punchInput = playerinput.actions["Punch"];
        if (punchInput.activeControl == Keyboard.current.zKey)
        {
            animator.SetBool("zkey", true);

        }
        else if (punchInput.activeControl == Keyboard.current.xKey)
        {
            animator.SetBool("xkey", true);
        }

    }

    public void SpecialAttack()
    {
        var command = playerinput.actions["Command"];
        var punchInput = playerinput.actions["Punch"];

        if (command.IsPressed())
        {
            Console.Write("Comando");
        }
    }

    private void GroundCheck()
    {
        float raylength = 3.01f;

        RaycastHit2D hit;

        Ray ray = new Ray(transform.position, Vector2.down);

        Debug.DrawRay(ray.origin, ray.direction * raylength, Color.green);

        hit = Physics2D.Raycast(ray.origin, ray.direction, raylength);

        if (hit.collider != null && hit.collider.CompareTag("Ground"))
        {
            ground = true;
        }
        else
        {
            ground = false;
        }


    }

    public void RivalCheck()
    {

        float pos = rival.position.x - transform.position.x;

        if (pos < 0)
        {
            transform.rotation = Quaternion.Euler(0f, 180f, 0f);
            mirror = true;

        }

        else if (pos > 0)
        {
            transform.rotation = Quaternion.Euler(0f, 0f, 0f);
            mirror = false;
        }
    }


    public void HPTakeDamage()
    {

    }

    public void HPCaluteDamage(float damage)
    {

        if (!block)
        {
            CurrentHP -= damage;
        }
        else
        {
            damage *= 1 - 0.25f;

            CurrentHP -= damage;
        }

        CurrentHP = Mathf.Clamp(CurrentHP, 0, HP);
        Debug.Log(CurrentHP);

    }

    void OnTriggerEnter2D(Collider2D hurtbox)
    {

        if (hurtbox.gameObject.tag == "HitBox")
        {
            Debug.Log(hurtBoxes);
        }
    }

}
