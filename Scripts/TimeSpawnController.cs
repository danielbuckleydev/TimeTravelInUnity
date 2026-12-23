using UnityEngine;
using System.Collections.Generic;

public interface ITimeSpawnable
{
    void OnPlaybackSpawn();
    void OnPlaybackDestroy();
}

public interface ISpawnTime
{
    void SetSpawnTime(float time);
}

public class TimeSpawnController : SingletonMonoBehaviour<TimeSpawnController>
{
    private class SpawnInstance
    {
        public GameObject Obj;
        public ITimeSpawnable TimeSpawnable;
        public float SpawnTime;
        public float DestroyTime = float.PositiveInfinity;
    }

    private List<SpawnInstance> instances = new List<SpawnInstance>();

    private float currentTime => TimeController.Instance.CurrentTime;

    void Update ()
    {
        if(!TimeController.Instance.IsInPast)
            return;

        foreach(SpawnInstance inst in instances)
        {
            if(currentTime > inst.DestroyTime || currentTime < inst.SpawnTime)
            {
                if(inst.Obj.activeInHierarchy)
                    PlaybackDestroy(inst);
            }
            else
            {
                if(!inst.Obj.activeInHierarchy)
                    PlaybackSpawn(inst);
            }
        }
    }

    public GameObject Spawn (GameObject prefab, Vector3 position, Quaternion rotation, Transform parent = null, float spawnTimeOverride = 0.0f)
    {
        GameObject obj = Instantiate(prefab, position, rotation, parent);
        float spawnTime = spawnTimeOverride > 0.0f ? spawnTimeOverride : currentTime;

        SpawnInstance inst = new SpawnInstance
        {
            Obj = obj,
            SpawnTime = spawnTime,
            TimeSpawnable = obj.GetComponent<ITimeSpawnable>()
        };

        instances.Add(inst);

        foreach(ISpawnTime iSpawnTime in obj.GetComponents<ISpawnTime>())
        {
            iSpawnTime.SetSpawnTime(spawnTime);
        }

        return obj;
    }

    public void DestroyGameObject (GameObject obj, float time = 0.0f)
    {
        SpawnInstance inst = instances.Find(x => x.Obj == obj);

        if(inst == null)
        {
            inst = new SpawnInstance
            {
                Obj = obj,
                TimeSpawnable = obj.GetComponent<ITimeSpawnable>()
            };

            instances.Add(inst);
        }

        inst.DestroyTime = currentTime + time;
        obj.SetActive(false);
    }

    void PlaybackSpawn (SpawnInstance inst)
    {
        inst.Obj.SetActive(true);
        inst.TimeSpawnable?.OnPlaybackSpawn();
    }

    void PlaybackDestroy (SpawnInstance inst)
    {
        inst.TimeSpawnable?.OnPlaybackDestroy();
        inst.Obj.SetActive(false);
    }
}
