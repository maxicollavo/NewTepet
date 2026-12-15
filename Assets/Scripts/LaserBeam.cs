using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class LaserBeam : MonoBehaviour
{
    [SerializeField] GameObject player;
    private GameObject closestWp;
    private bool isTeleported;

    [SerializeField] LineRenderer lineRenderer;
    [SerializeField] GameManager gm;
    [SerializeField] Camera playerCamera;
    [SerializeField] Transform laserSpawn;

    [SerializeField] AudioSource tpRealSound;
    [SerializeField] AudioSource tpDarkSound;

    public List<Transform> realTP = new List<Transform>();
    public List<Transform> upsideTP = new List<Transform>();
    public int tpCounter;
    public bool playerOnUpside;

    public static LaserBeam Instance { get; private set; }

    private void Awake()
    {
        Instance = this;
    }

    void ActivatePower()
    {
        switch (gm.state)
        {
            case PowerStates.OnLaser:
                break;
            case PowerStates.OnDimension:
                NewTeleport();
                break;
            default:
                break;
        }
    }

    void NewTeleport()
    {
        StartCoroutine(TeleportCooldown());

        var currentPos = player.transform.position;

        Vector3 newPos = new Vector3(currentPos.x, currentPos.y, currentPos.z + (isTeleported ? -50 : 50));

        Transform closestWp = null;
        float closestDistance = Mathf.Infinity;

        foreach (var wp in GameManager.Instance.TPWaypoints)
        {
            float distance = Vector3.Distance(newPos, wp.transform.position);

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestWp = wp.transform;
            }
        }

        if (closestWp != null)
        {
            player.transform.position = closestWp.position;
        }
        else
        {
            player.transform.position = newPos;
        }

        isTeleported = !isTeleported;

        StartCoroutine(ResetTeleporting());
    }

    IEnumerator ResetTeleporting()
    {
        yield return new WaitForSeconds(0.2f);
    }

    void TeleportPlayer()
    {
        StartCoroutine(TeleportCooldown());

        if (!playerOnUpside)
        {
            transform.parent.position = upsideTP[tpCounter].position;
            tpRealSound.Play();
        }
        else
        {
            transform.parent.position = realTP[tpCounter].position;
            tpDarkSound.Play();
        }

        playerOnUpside = !playerOnUpside;
    }

    IEnumerator TeleportCooldown()
    {
        yield return new WaitForSeconds(1f);
    }
}
