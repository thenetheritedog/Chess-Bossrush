using UnityEngine;

public class GiveAnimValues : StateMachineBehaviour
{
    [SerializeField] bool removeRootMotion;
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (animator.GetComponent<AnimationManager>() != null)
        {
            AnimationManager animationManager = animator.GetComponent<AnimationManager>();
            if (removeRootMotion)
                animationManager.RemoveRootMotion();
            animator.rootPosition = Vector3.zero;
            animationManager.nextAttackAllowed = false;
            animationManager.newAnimationPlaying = true;
        }


        animator.ResetTrigger("attacking");

    }

    // OnStateUpdate is called on each Update frame between OnStateEnter and OnStateExit callbacks
    //override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    //{
    //    
    //}

    // OnStateExit is called when a transition ends and the state machine finishes evaluating this state
    //override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    //{
    //    
    //}

    // OnStateMove is called right after Animator.OnAnimatorMove()
    //override public void OnStateMove(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    //{
    //    if (animator.GetComponent<AnimationManager>() != null)
    //    {
            
    //    }
    //}

    // OnStateIK is called right after Animator.OnAnimatorIK()
    //override public void OnStateIK(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    //{
    //    // Implement code that sets up animation IK (inverse kinematics)
    //}
}
