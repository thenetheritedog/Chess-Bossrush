using UnityEngine;

public class GiveAnimValues : StateMachineBehaviour
{
    [SerializeField] bool removeRootMotion;
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (animator.GetComponent<AnimationManager>() != null)
        {
            if (removeRootMotion)
                animator.GetComponent<AnimationManager>().RemoveRootMotion();
            animator.rootPosition = Vector3.zero;
        }
        if (animator.GetComponent<Enemy>() != null)
            animator.GetComponent<Enemy>().RemoveRootMotion();

        animator.SetBool("attacks", false);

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
