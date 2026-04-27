using UnityEngine;
using Unity.Netcode;
using UnityEngine.UI;
using TMPro;


public class TitleScreenManager : MonoBehaviour
{
    public static TitleScreenManager instance;

    [Header("Menus")]
    [SerializeField] GameObject titleScreenMainMenu;
    [SerializeField] GameObject titleScreenLoadMenu;

    [Header("Buttons")]
    [SerializeField] Button mainMenuNewGameButton;
    [SerializeField] Button loadMenuReturnButton;
    [SerializeField] Button mainMenuLoadGameButton;
    [SerializeField] Button deleteCharacterPopUpConfirmButton;
    [SerializeField] Button selectedSaveLoadButton;
    [SerializeField] Button selectedSaveDeleteButton;
    [SerializeField] Button selectedSaveBackButton;

    [Header("Pop Ups")]
    [SerializeField] GameObject noCharacterSlotsPopUp;
    [SerializeField] Button noCharacterSlotsOkayButton;
    [SerializeField] GameObject deleteCharacterSlotPopUp;
    [SerializeField] GameObject selectedSavePopup;

    [Header("Save Slots")]
    public CharacterSlot currentSlectedSlot = CharacterSlot.NO_SLOT;

    [Header("Character Info")]
    [SerializeField] TextMeshProUGUI selectedCharacterNameText;
    [SerializeField] TextMeshProUGUI selectedTimePlayedText;



    private void Awake()
    {
        if(instance == null) { instance = this; }
        else { Destroy(gameObject); }
    }
    public void StartNetworkAsHost()
    {
        NetworkManager.Singleton.StartHost();
    }

    private void OnApplicationQuit()
    {
        if (NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening)
        {
            NetworkManager.Singleton.Shutdown();
        }
    }
    
    public void StartNewGame()
    {
        WorldSaveGameManager.instance.AttemptToCreateNewGame();
        
    }

    public void OpenLoadGameMenu()
    {
        titleScreenMainMenu.SetActive(false);
        titleScreenLoadMenu.SetActive(true);
        loadMenuReturnButton.Select();
    }
    public void CloaseLoadGameMenu()
    {
        titleScreenLoadMenu.SetActive(false);
        titleScreenMainMenu.SetActive(true);
        mainMenuLoadGameButton.Select();
    }
    public void DisplayNoFreeCharacterSlotsPopUp()
    {
        noCharacterSlotsPopUp.SetActive(true);
        noCharacterSlotsOkayButton.Select();
    }
    public void CloseNoFreeCharacterSlotsPopUp()
    {
        noCharacterSlotsPopUp?.SetActive(false);
        mainMenuNewGameButton.Select();
    }
    public void SelectCharacterSlot(CharacterSlot characterSlot)
    {
        currentSlectedSlot = characterSlot;
    }
    public void SelectNoSlot()
    {
        currentSlectedSlot = CharacterSlot.NO_SLOT;
    }
    public void AttemptToDeleteCharacterSlot()
    {
        if (currentSlectedSlot != CharacterSlot.NO_SLOT)
        {
            deleteCharacterSlotPopUp.SetActive(true);
            deleteCharacterPopUpConfirmButton.Select();
        }
    }
    public void DeleteCharacterSlot()
    {
        deleteCharacterSlotPopUp.SetActive(false);
        selectedSavePopup.SetActive(false);
        WorldSaveGameManager.instance.DeletGame(currentSlectedSlot);
        titleScreenLoadMenu.SetActive(false);
        titleScreenLoadMenu.SetActive(true);
        loadMenuReturnButton.Select();
        
    }
    public void CloseDeleteCharacterPopUp()
    {
        deleteCharacterSlotPopUp.SetActive(false);
        loadMenuReturnButton.Select();
    }

    public void OpenSelectedSavePopup()
    {
        if (currentSlectedSlot == CharacterSlot.NO_SLOT)
            return;

        CharacterSaveData data = GetCharacterDataFromSlot(currentSlectedSlot);

        if (data != null)
        {
            selectedCharacterNameText.text = data.characterName;
            //selectedTimePlayedText.text = data.timePlayed.ToString();
        }

        selectedSavePopup.SetActive(true);
    }
    public void CloseSelectedSavePopup()
    {
        selectedSavePopup.SetActive(false);
        SelectNoSlot();
        loadMenuReturnButton.Select();
    }
    public void LoadSelectedCharacter()
    {
        if (currentSlectedSlot == CharacterSlot.NO_SLOT)
            return;

        WorldSaveGameManager.instance.currentCharacterSlotBeingUsed = currentSlectedSlot;
        WorldSaveGameManager.instance.LoadGame();
    }
    private CharacterSaveData GetCharacterDataFromSlot(CharacterSlot slot)
    {
        switch (slot)
        {
            case CharacterSlot.CharacterSlot_01: return WorldSaveGameManager.instance.characterSlot01;
            case CharacterSlot.CharacterSlot_02: return WorldSaveGameManager.instance.characterSlot02;
            case CharacterSlot.CharacterSlot_03: return WorldSaveGameManager.instance.characterSlot03;
            case CharacterSlot.CharacterSlot_04: return WorldSaveGameManager.instance.characterSlot04;
            case CharacterSlot.CharacterSlot_05: return WorldSaveGameManager.instance.characterSlot05;
            case CharacterSlot.CharacterSlot_06: return WorldSaveGameManager.instance.characterSlot06;
            case CharacterSlot.CharacterSlot_07: return WorldSaveGameManager.instance.characterSlot07;
            case CharacterSlot.CharacterSlot_08: return WorldSaveGameManager.instance.characterSlot08;
            case CharacterSlot.CharacterSlot_09: return WorldSaveGameManager.instance.characterSlot09;
            case CharacterSlot.CharacterSlot_10: return WorldSaveGameManager.instance.characterSlot10;
            default: return null;
        }
    }
}
