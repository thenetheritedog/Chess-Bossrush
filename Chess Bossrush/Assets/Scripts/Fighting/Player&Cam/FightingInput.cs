using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class FightingInput : MonoBehaviour
{

    FighterPlayerManager playerManager;
    void Start()
    {
        playerManager = GetComponent<FighterPlayerManager>();


        Cursor.lockState = CursorLockMode.Locked;
    }

    public void OnLook(InputValue inputVal)
    {
        if (playerManager == null)
            return;
        playerManager.cam.MoveCamera(inputVal.Get<Vector2>());
    }

    public void OnMove(InputValue inputVal) 
    {
        playerManager.move.UpdateMovementVal(inputVal.Get<Vector2>());
    }

    public void OnJump(InputValue inputVal)
    {
        if (inputVal.Get<float>() > 0.5f && playerManager.state != PlayerState.Dead)
            playerManager.move.Jump();
    }

    public void OnAttack(InputValue inputVal)
    {
        if (playerManager.move.grounded && playerManager.state != PlayerState.Dead)
            playerManager.AttackBehavior();
    }

    public void OnSprint(InputValue inputVal)
    {
        if (playerManager.state != PlayerState.Dead)
            playerManager.move.Sprint(inputVal.Get<float>() > 0.5f);
    }

    public void OnMenu(InputValue inputVal)
    {
        SceneManager.LoadScene(0);
    }

    public void OnLockOn(InputValue inputVal)
    {
        playerManager.cam.SetUpLockOn();
    }

    public void OnBlock(InputValue inputVal)
    {
        playerManager.Parry(inputVal.Get<float>() > 0.5f);
    }

    public void OnPrevious(InputValue inputVal)
    {
        if (Time.timeScale == 1f)
            Time.timeScale = 60f;
        else
            Time.timeScale = 1f;
        if (Timer.timerInstance.stopTime && playerManager.state != PlayerState.Dead && FindAnyObjectByType<Enemy>().currentState != EnemyBaseState.Dead)
            Timer.timerInstance.StopTimer();
    }
    public void OnNext(InputValue inputVal)
    {
        if (playerManager.state == PlayerState.Dead || FindAnyObjectByType<Enemy>().currentState == EnemyBaseState.Dead)
            return;
        Timer.timerInstance.StopTimer();
        Time.timeScale = 1f;
    }
}
