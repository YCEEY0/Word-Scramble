using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace Word_Scramble
{
    public partial class IndexForm : Form
    {
        private const string wordsTextFile = "words.txt";
        private List<string> failedAttempts = new List<string>();
        private List<string> wordList = new List<string>();
        private int attemptsCount = 0;
        private int guessedWordsCount = 0;
        private string currentWord = "";

        public IndexForm()
        {
            InitializeComponent();
        }

        private void IndexForm_Load(object sender, EventArgs e)
        {
            GetAllWords();
            GenerateNewWord();
        }

        private void GetAllWords()
        {
            using (StreamReader reader = new StreamReader(wordsTextFile))
            {
                while (!reader.EndOfStream)
                {
                    wordList.Add(reader.ReadLine());
                }
            }
        }

        private void GenerateNewWord()
        {
            Random random = new Random();
            int index = random.Next(0, wordList.Count);
            currentWord = wordList[index];
            ResetGameInfo();
        }

        private void ResetGameInfo()
        {
            attemptsCount = 0;
            failedAttempts.Clear();
            labelScrambledWord.Text = ScrambleWord(currentWord);
            UpdateLabels();
        }

        private string ScrambleWord(string word)
        {
            char[] characters = word.ToCharArray();
            Random random = new Random();

            for (int n = characters.Length - 1; n > 0; n--)
            {
                int k = random.Next(n + 1);
                (characters[n], characters[k]) = (characters[k], characters[n]);
            }

            return new string(characters);
        }

        private void buttonCheck_Click(object sender, EventArgs e)
        {
            CheckTheWord();
            UpdateLabels();
        }

        private void buttonSkip_Click(object sender, EventArgs e)
        {
            GenerateNewWord();
            UpdateLabels();
        }

        private void CheckTheWord()
        {
            string input = textBoxInput.Text.Trim().ToLower();

            if (string.IsNullOrEmpty(input))
                return;

            if (input == currentWord)
            {
                SuccessfulAttempt();
            }
            else
            {
                UnsuccessfulAttempt(input);
            }
        }

        private void SuccessfulAttempt()
        {
            guessedWordsCount++;
            labelGuessedCount.Text = guessedWordsCount.ToString();
            wordList.Remove(currentWord);
            MessageBox.Show("Correct! Well done!", "Success");
            GenerateNewWord();
        }

        private void UnsuccessfulAttempt(string input)
        {
            attemptsCount++;
            failedAttempts.Add(input);
            labelAttemptsCount.Text = attemptsCount.ToString();

            if (attemptsCount > 9)
            {
                MessageBox.Show($"Too many attempts! The word was: {currentWord}", "Moving On");
                GenerateNewWord();
            }
        }

        private void UpdateLabels()
        {
            labelAttemptsCount.Text = attemptsCount.ToString();
            textBoxFailedAttempts.Text = string.Join(Environment.NewLine, failedAttempts);
            textBoxInput.Clear();
            textBoxInput.Focus();
        }
    }
}