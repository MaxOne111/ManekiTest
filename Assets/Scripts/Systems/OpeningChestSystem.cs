using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using Zenject;
using Random = UnityEngine.Random;

public class OpeningChestSystem : MonoBehaviour
{
    [SerializeField] private KeyItem keyPrefab;
    
    [SerializeField] private Transform chestOpenPosition;
    [SerializeField] private Transform keysParent;
    
    [SerializeField] private ChestLockConfig lockConfig;
    
    private List<KeyItem> _keys = new List<KeyItem>();
    
    private Chest _chest;
    
    private int _currentKeys = 0;
    
    private Color _lockColor;

    private Camera _camera;
    
    private GameUI _gameUI;

    private SignalBus _signalBus;

    public int KeysNeeded => lockConfig.KeysNeeded;


    [Inject]
    private void Construct(SignalBus signalBus, GameUI gameUI)
    {
        _signalBus = signalBus;
        
        _gameUI = gameUI;
    }
    
    private void Awake()
    {
        _camera = Camera.main;
    }

    private void OnEnable()
    {
        ChestFactory.OnChestSpawned += InitChest;
    }

    public void InitChest(Chest chest)
    { 
        _chest = chest;
    }

    public void OpenChest()
    {
        int colorIndex = Random.Range(0, lockConfig.Colors.Length);
        
        _lockColor = lockConfig.Colors[colorIndex];
        
        _chest.SetLockMaterial(_lockColor);
        
        _chest.transform.localScale = Vector3.zero;
        
        _chest.transform.SetParent(chestOpenPosition);
        
        _chest.transform.localPosition = Vector3.zero;
        
        _chest.gameObject.SetActive(true);
        
        _chest.transform.DOScale(Vector3.one, 0.5f).SetEase(Ease.OutBack);
        
        GenerateKeys();
    }

    private void GenerateKeys()
    {
        foreach (Transform t in keysParent) Destroy(t.gameObject);
        _keys.Clear();
        
        List<Color> colorsList = new List<Color>();
        
        for (int i = 0; i < 3; i++)
            colorsList.Add(_lockColor);
        
        for (int i = 3; i < 36; i++)
        {
            Color randomColor;
            do
            {
                randomColor = lockConfig.Colors[Random.Range(0, lockConfig.Colors.Length)];
            }
            while (randomColor == _lockColor);

            colorsList.Add(randomColor);
        }
        
        for (int i = 0; i < colorsList.Count; i++)
        {
            int rnd = Random.Range(i, colorsList.Count);
            (colorsList[i], colorsList[rnd]) = (colorsList[rnd], colorsList[i]);
        }
        
        foreach (var color in colorsList)
        {
            KeyItem keyItem = Instantiate(keyPrefab, keysParent);
            keyItem.SetColor(color);
            keyItem.OnDropped += TryInsertKey;
            _keys.Add(keyItem);
        }
    }


    private void TryInsertKey(KeyItem key)
    {
        Ray ray = _camera.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            if (hit.collider.CompareTag("Lock"))
            {
                if (key.Color == _lockColor)
                {
                    _currentKeys++;
                    
                    _gameUI.CurrentKeysCount(lockConfig.KeysNeeded, _currentKeys);
                    
                    key.gameObject.SetActive(false);
                
                    if (_currentKeys >= lockConfig.KeysNeeded)
                        ChestOpened();
                }
                else 
                    key.ResetPosition();
            }
            else
                key.ResetPosition();
        }
        
        
    }

    private void ChestOpened()
    {
        _signalBus.Fire(new OnPlayerVictory());
        HideChest();
    }

    private void HideChest()
    {
        _chest.transform.DOScale(Vector3.zero, 0.5f).SetEase(Ease.Linear);
    }

    private void OnDisable()
    {
        ChestFactory.OnChestSpawned -= InitChest;
    }
}