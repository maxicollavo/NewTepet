using System;
using System.Collections.Generic;
using UnityEngine;

public class OwlManager : MonoBehaviour
{
    [Serializable]
    public class OwlPathEntry
    {
        public OwlEvents owl;
    }

    [SerializeField] private List<OwlPathEntry> owls = new List<OwlPathEntry>();
    Dictionary<OwlEvents, bool> owlStates = new Dictionary<OwlEvents, bool>();
    public bool hasWon;
    public List<BoxCollider> colliders;
    [SerializeField] HieroglyficManager hieroglyficManager;

    private void Start()
    {
        foreach (var entry in owls)
        {
            if (entry.owl == null) continue;

            entry.owl.AnimFinishAction += CheckWinOnAnimFinish;
            owlStates[entry.owl] = false;
        }
    }

    private void OnDestroy()
    {
        foreach (var entry in owls)
        {
            if (entry.owl != null)
                entry.owl.AnimFinishAction -= CheckWinOnAnimFinish;
        }
    }

    private void CheckWinOnAnimFinish(OwlEvents events, int pos)
    {
        // Chequeo original de victoria de todos los búhos
        bool allOwlsCorrect = true;
        foreach (var entry in owls)
        {
            if (entry.owl != null && !entry.owl.IsInWinningPosition())
            {
                allOwlsCorrect = false;
                break;
            }
        }

        hasWon = allOwlsCorrect;

        if (hasWon)
        {
            Debug.Log("Todos los buhos ganaron");
            if (hieroglyficManager != null)
                hieroglyficManager.CheckPuzzleWin();
        }
    }

    public void DeactivateColliders()
    {
        foreach (var coll in colliders)
        {
            Debug.Log("Desactiva los colliders de los buhos");
            coll.enabled = false;
        }
    }
}