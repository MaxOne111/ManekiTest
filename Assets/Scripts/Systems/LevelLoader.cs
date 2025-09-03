using UnityEngine;

public class LevelLoader : MonoBehaviour
{
    [SerializeField] private ObstacleFactory[] roads;
    [SerializeField] private RoadConfig[] configs;

    private void Start()
    {
        for (int i = 0; i < roads.Length && i < configs.Length; i++)
            roads[i].Init(configs[i]);
    }
}