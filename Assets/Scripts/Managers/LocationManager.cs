using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LocationManager : MonoBehaviour
{
    public static LocationManager Instance { get; private set; }

    [Header("LocationData")]
    public Image backgroundUI;
    public Transform hotspotParent;
    public GameObject hotspotPrefab;
    public LocationSO defaultLocation;
    private LocationSO currentLocation;

    [Header("LocationLabel")]
    public GameObject locationLabelUI;
    public TMP_Text locationLabelText;

    [Header("DialogUI")]
    public GameObject dialogUI;
    public TMP_Text dialogText;

    // Creates Instance OnAwake
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Loads a new location
    public void LoadLocation(LocationSO location, LocationSO pastLocation = null)
    {
        currentLocation = location;

        if (backgroundUI == null || hotspotParent == null || hotspotPrefab == null)
        {
            Debug.LogError("LocationManager is missing required references!");
            return;
        }

        if (location == null)
        {
            Debug.LogError("LocationSO is null!");
            return;
        }

        if (location.backgroundImage != null)
        {
            backgroundUI.sprite = location.backgroundImage;
        }
        else
        {
            Debug.LogError("LocationSO is missing a background image!");
        }

        foreach (Transform child in hotspotParent)
        {
            Destroy(child.gameObject);      // Destroys all hotspots from the previous location
        }

        // Changes behaviour based on location type
        if (location is Corridor corridor)
        {
            GameManager.Instance.SaveCurrentLocation();

            locationLabelText.text = ("Piso " + corridor.floor);

            locationLabelUI.SetActive(true);

            // Updates UI with the corridor's hotspots
            if (corridor.hotspots != null)
            {
                RectTransform backgroundRectTransform = backgroundUI.GetComponent<RectTransform>();
                foreach (HotspotData hotspot in corridor.hotspots)
                {
                    GameObject newHotspot = Instantiate(hotspotPrefab, hotspotParent);
                    Image img = newHotspot.GetComponent<Image>();
                    if (img != null)
                    {
                        img.sprite = hotspot.hotspotMask;
                        img.alphaHitTestMinimumThreshold = 0.5f;
                    }
                    
                    RectTransform rectTransform = newHotspot.GetComponent<RectTransform>();
                    if (img.sprite != null)
                    {
                        rectTransform = backgroundRectTransform;
                    }

                    Button btn = newHotspot.GetComponent<Button>();
                    if (btn != null)
                    {
                        btn.onClick.AddListener(() => OnHotspotClicked(hotspot));       // Adds listeners for when hotspots are clicked
                    }
                }
            }
            else
            {
                Debug.LogWarning("LocationSO has no hotspots defined!");
            }
        }
        else if (location is Stairs stairs)
        {
            StartCoroutine(StairsLoad(stairs));
        }
        else if (location is Classroom classroom)
        {
            StartCoroutine(ClassroomLoad(classroom, pastLocation));
        }
        else
        {
            Debug.LogWarning("Location type not handled in LocationManager");
        }
    }

    // Loads location based on ID
    public void LoadLocationByID(string id)
    {
        var loc = LocationDatabase.Instance.GetLocationByID(id);
        Debug.Log(loc);
        if (loc != null)
        {
            LoadLocation(loc);
        }
        else
        {
            Debug.LogError("Failed to load location with ID: " + id);
        }
    }

    // Gets the ID of the current location
    public string GetCurrentLocationID()
    {
        return currentLocation != null ? currentLocation.id : null;
    }

    // Loads a new location when hotspot is clicked
    void OnHotspotClicked(HotspotData hotspot)
    {
        if (hotspot.linkedLocation != null)
        {
            if (hotspot.linkedLocation is Classroom classroom)
            {
                LoadLocation(hotspot.linkedLocation, currentLocation);      // Classrooms use a past location to go back to the corridor when classroom interaction is over
            }
            else
            {
                LoadLocation(hotspot.linkedLocation);
            }
        }
    }

    // Loads stairs transition
    IEnumerator StairsLoad(Stairs stairs)
    {
        yield return new WaitForSecondsRealtime(1.0f);
        LoadLocation(stairs.nextLocation);
    }

    // Loads classroom
    IEnumerator ClassroomLoad(Classroom classroom, LocationSO pastLocation = null)
    {
        if (classroom.isSpecialRoom)        // Checks room type
        {
            Debug.Log("Is special room");

            locationLabelUI.SetActive(false);

            yield return new WaitForSecondsRealtime(0.5f);

            if (classroom.roomID == 0)      // Failsafe check for special rooms
            {
                switch (classroom.specialID)    // Changes behaviour based on floor
                {
                    case 1:
                        // Sets classroom's next location as default location if there is no past location
                        if (pastLocation == null)
                        {
                            classroom.nextLocation = defaultLocation;
                        }
                        else
                        {
                            classroom.nextLocation = pastLocation;
                        }

                        dialogText.text = ("Aqui fica o Snack Bar do ISPGAYA. Podes usufruir de um serviço de refeições, e também usar o espaço para relaxar e conviver com outros alunos. " +
                            "Para isso tens disponível uma televisão e alguns jogos, como bilhar e matraquilhos.");

                        dialogUI.SetActive(true);

                        yield return new WaitUntil(() => Input.GetMouseButtonDown(0));

                        dialogUI.SetActive(false);

                        yield return new WaitForSecondsRealtime(0.2f);

                        LoadLocation(classroom.nextLocation, pastLocation);

                        break;
                    case 2:
                        // Sets classroom's next location as default location if there is no past location
                        if (pastLocation == null)
                        {
                            classroom.nextLocation = defaultLocation;
                        }
                        else
                        {
                            classroom.nextLocation = pastLocation;
                        }

                        if (!GameManager.Instance.currentSave.hasSeenIntro)
                        {
                            dialogText.text = ("Bem-vindo ao ISPGAYA! Através deste jogo vais poder navegar pelas instalações e descobrir algumas partes do ISPGAYA que poderás vir a usar no dia-a-dia. " +
                                "Aqui é a secretaria, podes vir aqui para esclarecer quaisquer dúvidas que tenhas sobre o funcionamento do ISPGAYA.");

                            dialogUI.SetActive(true);

                            yield return new WaitUntil(() => Input.GetMouseButtonDown(0));

                            dialogUI.SetActive(false);

                            yield return new WaitForSecondsRealtime(0.2f);

                            dialogText.text = ("Para tornar a tua descoberta mais interessante, alguns professores deixaram perguntas escritas nos quadros de " + PuzzleManager.Instance.puzzleTypes.Length + " salas. " +
                                "O teu objetivo é encontrá-las e responder às perguntas. No fim da tua visita vamos-te dizer quantas perguntas conseguiste acertar no total.");

                            dialogUI.SetActive(true);

                            yield return new WaitUntil(() => Input.GetMouseButtonDown(0));

                            dialogUI.SetActive(false);

                            yield return new WaitForSecondsRealtime(0.2f);

                            GameManager.Instance.UpdateIntro();

                            LoadLocation(classroom.nextLocation, pastLocation);
                        }
                        else
                        {
                            // Checks if puzzles have been finished
                            if (GameManager.Instance.currentSave.completedPuzzles < PuzzleManager.Instance.puzzleTypes.Length)
                            {
                                dialogText.text = ("Ainda não respondeste às perguntas de " + (PuzzleManager.Instance.puzzleTypes.Length - GameManager.Instance.currentSave.completedPuzzles) + " salas. " +
                                    "Continua a tua visita para as encontrares.");

                                dialogUI.SetActive(true);

                                yield return new WaitUntil(() => Input.GetMouseButtonDown(0));

                                dialogUI.SetActive(false);

                                yield return new WaitForSecondsRealtime(0.2f);

                                LoadLocation(classroom.nextLocation, pastLocation);
                            }
                            else
                            {
                                List<PuzzleSaveData> puzzleData = GameManager.Instance.currentSave.puzzleProgress;

                                int totalCorrectAnswers = 0;

                                foreach (PuzzleSaveData data in puzzleData)
                                {
                                    totalCorrectAnswers += data.correctAnswers;
                                }

                                Debug.Log("puzzle types: " + totalCorrectAnswers);

                                float score = ((float)totalCorrectAnswers / (PuzzleManager.Instance.puzzleTypes.Length * 5)) * 100;        // Percentage of correct answers

                                Debug.Log("score: " + score);

                                dialogText.text = ("Conseguiste encontrar todas as salas com perguntas e acabaste com " + score + "% de respostas corretas. " +
                                        "Esperamos que este resultado te ajude a saber quais as áreas em que te deves focar para ter maior sucesso nos teus estudos.");

                                dialogUI.SetActive(true);

                                yield return new WaitUntil(() => Input.GetMouseButtonDown(0));

                                dialogUI.SetActive(false);

                                yield return new WaitForSecondsRealtime(0.2f);

                                dialogText.text = ("Terminaste assim a tua visita ao ISPGAYA. Caso não tenhas conseguido explorar tudo ou queiras revisitar, podes sempre começar um novo jogo através do menu. " +
                                    "Esperamos ver-te em breve e obrigado por jogares!");

                                dialogUI.SetActive(true);

                                yield return new WaitUntil(() => Input.GetMouseButtonDown(0));

                                dialogUI.SetActive(false);

                                yield return new WaitForSecondsRealtime(0.2f);

                                GameManager.Instance.EndGame();
                            }
                        }
                        break;
                    case 3:
                        dialogText.text = ("Esta é a biblioteca do ISPGAYA. Aqui podes requisitar vários livros e materiais de estudo. " +
                            "Grande parte dos materiais de apoio recomendados pelos professores também se encontram aqui disponíveis.");

                        dialogUI.SetActive(true);

                        yield return new WaitUntil(() => Input.GetMouseButtonDown(0));

                        dialogUI.SetActive(false);

                        yield return new WaitForSecondsRealtime(0.2f);

                        LoadLocation(classroom.nextLocation, pastLocation);
                        break;
                    case 4:
                        yield return new WaitForSecondsRealtime(1.0f);

                        LoadLocation(classroom.nextLocation, pastLocation);
                        break;
                    case 5:
                        // Sets classroom's next location as default location if there is no past location
                        if (pastLocation == null)
                        {
                            classroom.nextLocation = defaultLocation;
                        }
                        else
                        {
                            classroom.nextLocation = pastLocation;
                        }

                        dialogText.text = ("Através da biblioteca tens acesso a uma área de estudo que te permite estudar em sossego e sem distrações. " +
                            "Nas secretárias desta área existem tomadas para que possas usar o teu portátil sem risco de ficar sem bateria.");

                        dialogUI.SetActive(true);

                        yield return new WaitUntil(() => Input.GetMouseButtonDown(0));

                        dialogUI.SetActive(false);

                        yield return new WaitForSecondsRealtime(0.2f);

                        LoadLocation(classroom.nextLocation, pastLocation);
                        break;
                    default:
                        Debug.LogError("Wrong room tagged as special");
                        break;
                }
            }
            else
            {
                Debug.LogError("Wrong room tagged as special");
            }
        }
        else
        {
            yield return new WaitForSecondsRealtime(0.5f);

            // Sets classroom's next location as default location if there is no past location
            if (pastLocation == null)
            {
                classroom.nextLocation = defaultLocation;
            }
            else
            {
                classroom.nextLocation = pastLocation;
            }

            Debug.Log("Is not special room");

            locationLabelText.text = ("Sala " + classroom.floor + "." + classroom.roomID);

            if (classroom.opensPuzzle)      // Different room behaviour if room opens puzzle
            {
                Debug.Log("Opens puzzle");

                if (!string.IsNullOrEmpty(classroom.topic))
                {
                    dialogText.text = ("Esta é a sala " + classroom.floor + "." + classroom.roomID + ". " +
                        "Parece que algum professor deixou perguntas no quadro por responder. Boa sorte!");

                    dialogUI.SetActive(true);

                    yield return new WaitUntil(() => Input.GetMouseButtonDown(0));

                    dialogUI.SetActive(false);

                    yield return new WaitForSecondsRealtime(0.2f);

                    PuzzleManager.Instance.InitializePuzzle(classroom.topic);       // Starts puzzle
                }
                else
                {
                    Debug.LogError("Puzzle topic not defined");
                }
            }
            else
            {
                Debug.Log("Doesn't open puzzle");

                dialogText.text = ("Esta é a sala " + classroom.floor + "." + classroom.roomID + ". " +
                    "Não há perguntas a responder nesta sala, continua à procura!");

                dialogUI.SetActive(true);

                yield return new WaitUntil(() => Input.GetMouseButtonDown(0));

                dialogUI.SetActive(false);

                yield return new WaitForSecondsRealtime(0.2f);

                LoadLocation(classroom.nextLocation);
            }
        }
    }

    // Updates room data after puzzle is finished
    public void PuzzleEnd()
    {
        if (currentLocation is Classroom classroom)
        {
            classroom.opensPuzzle = false;
            classroom.topic = null;
            LoadLocation(classroom.nextLocation);
        }
    }

    // Resets LocationManager Instance
    public void ResetInstance()
    {
        Debug.Log("Reseting LocationManager Instance");
        Destroy(gameObject);
    }
}