using Unity.VisualScripting;
using UnityEngine;

public class AnimationManager : MonoBehaviour
{
    public bool rootAnimPlaying { get; private set; }

    public Animator animator { get; private set; }

    public Vector3 rootMove;

    FighterPlayerManager player;
    Enemy enemy;
    Weapon weapon;

    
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
    }

    
    public void AnimationPlay(string animation, bool root = false, float transition = 0f)
    {
        TurnOffCollider();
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
        weapon.GetComponent<Collider>().enabled = true;
    }

    public void TurnOffCollider()
    {
        weapon.GetComponent<Collider>().enabled = false;
    }
    public void OnAnimatorMove()
    {
        if (animator.deltaPosition.magnitude > 0)
        {
            rootAnimPlaying = true;
            rootMove = animator.deltaPosition;
        }
        else
            rootMove = Vector3.zero;
        
    }
}
