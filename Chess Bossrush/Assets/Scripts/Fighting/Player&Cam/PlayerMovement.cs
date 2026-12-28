
using System.Collections;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] float accelerationWalk;
    [SerializeField] float accelerationRun;
    [SerializeField] float friction;
    [SerializeField] LayerMask defaultMask;

    public bool grounded { get; private set; }

    FighterPlayerManager playerMan;
    CameraManager cam;
    public Rigidbody rb { get; private set; }


    GameObject playerModel;

    float acceleration;

    Vector2 moveInput;

    RaycastHit groundHit;



    void Start()
    {
        grounded = false;
        playerMan = GetComponent<FighterPlayerManager>();
        rb = GetComponent<Rigidbody>();
        playerModel = transform.GetChild(0).gameObject;
        acceleration = accelerationWalk;
        //cam = playerMan.cam;

    }


    void FixedUpdate()
    {
        grounded = GroundCheck();

        Movement();
    }

    void Movement()
    {
        PlayerState state = playerMan.state;
        Vector3 dirOfPlayerInput = moveInput.y * playerMan.cam.transform.forward;
        dirOfPlayerInput += moveInput.x * playerMan.cam.transform.right;
        if (playerMan.anim.animator.GetBool("blocking") == true)
            dirOfPlayerInput = Vector3.zero;
        Vector3 vel = rb.linearVelocity;
        if (grounded)
        {
            if (playerMan.anim.rootAnimPlaying)
            {
                vel = playerMan.anim.rootMove / Time.deltaTime;

                vel = Vector3.ProjectOnPlane(vel, groundHit.normal).normalized * vel.magnitude;
                rb.linearVelocity = vel;
                
                //playerMan.anim.transform.localPosition = Vector3.zero;
                return;
            }

            dirOfPlayerInput = Vector3.ProjectOnPlane(dirOfPlayerInput, groundHit.normal);
            vel += acceleration * Time.deltaTime * dirOfPlayerInput.normalized;
            vel -= friction * Time.deltaTime * vel;
            vel = Vector3.ProjectOnPlane(vel, groundHit.normal);

            if (vel.magnitude < 1 && dirOfPlayerInput.magnitude == 0)
            {
                vel *= 0;
            }
            else
            {

                if (acceleration == accelerationRun)
                    state = PlayerState.Running;
            }
            playerMan.anim.animator.SetFloat("speedZ", Vector3.Dot(vel, transform.forward));
            playerMan.anim.animator.SetFloat("speedX", Vector3.Dot(vel, transform.right));
            if (Mathf.Abs(moveInput.y) < 0.25f && acceleration <= accelerationWalk && playerMan.cam.lockingOn)
                state = PlayerState.AuraFarmWalkHorizontal;
            else if (acceleration <= accelerationWalk)
                state = PlayerState.SlowWalkUp;
            if (moveInput.magnitude == 0)
                state = PlayerState.Idle;
            if (!playerMan.anim.animator.GetBool("blocking"))
                playerMan.state = state;
        }
        else
        {
            vel += Physics.gravity * Time.deltaTime;
            playerMan.anim.animator.SetFloat("yVel", vel.y);
        }
        rb.linearVelocity = vel;


        if (!playerMan.cam.lockingOn || acceleration == accelerationRun)
        {
            playerMan.anim.animator.SetFloat("speedZ", vel.magnitude);
            playerMan.anim.animator.SetFloat("speedX", 0);
            if (vel.magnitude != 0)
                transform.forward = Vector3.ProjectOnPlane(vel, Vector3.up).normalized;
        }
        else 
            transform.forward = Vector3.ProjectOnPlane(playerMan.cam.transform.forward, Vector3.up).normalized;


    }

    bool GroundCheck()
    {
        if (rb.linearVelocity.y > 0 && !grounded)
            return false;
        if (Physics.Raycast(transform.position + Vector3.up/2, -Vector3.up,out groundHit, grounded ? 0.65f : 0.5f, defaultMask))
        {
            Vector3 groundHitPoint = transform.position;
            groundHitPoint.y = groundHit.point.y;
            rb.MovePosition(groundHitPoint);
            return true;
        }
        return false;
    }
    public void UpdateMovementVal(Vector2 moveInputUpd)
    {
        if (playerMan.state == PlayerState.Dead)
            return;
        moveInput = moveInputUpd;
        if (playerMan.anim.animator.GetCurrentAnimatorStateInfo(0).normalizedTime > 1f && !playerMan.anim.animator.GetBool("blocking"))
            playerMan.anim.AnimationPlay("default", false, 0.1f);
    }

    public void Jump()
    {
        if (grounded && !playerMan.anim.rootAnimPlaying)
        {
            rb.linearVelocity += Vector3.up * 5f;
            grounded = false;
        }
    }

    public void Sprint(bool isHolding)
    {
        if (isHolding && acceleration != accelerationRun && !playerMan.anim.rootAnimPlaying)
        {
            Vector3 lookDir = moveInput.y * Vector3.ProjectOnPlane(playerMan.cam.transform.forward, Vector3.up).normalized;
            lookDir += moveInput.x * Vector3.ProjectOnPlane(playerMan.cam.transform.right, Vector3.up).normalized;
            if (lookDir.magnitude == 0)
                lookDir = transform.forward;
            transform.forward = lookDir;

            playerMan.anim.AnimationPlay("dodge", true);
            playerMan.anim.animator.SetFloat("speedZ", 3.6f);
            
            playerMan.state = PlayerState.Dodge;
        }
        acceleration = isHolding ? accelerationRun : accelerationWalk;
        
    }

}
