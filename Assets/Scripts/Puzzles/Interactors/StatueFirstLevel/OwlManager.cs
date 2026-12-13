using System;
using System.Collections.Generic;
using UnityEngine;

public class OwlManager : MonoBehaviour
{
    [Serializable]
    public class OwlPathEntry
    {
        public OwlEvents owl;
        public GameObject objetoPos0;
        public TrackerManager trackerManagerPos0;
        public GameObject objetoPos1;
        public TrackerManager trackerManagerPos1;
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

            entry.owl.AnimFinishAction += OnAnimFinish;
            owlStates[entry.owl] = false;

            // Ambos apagados al inicio
            if (entry.objetoPos0 != null) entry.objetoPos0.SetActive(false);
            if (entry.objetoPos1 != null) entry.objetoPos1.SetActive(false);
        }
    }

    private void OnDestroy()
    {
        foreach (var entry in owls)
        {
            if (entry.owl != null)
                entry.owl.AnimFinishAction -= OnAnimFinish;
        }
    }

    private void OnAnimFinish(OwlEvents events, int pos)
    {
        // Enciende el objeto correspondiente a la posición de ese búho y apaga el otro
        foreach (var entry in owls)
        {
            if (entry.owl == events)
            {
                if (entry.objetoPos0 != null && !entry.trackerManagerPos0.HasWon) entry.objetoPos0.SetActive(pos == 0);
                if (entry.objetoPos1 != null && !entry.trackerManagerPos1.HasWon) entry.objetoPos1.SetActive(pos == 1);
                break;
            }
        }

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