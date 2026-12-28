using Unity.VisualScripting;
using UnityEngine;

public class AnimationManager : MonoBehaviour
{
    public bool rootAnimPlaying;
    public bool newAnimationPlaying;
    public bool nextAttackAllowed;
    public Animator animator { get; private set; }

    public Vector3 rootMove;
    
    public Vector3 setRotation;

 
    [SerializeField] Weapon weapon;
    [SerializeField] CapsuleCollider weaponCollider;

    
    void Start()
    {

        animator = GetComponent<Animator>();
        rootAnimPlaying = false;
        animator.applyRootMotion = false;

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
            Vector3 animatorRootForward = animator.rootRotation * Vector3.forward;
            Vector3 rootMoveRot = setRotation * Vector3.Dot(animatorRootForward, animator.deltaPosition);
            rootMoveRot += new Vector3(-setRotation.z, setRotation.y, setRotation.x)
                * Vector3.Dot(new Vector3(-animatorRootForward.z, animatorRootForward.y, animatorRootForward.x), animator.deltaPosition);
            rootMove = rootMoveRot;
        }
        else
            rootMove = Vector3.zero;
        
    }
}
