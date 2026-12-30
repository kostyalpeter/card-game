using UnityEngine;

public class PlayerAnim : MonoBehaviour
{
    public Damaging damaging;
    Vector3 defaultScale;
    Animator animator;
    int idleState;

    void Awake()
    {
        defaultScale = transform.localScale;
        animator = GetComponent<Animator>();
    }

    void OnEnable()
    {
        ResetFacing();
    }

    void LateUpdate()
    {
        if (animator == null || animator.runtimeAnimatorController == null || animator.IsInTransition(0))
        {
            return;
        }

        int currentState = animator.GetCurrentAnimatorStateInfo(0).fullPathHash;
        if (idleState == 0)
        {
            idleState = currentState;
        }
        else if (currentState == idleState)
        {
            ResetFacing();
        }
    }

    void ResetFacing()
    {
        Vector3 scale = transform.localScale;
        scale.x = defaultScale.x;
        transform.localScale = scale;
    }

    public void TurnPlayer()
    {
        Vector3 scale = transform.localScale;
        scale.x = -scale.x;
        transform.localScale = scale;
    }

    public void Damage()
    {
        damaging.Damage();
    }

    public void AnimEnd()
    {
        DoubleClick.CoolDown = false;
        Damaging.Asd = true;
    }
}