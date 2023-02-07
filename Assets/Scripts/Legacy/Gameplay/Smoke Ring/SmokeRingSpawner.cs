using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SmokeRingSpawner : MonoBehaviour
{
    [SerializeField] private SmokeRing smokeRingPrefab = null;

    [SerializeField] private int count = 3;
    [SerializeField] private float radius = 5;
    [SerializeField] private Vector2 multiplier = Vector2.one;

    private SmokeRing[] smokeRings = null;

    private EndWindow endWindow = null;

    private void Awake()
    {
        endWindow = FindObjectOfType<EndWindow>();
    }

    private void OnEnable()
    {
        endWindow.OnGameContinued += DoSmoke;
    }

    private void OnDisable()
    {
        endWindow.OnGameContinued -= DoSmoke;
    }

    private void Start()
    {
        Generate();
    }

    private void Generate()
    {
        smokeRings = new SmokeRing[count];

        Vector3[] positions = GetPositions();

        for (int i = 0; i < positions.Length; i++)
        {
            var e = Instantiate(smokeRingPrefab, transform);
            e.Hide();
            e.transform.localPosition = positions[i];
            smokeRings[i] = e;
        }
    }

    private void DoSmoke()
    {
        var smokeRoutine = SmokeRoutine();
        StartCoroutine(smokeRoutine);
    }

    private IEnumerator SmokeRoutine()
    {
        for (int i = 0; i < smokeRings.Length; i++)
        {
            var e = smokeRings[i];

            e.Appear();
        }

        yield return new WaitForSeconds(0.8f);

        for (int i = 0; i < smokeRings.Length; i++)
        {
            var e = smokeRings[i];

            e.Hide();
        }
    }

    private Vector3[] GetPositions()
    {
        Vector3[] positions = new Vector3[count];

        float stepSize = 360f / count;

        for (int i = 0; i < count; i++)
        {
            float angle = i * stepSize * Mathf.Deg2Rad;
            Vector3 pos = Vector3.zero;
            pos.x = Mathf.Sin(angle) * radius * multiplier.x;
            pos.y = Mathf.Cos(angle) * radius * multiplier.y;

            positions[i] = pos;
        }

        return positions;
    }

    private void OnDrawGizmos()
    {
        Vector3[] positions = GetPositions();

        for (int i = 0; i < positions.Length; i++)
        {
            Gizmos.DrawWireSphere(positions[i], 1);
        }
    }
}
