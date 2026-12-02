using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public class AlbumScript : MonoBehaviour
{
    [SerializeField] private GameObject _emptyMessage;
    private readonly List<FishSO> _tankFish = new();
    private TankSO _currentTank;


    private const int _fishPerPage = 6;
    public int _currentPage = 1;
    private int _tankFirstPage = 1;
    private int _tankLastPage = 10;
    private int _totalPages = 10;
    private List<int> _tanksFirstPages;

    [SerializeField] private TMP_Text _pageNumber;
    [SerializeField] private AlbumPanel[] _albumPanels;
    [SerializeField] private FishLorePanel _lorePanel;

    [Header("Tabs")]
    // One tab per tank, in TankType order. The current tank's tab is raised above the others.
    [SerializeField] private RectTransform[] _tabs;
    [SerializeField] private float _tabRaisedY = -5f;
    [SerializeField] private float _tabLoweredY = -10f;

    private void Awake()
    {
        foreach (AlbumPanel panel in _albumPanels)
        {
            panel.Clicked += fish => _lorePanel.Show(fish);
        }
        _tanksFirstPages = new();
        _tanksFirstPages.AddRange(
            TankDatabase.instance.tankSOs.Select(x => Mathf.CeilToInt(x.fishes.Count / (float)_fishPerPage))
            );
        _totalPages = _tanksFirstPages.Sum();
        for (int i = _tanksFirstPages.Count - 1; i >= 0; i--)
        {
            int sum = 0;
            for (int j = 0; j < i; j++)
            {
                sum += _tanksFirstPages[j];
            }
            _tanksFirstPages[i] = sum + 1;
        }
    }

    public void SetTank(int tankIndex)
    {
        _currentPage = _tanksFirstPages[tankIndex];

        ChangeTank(tankIndex);

        // update screen
        SetPageNumberText();
        RefreshView();
    }
    public void ChangeTank(int tankIndex)
    {
        List<TankSO> tanks = TankDatabase.instance.tankSOs;
        _currentTank = tanks[tankIndex];

        // Load this tanks fish
        _tankFish.Clear();
        _tankFish.AddRange(_currentTank.fishes);

        _tankFirstPage = _tanksFirstPages[tankIndex];
        _tankLastPage = _tankFirstPage + Mathf.Max(1, Mathf.CeilToInt(_tankFish.Count / (float)_fishPerPage)) - 1;

        bool isEmpty = _tankFish.Count == 0;
        if (_emptyMessage != null)
        {
            _emptyMessage.SetActive(isEmpty);
        }
        foreach (AlbumPanel panel in _albumPanels)
        {
            panel.gameObject.SetActive(!isEmpty);
        }

        UpdateTabs(tankIndex);
    }

    private void UpdateTabs(int activeTankIndex)
    {
        if (_tabs == null)
        {
            return;
        }
        for (int i = 0; i < _tabs.Length; i++)
        {
            if (_tabs[i] == null)
            {
                continue;
            }
            Vector2 position = _tabs[i].anchoredPosition;
            position.y = i == activeTankIndex ? _tabRaisedY : _tabLoweredY;
            _tabs[i].anchoredPosition = position;
        }
    }

    private void OnEnable()
    {
        FishCollection.FishDiscovered += OnFishDiscovered;
        Localization.OnLanguageChanged += RefreshView;
        SetTank((int)TankDatabase.instance.activeTank.type);
    }

    private void OnDisable()
    {
        FishCollection.FishDiscovered -= OnFishDiscovered;
        Localization.OnLanguageChanged -= RefreshView;
    }

    private void OnFishDiscovered()
    {
        RefreshView();
    }

    private void SetPageNumberText()
    {
        _pageNumber.text = _currentPage.ToString() + "/" + _totalPages.ToString();
    }

    public void SetNextPage()
    {
        if (_currentPage < _tankLastPage)
        {
            ++_currentPage;
            SetPageNumberText();
            RefreshView();
        }
        else if (_currentPage < _totalPages)
        {
            ++_currentPage;
            ChangeTank((int)_currentTank.type + 1);
            SetPageNumberText();
            RefreshView();
        }
    }

    public void SetPreviousPage()
    {
        if (_currentPage > _tankFirstPage)
        {
            --_currentPage;
            SetPageNumberText();
            RefreshView();
        }
        else if (_currentPage > 1)
        {
            --_currentPage;
            ChangeTank((int)_currentTank.type - 1);
            SetPageNumberText();
            RefreshView();
        }
    }

    private void RefreshView()
    {
        int pageStartIndex = (_currentPage - _tanksFirstPages[(int)_currentTank.type]) * _fishPerPage;

        for (int i = 0; i < _albumPanels.Length; i++)
        {
            int fishIndex = pageStartIndex + i;

            // prevents from accessing fish not in database

            if (fishIndex >= _tankFish.Count)
            {
                _albumPanels[i].gameObject.SetActive(false);
                continue;
            }
            _albumPanels[i].gameObject.SetActive(true);

            // show fish only if player obtained
            if (FishCollection.IsDiscovered(_currentTank.type, fishIndex))
            {
                _albumPanels[i].SetFish(TankDatabase.instance.tankSOs[(int)_currentTank.type].fishes[fishIndex]);
            }
            else
            {
                _albumPanels[i].SetFish(TankDatabase.instance.tankSOs[(int)_currentTank.type].fishes[fishIndex]);
                _albumPanels[i].SetUndiscovered();
            }
        }
    }
}
