using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PuzzleManager : MonoBehaviour
{
    public static PuzzleManager Instance { get; private set; }

    // Puzzle data
    private string puzzleTopic;
    private int questionIndex;
    private int totalQuestions;
    private int currentStage = 1;
    private int selectedAnswer = -1;
    private int correctAnswers = 0;
    private List<Question> questionList = new List<Question>();

    // Button colors
    private Color COLOR_DEFAULT = new Color(0, 0.03257324f, 0.1320755f);
    private Color COLOR_SELECTED = new Color(1f, 1f, 1f);
    private Color COLOR_CORRECT = new Color(0, 1f, 0);
    private Color COLOR_WRONG = new Color(1f, 0, 0);

    [Header("Text")]
    public TMP_Text textQuestion;

    [Header("Buttons")]
    public Button btnAnswerA;
    public Button btnAnswerB;
    public Button btnAnswerC;
    public Button btnAnswerD;
    private Button[] answerButtons;

    [Header("Puzzle Types")]
    public string[] puzzleTypes;

    [Header("PuzzleUI")]
    public GameObject puzzleUI;

    // Data class for questions

    [System.Serializable]
    public class Question
    {
        public string question;
        public string[] answers;
        public int correctIndex;
    }

    // Data class for deserializing from json

    [System.Serializable]
    public class QuestionArrayWrapper
    {
        public Question[] questions;
    }

    private Question currentQuestion;

    // Create Instance OnAwake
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

    // Starts new puzzle with specific topic
    public void InitializePuzzle(string topic)
    {
        correctAnswers = 0;
        currentStage = 1;
        answerButtons = new Button[4] { btnAnswerA, btnAnswerB, btnAnswerC, btnAnswerD };
        LoadQuestionsFromJSON(topic);
        LoadNewQuestion();
        puzzleUI.SetActive(true);
    }

    // Loads the questions from the dedicated file
    void LoadQuestionsFromJSON(string topic)
    {
        TextAsset jsonText = Resources.Load<TextAsset>("Questions/" + topic);
        if (jsonText.text != null)
        {
            QuestionArrayWrapper wrapper = JsonUtility.FromJson<QuestionArrayWrapper>(jsonText.text);

            if (wrapper != null && wrapper.questions != null)
            {
                puzzleTopic = topic;
                questionList = new List<Question>(wrapper.questions);
                totalQuestions = questionList.Count;
                Debug.Log(totalQuestions + " questions loaded.");
            }
            else
            {
                Debug.LogError("Failed to deserialize");
            }
        }
        else
        {
            Debug.LogError("Failed to load from JSON");
        }
    }

    // Loads new question from question list
    void LoadNewQuestion()
    {
        selectedAnswer = -1;

        questionIndex = Random.Range(0, questionList.Count - 1);

        Debug.Log("Loading question " + questionIndex);

        // Updates UI with question data
        currentQuestion = questionList[questionIndex];
        textQuestion.text = currentQuestion.question;

        for (int i = 0; i < answerButtons.Length; i++)
        {
            answerButtons[i].interactable = true;
            answerButtons[i].GetComponentInChildren<TMP_Text>().text = currentQuestion.answers[i];
            answerButtons[i].image.color = COLOR_DEFAULT;
        }

        questionList.RemoveAt(questionIndex);       // Removes question from list to eliminate duplicates
    }

    // Updates UI to show selected answer
    public void OnAnswerSelected(int index)
    {
        selectedAnswer = index;

        for (int i = 0; i < answerButtons.Length; i++)
        {
            answerButtons[i].interactable = false;      // Makes answer buttons not clickable

            if (i == index)
            {
                answerButtons[i].image.color = COLOR_SELECTED;
            }
            else
            {
                answerButtons[i].image.color = COLOR_DEFAULT;
            }
        }

        StartCoroutine(LockAnswer());
    }

    // Checks if answer is correct and if puzzle ends
    public IEnumerator LockAnswer()
    {
        yield return new WaitForSeconds(0.5f);

        Debug.Log("Lock answer " + selectedAnswer);

        for (int i = 0; i < answerButtons.Length; i++)
        {
            // Changes button color based on if answer is wrong or correct
            if (i == currentQuestion.correctIndex)
            {
                answerButtons[i].image.color = COLOR_CORRECT;
            }
            else if (i == selectedAnswer)
            {
                answerButtons[i].image.color = COLOR_WRONG;
            }
        }

        if (selectedAnswer == currentQuestion.correctIndex)
        {
            correctAnswers++;
        }

        yield return new WaitForSeconds(1.0f);

        Debug.Log("Current stage: " + currentStage);

        // Checks if puzzle ends
        if (currentStage == totalQuestions)
        {
            puzzleUI.SetActive(false);
            GameManager.Instance.UpdatePuzzleInfo(puzzleTopic, correctAnswers);
            LocationManager.Instance.PuzzleEnd();
        } 
        else
        {
            currentStage++;
            LoadNewQuestion();
        }  
    }

    // Resets PuzzleManager Instance
    public void ResetInstance()
    {
        Debug.Log("Reseting PuzzleManager Instance");
        Destroy(gameObject);
    }
}
