using System;
using UnityEngine;

public class ActorAnimator : MonoBehaviour
{
    public Animator animator;
    public LineRenderer[] footEffects;

    public void Initialize(Animator animator)
    {
        this.animator = animator;
    }

    public void PlayAnimation(Enums.ActorAnimationType animationType)
    {
        if (animationType == Enums.ActorAnimationType.Attack)
        {
            animator.SetTrigger(animationType.ToString());
        }
        else
        {
            animator.SetBool(animationType.ToString(), true);
        }
    }

    public void StopAnimation(Enums.ActorAnimationType animationType)
    {
        animator.SetBool(animationType.ToString(), false);
    }

    public void FootEffectOn()
    {
        foreach (var f in footEffects)
        {
            f.enabled = true;
        }
    }

    public void FootEffectOff()
    {
        foreach (var f in footEffects)
        {
            f.enabled = false;
        }
    }
}