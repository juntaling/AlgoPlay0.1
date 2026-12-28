using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class WordsGrid : MonoBehaviour
{
    public GameData currentGameData;
    public GameObject gridSquarePrefab;
    public AlphabetData alphabetData;

    public float squareOffset;
    [FormerlySerializedAs("topPosiotion")]
    public float topPosition;

    private readonly List<GameObject> squareList = new List<GameObject>();

    private void Start()
    {
        if (SpawnGridSquares())
        {
            SetSquaresPosition();
        }
    }

    private bool SpawnGridSquares()
    {
        if (currentGameData == null || currentGameData.selectedBoardData == null)
        {
            Debug.LogError("WordsGrid requires GameData with a selected BoardData asset.", this);
            return false;
        }

        if (alphabetData == null)
        {
            Debug.LogError("WordsGrid requires an AlphabetData asset.", this);
            return false;
        }

        if (alphabetData.AlphabetNormal == null ||
            alphabetData.AlphabetHighlighted == null ||
            alphabetData.AlphabetWrong == null)
        {
            Debug.LogError("The AlphabetData asset must have all letter lists initialized.", alphabetData);
            return false;
        }

        if (gridSquarePrefab == null)
        {
            Debug.LogError("WordsGrid requires a grid square prefab.", this);
            return false;
        }

        if (Camera.main == null)
        {
            Debug.LogError("WordsGrid requires a camera tagged MainCamera to size the grid.", this);
            return false;
        }

        var prefabRenderer = gridSquarePrefab.GetComponent<SpriteRenderer>();
        if (prefabRenderer == null || prefabRenderer.sprite == null)
        {
            Debug.LogError("The grid square prefab must have a SpriteRenderer with a sprite.", gridSquarePrefab);
            return false;
        }

        var boardData = currentGameData.selectedBoardData;
        if (boardData.Columns <= 0 || boardData.Rows <= 0 ||
            boardData.Board == null || boardData.Board.Length != boardData.Columns)
        {
            Debug.LogError("The selected board has invalid dimensions or does not match its column count.", boardData);
            return false;
        }

        var squareScale = GetSquareScale(new Vector3(1.5f, 1.5f, 1.5f));
        for (var columnIndex = 0; columnIndex < boardData.Board.Length; columnIndex++)
        {
            var boardRow = boardData.Board[columnIndex];
            if (boardRow == null || boardRow.Row == null || boardRow.Row.Length != boardData.Rows)
            {
                Debug.LogError($"Board column {columnIndex} does not match the configured row count.", boardData);
                return false;
            }

            foreach (var squareLetter in boardRow.Row)
            {
                var normalLetterData = alphabetData.AlphabetNormal.Find(data =>
                    data != null && data.letter == squareLetter);
                var selectedLetterData = alphabetData.AlphabetHighlighted.Find(data =>
                    data != null && data.letter == squareLetter);
                var correctLetterData = alphabetData.AlphabetWrong.Find(data =>
                    data != null && data.letter == squareLetter);

                if (normalLetterData == null || normalLetterData.image == null ||
                    selectedLetterData == null || selectedLetterData.image == null ||
                    correctLetterData == null || correctLetterData.image == null)
                {
                    Debug.LogError($"Alphabet data is missing a required sprite for letter '{squareLetter}'.", alphabetData);
                    return false;
                }

                var squareObject = Instantiate(gridSquarePrefab, transform);
                var gridSquare = squareObject.GetComponent<GridSquare>();
                if (gridSquare == null)
                {
                    Destroy(squareObject);
                    Debug.LogError("The grid square prefab must have a GridSquare component.", gridSquarePrefab);
                    return false;
                }

                squareObject.transform.localScale = squareScale;
                gridSquare.SetSprite(normalLetterData, selectedLetterData, correctLetterData);
                squareList.Add(squareObject);
            }
        }

        return squareList.Count > 0;
    }

    private void SetSquaresPosition()
    {
        var boardData = currentGameData.selectedBoardData;
        var squareRenderer = squareList[0].GetComponent<SpriteRenderer>();
        var squareRect = squareRenderer.sprite.rect;
        var squareScale = squareList[0].transform.localScale;
        var cellWidth = (squareRect.width * squareScale.x + squareOffset) * 0.01f;
        var cellHeight = (squareRect.height * squareScale.y + squareOffset) * 0.01f;
        var startPosition = GetFirstSquarePosition(cellWidth, cellHeight);

        for (var index = 0; index < squareList.Count; index++)
        {
            var column = index / boardData.Rows;
            var row = index % boardData.Rows;
            squareList[index].transform.position = new Vector3(
                startPosition.x + cellWidth * column,
                startPosition.y - cellHeight * row,
                transform.position.z);
        }
    }

    private Vector2 GetFirstSquarePosition(float cellWidth, float cellHeight)
    {
        var boardData = currentGameData.selectedBoardData;
        var boardWidth = (boardData.Columns - 1) * cellWidth;
        var boardHeight = (boardData.Rows - 1) * cellHeight;

        return new Vector2(
            transform.position.x - boardWidth / 2f,
            transform.position.y + boardHeight / 2f);
    }

    private Vector3 GetSquareScale(Vector3 defaultScale)
    {
        var finalScale = defaultScale;
        const float adjustment = 0.01f;

        while (ShouldScaleDown(finalScale))
        {
            finalScale.x -= adjustment;
            finalScale.y -= adjustment;

            if (finalScale.x <= 0f || finalScale.y <= 0f)
            {
                return new Vector3(adjustment, adjustment, finalScale.z);
            }
        }

        return finalScale;
    }

    private bool ShouldScaleDown(Vector3 targetScale)
    {
        var boardData = currentGameData.selectedBoardData;
        var spriteRect = gridSquarePrefab.GetComponent<SpriteRenderer>().sprite.rect;
        var cellWidth = (spriteRect.width * targetScale.x + squareOffset) * 0.01f;
        var cellHeight = (spriteRect.height * targetScale.y + squareOffset) * 0.01f;
        var boardHalfWidth = boardData.Columns * cellWidth / 2f;
        var boardHalfHeight = boardData.Rows * cellHeight / 2f;
        var camera = Camera.main;

        if (camera == null)
        {
            return false;
        }

        return boardHalfWidth > GetHalfScreenWidth() ||
               transform.position.y + boardHalfHeight > topPosition;
    }

    private float GetHalfScreenWidth()
    {
        var camera = Camera.main;
        var height = camera.orthographicSize * 2f;
        var width = height * camera.aspect;
        return width / 2f;
    }
}
