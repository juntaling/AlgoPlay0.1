using UnityEditor;
using UnityEditorInternal;
using UnityEngine;

[CustomEditor(typeof(BoardData))]
public class BoardDataDrawer : Editor
{
    private SerializedProperty timeInSeconds;
    private SerializedProperty columns;
    private SerializedProperty rows;
    private SerializedProperty board;
    private SerializedProperty searchingWords;
    private ReorderableList searchingWordsList;
    private Vector2 boardScrollPosition;
    private GUIStyle cellTextFieldStyle;

    private void OnEnable()
    {
        timeInSeconds = serializedObject.FindProperty("timeInSeconds");
        columns = serializedObject.FindProperty("Columns");
        rows = serializedObject.FindProperty("Rows");
        board = serializedObject.FindProperty("Board");
        searchingWords = serializedObject.FindProperty("SearchingWords");

        searchingWordsList = new ReorderableList(
            serializedObject,
            searchingWords,
            true,
            true,
            true,
            true);
        searchingWordsList.drawHeaderCallback = rect =>
            EditorGUI.LabelField(rect, "Searching Words");
        searchingWordsList.drawElementCallback = (rect, index, isActive, isFocused) =>
        {
            var element = searchingWords.GetArrayElementAtIndex(index);
            rect.y += 2;
            rect.height = EditorGUIUtility.singleLineHeight;
            EditorGUI.PropertyField(
                rect,
                element.FindPropertyRelative("word"),
                GUIContent.none);
        };
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        EditorGUILayout.PropertyField(timeInSeconds);

        EditorGUI.BeginChangeCheck();
        var newColumns = EditorGUILayout.IntField("Columns", columns.intValue);
        var newRows = EditorGUILayout.IntField("Rows", rows.intValue);
        if (EditorGUI.EndChangeCheck())
        {
            columns.intValue = Mathf.Max(0, newColumns);
            rows.intValue = Mathf.Max(0, newRows);
            ResizeBoard();
        }


        EditorGUILayout.Space();
        searchingWordsList.DoLayoutList();

        EditorGUILayout.Space();
        DrawBoard();

        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("Convert to Uppercase"))
        {
            ConvertToUppercase();
        }

        if (GUILayout.Button("Clear Board"))
        {
            ClearBoard();
        }

        if (GUILayout.Button("Fill Empty Cells"))
        {
            FillEmptyCellsWithRandomLetters();
        }
        EditorGUILayout.EndHorizontal();

        serializedObject.ApplyModifiedProperties();
    }

    private void ResizeBoard()
    {
        board.arraySize = columns.intValue;

        for (var columnIndex = 0; columnIndex < board.arraySize; columnIndex++)
        {
            var boardRow = board.GetArrayElementAtIndex(columnIndex);
            boardRow.FindPropertyRelative("Size").intValue = rows.intValue;
            boardRow.FindPropertyRelative("Row").arraySize = rows.intValue;
        }
    }

    private void DrawBoard()
    {
        if (columns.intValue == 0 || rows.intValue == 0)
        {
            EditorGUILayout.HelpBox(
                "Set Columns and Rows to values greater than zero to edit the board.",
                MessageType.Info);
            return;
        }

        if (board.arraySize != columns.intValue)
        {
            EditorGUILayout.HelpBox(
                "Board data does not match the column count. Change Columns to rebuild the board.",
                MessageType.Warning);
            return;
        }

        boardScrollPosition = EditorGUILayout.BeginScrollView(boardScrollPosition);
        EditorGUILayout.BeginHorizontal();

        if (cellTextFieldStyle == null)
        {
            cellTextFieldStyle = new GUIStyle(EditorStyles.textField)
            {
                alignment = TextAnchor.MiddleCenter
            };
        }

        for (var columnIndex = 0; columnIndex < board.arraySize; columnIndex++)
        {
            EditorGUILayout.BeginVertical(GUILayout.Width(30));

            var cells = board.GetArrayElementAtIndex(columnIndex)
                .FindPropertyRelative("Row");
            for (var rowIndex = 0; rowIndex < cells.arraySize; rowIndex++)
            {
                var cell = cells.GetArrayElementAtIndex(rowIndex);
                var character = EditorGUILayout.TextField(
                    cell.stringValue,
                    cellTextFieldStyle,
                    GUILayout.Width(28),
                    GUILayout.Height(22));
                if (character.Length > 1)
                {
                    character = character.Substring(character.Length - 1, 1);
                }

                cell.stringValue = character;
            }

            EditorGUILayout.EndVertical();
        }

        EditorGUILayout.EndHorizontal();
        EditorGUILayout.EndScrollView();
    }

    private void ConvertToUppercase()
    {
        for (var columnIndex = 0; columnIndex < board.arraySize; columnIndex++)
        {
            var cells = board.GetArrayElementAtIndex(columnIndex)
                .FindPropertyRelative("Row");
            for (var rowIndex = 0; rowIndex < cells.arraySize; rowIndex++)
            {
                var cell = cells.GetArrayElementAtIndex(rowIndex);
                cell.stringValue = (cell.stringValue ?? string.Empty).ToUpperInvariant();
            }
        }

        for (var index = 0; index < searchingWords.arraySize; index++)
        {
            var word = searchingWords.GetArrayElementAtIndex(index)
                .FindPropertyRelative("word");
            word.stringValue = (word.stringValue ?? string.Empty).ToUpperInvariant();
        }
    }

    private void ClearBoard()
    {
        for (var columnIndex = 0; columnIndex < board.arraySize; columnIndex++)
        {
            var cells = board.GetArrayElementAtIndex(columnIndex)
                .FindPropertyRelative("Row");
            for (var rowIndex = 0; rowIndex < cells.arraySize; rowIndex++)
            {
                cells.GetArrayElementAtIndex(rowIndex).stringValue = string.Empty;
            }
        }
    }

    private void FillEmptyCellsWithRandomLetters()
    {
        const string letters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";

        for (var columnIndex = 0; columnIndex < board.arraySize; columnIndex++)
        {
            var cells = board.GetArrayElementAtIndex(columnIndex)
                .FindPropertyRelative("Row");
            for (var rowIndex = 0; rowIndex < cells.arraySize; rowIndex++)
            {
                var cell = cells.GetArrayElementAtIndex(rowIndex);
                if (string.IsNullOrEmpty(cell.stringValue))
                {
                    var index = Random.Range(0, letters.Length);
                    cell.stringValue = letters[index].ToString();
                }
            }
        }
    }
}
