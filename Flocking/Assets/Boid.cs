using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Boid : MonoBehaviour
{

    public FlockManager manager;

    private Vector3 velocity;
    private Vector3 acceleration;

    private List<GameObject> trailObjects = new List<GameObject>();
    private float trailTimer = 0f;

    // Start is called before the first frame update
    void Start()
    {
        velocity = new Vector3(Random.Range(-1f, 1f),
            Random.Range(-1f, 1f),
            Random.Range(-1f, 1f)
        ).normalized;
    }

    // Update is called once per frame
    void Update()
    {
        if (manager.boundsContainment)
        {
            ApplyBounds();
        }

        CalculateFlockingForces();

        MoveBoid();

        HandleTrails();
    }

    void CalculateFlockingForces()
    {

        if (manager.enableWandering)
        {
            Vector3 wanderForce = Wander() * manager.wanderWeight;
            acceleration += wanderForce;
        }

        if (manager.enableAlignment)
        {
            Vector3 alignment = CalculateAlignment() * manager.alignmentWeight;
            acceleration += alignment;
        }

        if (manager.enableCohesion)
        {
            Vector3 cohesion = CalculateCohesion() * manager.cohesionWeight;
            acceleration += cohesion;
        }

        if (manager.enableSeparation) {
            Vector3 separation = CalculateSeparation() * manager.separationWeight;
            acceleration += separation;
        }

    }

    void MoveBoid()
    {
        velocity += acceleration * Time.deltaTime;

        float speed = velocity.magnitude;

        if (speed > manager.maxSpeed)
        {
            velocity = velocity.normalized * manager.maxSpeed;
        }

        if (speed < manager.minSpeed)
        {
            velocity = velocity.normalized * manager.minSpeed;
        }

        transform.position += velocity * Time.deltaTime;

        acceleration = Vector3.zero;

        if (velocity.sqrMagnitude > 0.0001f)
        {
            transform.rotation = Quaternion.LookRotation(velocity);
        }
    }

    Collider[] FindNeighbors(float radius)
    {
        return Physics.OverlapSphere(transform.position, radius);
    }

    Vector3 CalculateSeparation()
    {
        Vector3 separationForce = Vector3.zero;
        Collider[] neighbors = FindNeighbors(manager.separationRadius);

        foreach (var neighborCollider in neighbors)
        {
            if (neighborCollider.gameObject != this.gameObject)
            {
                Vector3 directionToNeighbor = transform.position - neighborCollider.transform.position;
                separationForce += directionToNeighbor.normalized / directionToNeighbor.magnitude;
            }
        }
        return separationForce;
    }

    Vector3 CalculateAlignment()
    {
        Vector3 alignmentForce = Vector3.zero;
        int neighborCount = 0;
        Collider[] neighbors = FindNeighbors(manager.perceptionRadius);

        foreach (var neighborCollider in neighbors)
        {
            if (neighborCollider.gameObject != this.gameObject)
            {
                Boid neighborBoid = neighborCollider.GetComponent<Boid>();
                if (neighborBoid != null)
                {
                    alignmentForce += neighborBoid.velocity;
                    neighborCount++;
                }
            }
        }

        if (neighborCount == 0)
        {
            return Vector3.zero;
        }

        alignmentForce /= neighborCount;
        return alignmentForce.normalized;
    }

    Vector3 CalculateCohesion()
    {
        Vector3 cohesionForce = Vector3.zero;
        Vector3 centerOfMass = Vector3.zero;
        int neighborCount = 0;
        Collider[] neighbors = FindNeighbors(manager.perceptionRadius);
        foreach (var neighborCollider in neighbors)
        {
            if (neighborCollider.gameObject != this.gameObject)
            {
                centerOfMass += neighborCollider.transform.position;
                neighborCount++;
            }
        }
        if (neighborCount == 0)
        {
            return Vector3.zero;
        }
        centerOfMass /= neighborCount;
        cohesionForce = (centerOfMass - transform.position).normalized;
        return cohesionForce;
    }

    void ApplyBounds()
    {
        Vector3 steer = Vector3.zero;

        if (transform.position.x > manager.spawnBounds.x)
            steer.x = -manager.boundDamping;
        else if (transform.position.x < -manager.spawnBounds.x)
            steer.x = manager.boundDamping;

        if (transform.position.y > manager.spawnBounds.y)
            steer.y = -manager.boundDamping;
        else if (transform.position.y < -manager.spawnBounds.y)
            steer.y = manager.boundDamping;

        if (transform.position.z > manager.spawnBounds.z)
            steer.z = -manager.boundDamping;
        else if (transform.position.z < -manager.spawnBounds.z)
            steer.z = manager.boundDamping;

        if (steer != Vector3.zero)
        {
            acceleration += steer;
        }

    }

    Vector3 Wander()
    {
        Vector3 randomVector = new Vector3(
            Random.Range(-1f, 1f),
            Random.Range(-1f, 1f),
            Random.Range(-1f, 1f)
        );

        return randomVector.normalized;
    }

    public void Scatter()
    {
        Vector3 dir = Random.insideUnitSphere.normalized;

        float burstSpeed = manager.maxSpeed * 2f;

        velocity = dir * burstSpeed;
    }

    void HandleTrails()
    {
        if (!manager.enableTrails)
        {
            if (trailObjects.Count > 0)
            {
                foreach (var trail in trailObjects)
                {
                    if (trail != null) Destroy(trail);
                }
                trailObjects.Clear();
            }
            return;
        }
        if (manager.trailPrefab == null)
            return;

        trailTimer+= Time.deltaTime; ;
        if (trailTimer >= manager.trailSpawnInterval)
        {
            trailTimer = 0f;

            GameObject trailPoint = Instantiate(manager.trailPrefab, transform.position, Quaternion.identity);

            trailObjects.Add(trailPoint);

            if (trailObjects.Count > manager.maxTrailPoints)
            {
                GameObject oldTrail = trailObjects[0];
                trailObjects.RemoveAt(0);
                if (oldTrail != null) Destroy(oldTrail);
            }
        }
    }
    void OnDestroy()
    {
        foreach (var obj in trailObjects)
        {
            if (obj != null) Destroy(obj);
        }
        trailObjects.Clear();
    }
}
