using System;
using System.Linq;
using UnityEngine;

public enum GameState { Playing, Inventory, Paused }

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public GameState State { get; private set; } = GameState.Playing;

    public event Action<GameState> StateChanged;

    [SerializeField] private Item[] _items;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void SetState(GameState newState)
    {
        if (newState == State) return;

        State = newState;
        Time.timeScale = newState == GameState.Paused ? 0f : 1f;
        StateChanged?.Invoke(newState);
    }

    public Item GetItemById(int id) => Array.Find(_items, i => i.ItemId == id);
}