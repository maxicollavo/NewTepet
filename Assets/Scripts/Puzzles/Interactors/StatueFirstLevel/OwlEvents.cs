using System;
using UnityEngine;

public class OwlEvents : MonoBehaviour
{
    [SerializeField] private StatueManager manager;
    [SerializeField] private HieroglyficManager hieroManager;
    [SerializeField] private CatOnWin catOnWin;
    public Action<OwlEvents, int> AnimFinishAction;

    [SerializeField] private bool isFirstWinPos;
    [SerializeField] private int winningPosition;
    private int currentPosition = -1;

    private bool firstInteract = true;

    public bool IsInWinningPosition()
    {
        return currentPosition == winningPosition;
    }

    public void ColliderCallback()
    {
        if (firstInteract)
        {
            if (isFirstWinPos)
            {
                currentPosition = 0;
                AnimFinishAction?.Invoke(this, currentPosition);
            }

            firstInteract = false;
        }

        if (hieroManager != null && hieroManager.hasWonPuzzle) return;
        if (catOnWin != null && catOnWin.HasWon) return;

        Debug.Log("activa collider");
        manager.SetCollider();
    }

    public void FirstCallback()
    {
        Debug.Log("Se llama al primer callback");
        currentPosition = 0;
        AnimFinishAction?.Invoke(this, currentPosition);
    }

    public void SecondCallback()
    {
        Debug.Log("Se llama al segundo callback");
        currentPosition = 1;
        AnimFinishAction?.Invoke(this, currentPosition);
    }
}