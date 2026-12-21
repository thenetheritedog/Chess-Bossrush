using Unity.VisualScripting;
using UnityEngine;

public class AnimationManager : MonoBehaviour
{
    public bool rootAnimPlaying { get; private set; }

    public Animator animator { get; private set; }

    public Vector3 rootMove;
    public bool nextAttackAllowed;
    public Vector3 setRotation;

    FighterPlayerManager player;
    Enemy enemy;
    [SerializeField] Weapon weapon;
    [SerializeField] CapsuleCollider weaponCollider;

    
    void Start()
    {
        player = GetComponent<FighterPlayerManager>();
        if (player == null)
        {
            enemy = GetComponent<Enemy>();
            weapon = enemy.weapon;
        }
        else
            weapon = player.weapon;
        animator = GetComponent<Animator>();
        rootAnimPlaying = false;
        animator.applyRootMotion = false;
        weaponCollider = weapon.gameObject.GetComponent<CapsuleCollider>();
        weaponCollider.enabled = false;
    }

    
    public void AnimationPlay(string animation, bool root = false, float transition = 0f)
    {
        TurnOffCollider();
        setRotation = transform.forward;
        nextAttackAllowed = false;
        if (transition == 0f)
            animator.Play(animation);
        else
            animator.CrossFade(animation, transition);
        
        rootAnimPlaying = root;
        animator.applyRootMotion = root;
    }

    public void RemoveRootMotion()
    {
        rootAnimPlaying = false;
        animator.applyRootMotion = false;
    }
    public void TurnOnCollider()
    {

        weaponCollider.enabled = true;
    }

    public void TurnOffCollider()
    {

        weaponCollider.enabled = false;
        nextAttackAllowed = true;
    }
    public void OnAnimatorMove()
    {
        
        if (animator.deltaPosition.magnitude > 0)
        {
            transform.forward = setRotation;
            rootAnimPlaying = true;
            rootMove = animator.deltaPosition.magnitude * transform.forward;
            
        }
        else
            rootMove = Vector3.zero;
        
    }
}
