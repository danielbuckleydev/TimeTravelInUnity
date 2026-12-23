using UnityEngine;

[RequireComponent(typeof(ParticleSystem))]
public class ParticleTimeSync : MonoBehaviour, ISpawnTime
{
    [SerializeField] private int simulationsPerSecond = 50;
    [SerializeField] private bool randomSeed = true;

    private float simulationRate;
    private float lastSimulateTime;

    private ParticleSystem particle;
    private float startTime;

    private float currentTime => TimeController.Instance.CurrentTime;

    void OnEnable ()
    {
        if(particle && TimeController.Instance)
            particle.Simulate(currentTime - startTime);
    }

    void Start ()
    {
        particle = GetComponent<ParticleSystem>();
        particle.Stop();

        // In order to simulate our particle, we cannot use random seed.
        particle.useAutoRandomSeed = false;

        if(randomSeed)
            particle.randomSeed = (uint)(Random.value * uint.MaxValue);

        simulationRate = 1.0f / simulationsPerSecond;
    }

    void Update ()
    {
        if(Time.unscaledTime - lastSimulateTime > simulationRate || simulationsPerSecond <= 0)
        {
            lastSimulateTime = Time.unscaledTime;
            particle.Simulate(currentTime - startTime, true, true);
        }
    }

    public void SetSpawnTime (float time)
    {
        startTime = time;
    }
}

