using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using DG.Tweening;

public class UIChooseLevel : UICanvas
{
    [Header("ScrollView Setup")]
    public Transform levelButtonContainer;
    public GameObject levelButtonPrefab;

    [Header("Buttons")]
    public Button backButton;

    private List<GameObject> spawnedButtons = new List<GameObject>();
    private bool hasInitialized = false;

    void Start()
    {
        Debug.Log("UIChooseLevel START được gọi!");
        
        // Setup button back
        if (backButton != null)
        {
            backButton.onClick.RemoveAllListeners();
            backButton.onClick.AddListener(OnBackButtonClicked);
        }

        // Khởi tạo lần đầu
        if (!hasInitialized)
        {
            hasInitialized = true;
            Debug.Log("UIChooseLevel Start - Khởi tạo lần đầu");
            
            // TEST: Gọi luôn RefreshLevelButtons sau 0.5s
            DOVirtual.DelayedCall(0.5f, () => 
            {
                Debug.Log("START - Tự động gọi RefreshLevelButtons");
                RefreshLevelButtons();
            });
        }
    }
    
    // THÊM HÀM TEST NÀY
    void Update()
    {
        // BẤM PHÍM SPACE ĐỂ TEST TẠO BUTTON
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Debug.Log("BẤM SPACE - Gọi RefreshLevelButtons thủ công");
            RefreshLevelButtons();
        }
    }

    public override void Setup()
    {
        base.Setup();
        
        if (backButton != null)
        {
            backButton.onClick.RemoveAllListeners();
            backButton.onClick.AddListener(OnBackButtonClicked);
        }

        Debug.Log("UIChooseLevel Setup called");
    }

    public override void Open()
    {
        base.Open();
        
        Debug.Log("UIChooseLevel Open called");
        
        // Đợi 1 frame để đảm bảo UI đã hiện hoàn toàn
        DOVirtual.DelayedCall(0.05f, () => 
        {
            RefreshLevelButtons();
        });
    }

    public void RefreshLevelButtons()
    {
        Debug.Log("=== BẮT ĐẦU REFRESH LEVEL BUTTONS ===");
        
        // Kiểm tra LevelManager
        if (LevelManager.Instance == null)
        {
            Debug.LogError("LevelManager.Instance là NULL!");
            return;
        }

        // Kiểm tra Container
        if (levelButtonContainer == null)
        {
            Debug.LogError("levelButtonContainer chưa được gán!");
            return;
        }

        // Kiểm tra Prefab
        if (levelButtonPrefab == null)
        {
            Debug.LogError("levelButtonPrefab chưa được gán!");
            return;
        }

        // Xoá tất cả button cũ
        foreach (GameObject btn in spawnedButtons)
        {
            if (btn != null) Destroy(btn);
        }
        spawnedButtons.Clear();
        Debug.Log("Đã xoá các button cũ");

        int totalLevels = LevelManager.Instance.GetTotalLevels();
        Debug.Log($"Tổng số level: {totalLevels}");

        if (totalLevels == 0)
        {
            Debug.LogError("Không có level nào trong LevelDatabase! Kiểm tra LevelManager và LevelDatabase ScriptableObject!");
            return;
        }

        // Tạo button mới
        for (int i = 0; i < totalLevels; i++)
        {
            GameObject btnObj = Instantiate(levelButtonPrefab, levelButtonContainer);
            btnObj.SetActive(true); // Đảm bảo button được bật
            
            // ĐẢM BẢO CANVASGROUP ALPHA = 1 (HIỆN)
            CanvasGroup cg = btnObj.GetComponent<CanvasGroup>();
            if (cg != null)
            {
                cg.alpha = 1f;
                cg.interactable = true;
                cg.blocksRaycasts = true;
            }
            
            LevelButton levelBtn = btnObj.GetComponent<LevelButton>();

            if (levelBtn != null)
            {
                levelBtn.Setup(i);
                Debug.Log($"Đã tạo Level Button {i + 1} tại vị trí: {btnObj.transform.position}");
            }
            else
            {
                Debug.LogError($"Button {i} không có component LevelButton!");
            }

            spawnedButtons.Add(btnObj);
        }

        Debug.Log($"✅ ĐÃ TẠO {totalLevels} LEVEL BUTTONS THÀNH CÔNG!");
        Debug.Log($"Container có {levelButtonContainer.childCount} children");
    }

    private void OnBackButtonClicked()
    {
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayVFXSound(1);
        }

        UIManager.Instance.CloseUI<UIChooseLevel>(0.5f);
        UIManager.Instance.OpenUI<UIhome>();
    }
}