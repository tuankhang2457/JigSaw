using NUnit.Framework;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEditorInternal;
using UnityEngine;
using System.Collections.Generic;
public class GameManager : MonoBehaviour
{
   static public GameManager instance;

    [Header("Level")]
    public int CurrentLevelIdx = 1;

    public MissingPieceLevel[] levels; 
    

    [Header("prefabs")]

    public GameObject PiecePrefab; // prefab cua cac manh ghep
    [Header("parents")]

    public Transform PieceParent; //chua vi tri manh ghep duoc tao ra

    [Header("BoardArea")]

    public Transform BoardArea; //chua vi tri manh ghep hien thi ben trong

    [Header("TrayArea")]
    public Transform TrayArea; // chua vi tri manh ghep trong khay
    public float TraySpaceX;    

    private Sprite[] puzzleSprites; // chua cac manh ghep sau khi cat anh nho

    private int col, row;

    private List<MissingPieceDrag> dragPieces = new List<MissingPieceDrag>();
    private float BoardScale = 1f; // bien luu ty le cho anh khop voi board

    private void Awake()
    {
        if (GameManager.instance != null) return;
        GameManager.instance = this;
    }

    private void Start()
    {
        CurrentLevelIdx = PlayerPrefs.GetInt("CurrentLevelIdx", 0); // lay level hien tai tu PlayerPrefs, neu chua co thi mac dinh la 0
        LoadLevel(CurrentLevelIdx);
    }

    protected void LoadLevel(int levelIdx)
    {
        CurrentLevelIdx = levelIdx;

        if(levelIdx < 0 ||levelIdx >= levels.Length)
        {
            Debug.LogError("Invalid level index: " + levelIdx);
            return;
        }
        MissingPieceLevel level = levels[levelIdx];
        col = level.col;
        row = level.row;
        puzzleSprites = CreatePuzzlePiece(level.puzzleImage, col, row);
        if(puzzleSprites == null || puzzleSprites.Length == 0)
        {
            Debug.LogError("Failed to create puzzle pieces for level: " + levelIdx);
            return;
        }
        SpawnPuzzlePieceOnBoard();
    }

    private Sprite[] CreatePuzzlePiece(Texture2D puzzleImage, int col, int row)
    {
        if (puzzleImage == null)
        {
            Debug.LogError("Puzzle image is null.");
            return null;
        }
        int pieceCount = col * row;
        Sprite[] pieces = new Sprite[pieceCount];
        float pieceWidth = (float)puzzleImage.width / col;
        float pieceHeight = (float)puzzleImage.height / row;
        int index = 0;
        for (int y = 0; y < row; y++)
        {
            for (int x = 0; x < col; x++)
            {
                float xPos = x * pieceWidth;
                float yPos = puzzleImage.height - (y + 1) * pieceHeight;
                Rect rect = new Rect(xPos, yPos, pieceWidth, pieceHeight); // tao hinh chu nhat de cat anh
                pieces[index] = Sprite.Create(puzzleImage, rect, new Vector2(0.5f, 0.5f),146.5f); //tao sprite tu hinh chu nhat vua tao
                index++;
            }
        }
        return pieces; // tra ve mang cac manh ghep duoc cat ra tu anh goc
    }

    private void SpawnPuzzlePieceOnBoard()
    {
        if(puzzleSprites == null || puzzleSprites.Length == 0)
        {
            Debug.LogError("No puzzle pieces to spawn.");
            return;
        }

        float pieceWidth = puzzleSprites[0].bounds.size.x;// lay chieu rong cua manh ghep dau tien de tinh toan vi tri
        float pieceHeight = puzzleSprites[0].bounds.size.y;// lay chieu cao cua manh ghep dau tien de tinh toan vi tri

        for (int i = 0;i < puzzleSprites.Length; i++)
        {
            Vector3 correctPosition = GetPiecePosition(i,pieceWidth, pieceHeight); // tinh toan vi tri dung cua manh ghep tren board
            Vector3 startPosition = GetTrayPosition(i);// tinh toan vi tri ban dau cua manh ghep trong khay
            GameObject piece = Instantiate(PiecePrefab,PieceParent);
            piece.transform.localScale = Vector3.one * BoardScale;// dat ty le cua manh ghep
            piece.transform.position = startPosition;// dat vi tri dung cua manh ghep tren board

            SpriteRenderer sr = piece.GetComponent<SpriteRenderer>();
            if(sr == null)
            {
                sr = piece.AddComponent<SpriteRenderer>();
            }

            sr.sprite = puzzleSprites[i];// gan sprite cho manh ghep
            sr.sortingOrder = 10;// dat thu tu ve cua manh ghep de hien thi tren board

            BoxCollider2D collider2D = piece.GetComponent<BoxCollider2D>();// lay BoxCollider2D cua manh ghep, neu chua co thi them vao
            if (collider2D == null)
            {
                collider2D = piece.AddComponent<BoxCollider2D>();
            }
            collider2D.offset = Vector2.zero;
            collider2D.size = puzzleSprites[i].bounds.size;

            MissingPieceDrag drag = piece.GetComponent<MissingPieceDrag>();
            if(drag == null)
            {
                drag = piece.AddComponent<MissingPieceDrag>();
            }
            drag.SetUp(startPosition, correctPosition);
            dragPieces.Add(drag);
        }

    }

    public Vector3 GetPiecePosition(int idx,float w,float h)
    {
         int  rows = idx / col;//tinh hang cua manh ghep
        int columns = idx % col;//tinh cot cua manh ghep
        Vector3 centerPosition = BoardArea ? BoardArea.position : Vector3.zero;//lay vi tri tam cua board
        float x = centerPosition.x + (columns - (col - 1) / 2f) * w;//tinh vi tri x cua manh ghep
        float y = centerPosition.y + ((row - 1) / 2f - rows) * h;//tinh vi tri y cua manh ghep
        return new Vector3(x, y, 0f);//tra ve vi tri cua manh ghep
    }

    private void ClearBoard()
    {
        if(PieceParent != null)
        {
            foreach(Transform child in PieceParent)
            {
                Destroy(child.gameObject);
            }
        }
    }

    private Vector3 GetTrayPosition(int idx)
    {
        if (TrayArea == null)
        {
            Debug.LogError("TrayArea is not assigned.");
            return Vector3.zero;
        }
        Vector3 centorPositon = TrayArea ? TrayArea.position : new Vector3(0f, -4f, 0f);//lay vi tri tam cua khay
        int total = puzzleSprites.Length;//tinh tong so manh ghep
        float totalWidth = (total - 1) * TraySpaceX;//tinh tong chieu rong cua cac manh ghep trong khay
        float startX = centorPositon.x - totalWidth / 2f;//tinh vi tri x cua manh ghep dau tien trong khay
        float x = startX + idx * TraySpaceX;//tinh vi tri x cua manh ghep trong khay
        float y = centorPositon.y;//tinh vi tri y cua manh ghep trong khay
        return new Vector3(x, y, 0f);
    }
}
