using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Net.Security;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class PlayerController : MonoBehaviour
{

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

    [Header("Entradas unificadas (teclado o IA)")]
    public bool isAI = false;
    [HideInInspector] public float inMoveX;
    [HideInInspector] public bool inCrouch, inBlock, inJump, inJab, inKick;
    private bool prevJab, prevKick, prevBlock;
    private bool jabDown, kickDown, blockReleased;

    public STATES PlayerState;
    private Rigidbody2D rb;
    public PlayerInput playerinput;
    private Vector2 walkInput;
    public Animator animator;
    public Transform rival;
    private PlayerMoves playerMoves;
    public Hitbox hitbox;


    public float JUMP = 680f;
    public float SPEED = 8f;
    public float HP = 100;
    public float CurrentHP { get; set; }
    private float position;

    public bool ground;
    private bool crouched;
    public bool invertCtr = false;
    public bool ctrls = true;
    public bool mirror = false;
    public bool block = false;

    void Start()
    {

        if (isAI && playerinput != null) playerinput.enabled = false;

        rb = GetComponent<Rigidbody2D>();
        playerinput = GetComponent<PlayerInput>();
        animator = GetComponent<Animator>();

        playerMoves = GetComponent<PlayerMoves>();

        hitbox.owner = this;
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
        ReadInputs();
        UpdateState();
        RivalCheck();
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
                if (!isAI && Keyboard.current.xKey.IsPressed() && playerinput.actions["Command"].WasPressedThisFrame())
                {
                    PlayerState = STATES.CommandAttack;
                }
                walk();
                jump();
                NormalAttack();
                animator.SetBool("Moving", false);
                animator.SetBool("zkey", false);
                animator.SetBool("xkey", false);
                animator.SetBool("Air", false);
                animator.SetBool("Crouch", false);
                animator.SetBool("Block", false);
                break;
            case STATES.Walk:
                walk();
                jump();
                NormalAttack();
                animator.SetBool("Moving", true);
                animator.SetBool("Air", false);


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
                animator.SetBool("Crouch", true);
                if (playerinput.actions["Block"].IsPressed())
                {
                    animator.SetBool("Block", true);

                }
                else
                {
                    animator.SetBool("Block", false);
                }
                if (playerinput.actions["Punch"].activeControl == Keyboard.current.zKey)
                {
                    animator.SetBool("zkey", true);

                }

                else if (playerinput.actions["Punch"].activeControl == Keyboard.current.xKey)
                {
                    animator.SetBool("xkey", true);

                }

                else if (this.animator.GetCurrentAnimatorStateInfo(0).IsName("LowJab") || this.animator.GetCurrentAnimatorStateInfo(0).IsName("LowKick"))

                {
                    animator.SetBool("zkey", false);
                    animator.SetBool("xkey", false);
                }



                break;
            case STATES.HitStun:
                break;
            case STATES.CommandAttack:
                break;
            case STATES.Block:
                blocking();
                crouch();
                animator.SetBool("Block", true);


                break;
            case STATES.Air:
                animator.SetBool("Moving", false);
                animator.SetBool("Air", true);


                NormalAttack();
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y);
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

                // Para pasar al estado de movimientos como comandos. Apena funciona, pero lo hace, no se como
                if (playerinput.actions["Punch"].WasPerformedThisFrame())
                {
                    PlayerState = STATES.NormalAttack;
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
                break;
            case STATES.HitStun:
                if (this.animator.GetCurrentAnimatorStateInfo(0).IsName("HitStun") || this.animator.GetCurrentAnimatorStateInfo(0).IsName("LowHitStun"))
                {
                    PlayerState = STATES.Idle;
                }

                break;
            case STATES.Block:
                if (playerinput.actions["Block"].WasReleasedThisFrame())
                {
                    PlayerState = STATES.Idle;
                }
                else if (playerinput.actions["Block"].WasPressedThisFrame() && crouched)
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
        if (inJump && !crouched && !block)
        {
            rb.AddForce(Vector2.up * JUMP);
        }
    }

    public void walk()
    {
        rb.linearVelocity = new Vector2(walkInput.x * SPEED, rb.linearVelocity.y);

        bool right = walkInput.x > 0.1f;
        bool left = walkInput.x < -0.1f;
        if (right || left)
        {
            bool forward = (right && !mirror) || (left && mirror);
            animator.SetBool("WalkF", forward);
            animator.SetBool("WalkB", !forward);
        }
    }

    public void crouch()
    {
        if (inCrouch && ground)
        {
            rb.transform.localScale = new Vector2(0.8f, 0.4f);
            crouched = true;
        }
        else
        {
            rb.transform.localScale = new Vector2(0.8f, 0.8f);
            crouched = false;
        }
    }

    public void blocking()
    {
        block = inBlock && ground;
    }

    public void NormalAttack()
    {
        if (inJab)
        {
            hitbox.currentMove = GetMove(false);   // si ya aplicaste lo de hitbox/hurtbox
            animator.SetBool("zkey", true);
        }
        else if (inKick)
        {
            hitbox.currentMove = GetMove(true);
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

    }

    private MoveData GetMove(bool kick)
    {
        if (!ground)
            return kick ? playerMoves.AirKick : playerMoves.Airjab;

        if (crouched)
            return kick ? playerMoves.LowKick : playerMoves.LowJab;

        return kick ? playerMoves.MidleKick : playerMoves.MidleJab;
    }

    private bool IsAttackAnim()
    {
        var s = animator.GetCurrentAnimatorStateInfo(0);
        return s.IsName("Jab") || s.IsName("Kick");
    }

    private void ReadInputs()
    {
        if (!isAI)
        {
            var punch = playerinput.actions["Punch"];
            inMoveX = playerinput.actions["Move"].ReadValue<Vector2>().x;
            inCrouch = playerinput.actions["Crouch"].IsPressed();
            inBlock = playerinput.actions["Block"].IsPressed();
            inJump = playerinput.actions["Jump"].IsPressed();
            inJab = punch.IsPressed() && punch.activeControl == Keyboard.current.zKey;
            inKick = punch.IsPressed() && punch.activeControl == Keyboard.current.xKey;
        }

        // Reemplaza el actions.Disable()/Enable(): sin controles o en pleno golpe, todo en cero
        if (!ctrls || IsAttackAnim())
        {
            inMoveX = 0f;
            inCrouch = inBlock = inJump = inJab = inKick = false;
        }

        jabDown = inJab && !prevJab;
        kickDown = inKick && !prevKick;
        blockReleased = !inBlock && prevBlock;
        prevJab = inJab; prevKick = inKick; prevBlock = inBlock;

        walkInput = new Vector2(inMoveX, 0f);
    }

}
