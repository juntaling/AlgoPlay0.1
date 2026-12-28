using System;
using UnityEngine;

[Serializable]
public class Question
{
    [TextArea]
    public string questionText;

    public string[] answerChoices;
    public int correctAnswerIndex;
}
