using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

public class ParticlePool : MonoBehaviour
{
    [SerializeField] List<ParticlePoolPrefab> particlePrefabs;
    [Tooltip("This is the pool size for each particle individually")]
    [SerializeField] GameObject emptyGO;

    List<Queue<GameObject>> particlesQueues = new();
    Dictionary<GameObject, Queue<GameObject>> prefabToDictionary = new();

    void Start()
    {
        for (int i = 0; i < particlePrefabs.Count; i++)
        {
            particlesQueues.Add(new Queue<GameObject>());
            prefabToDictionary.Add(particlePrefabs[i].prefab, particlesQueues[i]);
            CreateInstancesOfParticles(particlePrefabs[i]);
        }
   }

    void CreateInstancesOfParticles(ParticlePoolPrefab particlePoolPrefab)
    {
        for (int i = 0; i < particlePoolPrefab.amountToSpawn; i++)
        {
            GameObject particle = Instantiate(particlePoolPrefab.prefab);
            particle.SetActive(false);
            //For organisation in hierarchy
            particle.transform.SetParent(emptyGO.transform);

            ParticleInfo particleInfo = particle.AddComponent<ParticleInfo>();
            particleInfo.prefab = particlePoolPrefab.prefab;

            prefabToDictionary[particlePoolPrefab.prefab].Enqueue(particle);
        }
    }

    public GameObject SpawnParticle(GameObject particlePrefab)
    {
        bool isIncluded = false;
        foreach(ParticlePoolPrefab particlePoolPrefab in particlePrefabs)
        {
            if(particlePoolPrefab.prefab != particlePrefab) continue;
            isIncluded = true;
            break;
        }
        if(!isIncluded)
        {
            Debug.LogWarning("The particle you tried to spawn isn't included in the particles list!");
            return null;
        }

        Queue<GameObject> particleQueue = prefabToDictionary[particlePrefab];
        if(particleQueue.Count == 0)
        {
            Debug.LogWarning($"The particle queue for {particlePrefab.name} particles has ran out of capacity!");
            GameObject particleGO = Instantiate(particlePrefab);
            particleGO.transform.SetParent(emptyGO.transform);
            return particleGO;
        }

        GameObject particle = particleQueue.Dequeue();
        particle.SetActive(true);

        return particle;
    }

    IEnumerator CountdownToDespawnParticle(GameObject particle, float delay)
    {
        yield return new WaitForSeconds(delay);

        if(!particle.TryGetComponent(out ParticleInfo particleInfo))
        {
            Debug.Log("The particle you tried to despawns wasn't a particle!", particle);
            yield break;
        }
        particle.SetActive(false);
        prefabToDictionary[particleInfo.prefab].Enqueue(particle);
    }

    public void DespawnParticle(GameObject particle, float delay = 0f)
    {
        StartCoroutine(CountdownToDespawnParticle(particle, delay));
    }
}