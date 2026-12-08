using System.Runtime.InteropServices.WindowsRuntime;
using UnityEngine;
using UnityEngine.InputSystem.Composites;

public class MissingPieceDrag : MonoBehaviour
{
    public Vector3 startPosition;// vi tri ban dau cua manh ghep

    public Vector3 correctPosition;// vi tri dung cua manh ghep tren board

    public Vector3 offset;// khoang cach giua vi tri chuot va manh ghep khi keo

    public float snapDistance = 0.5f;// khoang cach toi da de snap manh ghep vao vi tri dung tren board

    private bool isDragging = false;

    private bool isPlaced = false;

    private Camera camera;// camera chinh cua scene

    private SpriteRenderer spriteRenderer;// SpriteRenderer cua manh ghep
    private Collider2D collider2D;// Collider2D cua manh ghep

    private int normalOrder;// thu tu ve binh thuong cua manh ghep

    private int dragOrder = 10;// thu tu ve khi keo manh ghep

    private void Awake()
    {
        camera = Camera.main;
        spriteRenderer = GetComponent<SpriteRenderer>();
        collider2D = GetComponent<Collider2D>();
    }

    public void SetUp(Vector3 startPos,Vector3 correctPos)
    {
        startPosition = startPos;
        correctPosition = correctPos;
        transform.position = startPosition;

        if(spriteRenderer != null)
        {
            normalOrder = spriteRenderer.sortingOrder;
        }
    }

    private void Update()
    {
        if (isPlaced) return;// neu manh ghep da duoc dat dung thi khong cho keo nua
        if(Input.GetMouseButtonDown(0))
        {
            Vector3 mousePos = GetMouseWorldPosition();// lay vi tri chuot trong the gioi 2D
            MissingPieceDrag topPiece = GetTopPieceUnderMouse(mousePos);// lay manh ghep tren cung duoi chuot)
            if(topPiece == this)
            {
                if (!isDragging)
                {
                    offset = transform.position - mousePos;// tinh khoang cach giua vi tri chuot va manh ghep khi keo
                    isDragging = true;
                    spriteRenderer.sortingOrder = dragOrder;// tang thu tu ve khi keo manh ghep len tren cung
                }
                transform.position = mousePos + offset;// cap nhat vi tri manh ghep theo vi tri chuot
            }
        }
        if(Input.GetMouseButton(0) && isDragging)
        {
            Vector3 mousePos = GetMouseWorldPosition();
            transform.position = mousePos + offset;
        }
        if(Input.GetMouseButtonUp(0) && isDragging)
        {
            isDragging = false;
            spriteRenderer.sortingOrder = normalOrder;
            float distance = Vector3.Distance(transform.position, correctPosition);// tinh khoang cach giua manh ghep va vi tri dung tren board
            if (distance <= snapDistance)
            {
                transform.position = correctPosition;// snap manh ghep vao vi tri dung tren board
                startPosition = correctPosition;// cap nhat vi tri ban dau cua manh ghep
                isDragging = false;
                isPlaced = true;
                collider2D.enabled = false;// tat collider de khong cho keo nua
            }
            else
            {
                Debug.Log("Distance: " + distance);
                transform.position = startPosition;// tra manh ghep ve vi tri ban dau neu khong snap vao vi tri dung tren board
            }
        }
    }

    private MissingPieceDrag GetTopPieceUnderMouse(Vector3 mousePos)
    {
        Collider2D[] colliders = Physics2D.OverlapPointAll(mousePos); //lay tat ca collider duoi vi tri chuot
        MissingPieceDrag topPiece = null; //khoi tao manh ghep tren cung la null
        int topOrder = int.MinValue; //khoi tao sorting order tren cung la nho nhat

        foreach (Collider2D col in colliders) //duyet qua tung collider
        {
            MissingPieceDrag piece = col.GetComponent<MissingPieceDrag>(); //lay component MissingPieceDrag cua collider
            if (piece != null && piece.spriteRenderer != null) //neu co component va spriteRenderer
            {
                if (piece.spriteRenderer.sortingOrder > topOrder) //neu sorting order lon hon topOrder
                {
                    topOrder = piece.spriteRenderer.sortingOrder; //cap nhat topOrder
                    topPiece = piece; //cap nhat manh ghep tren cung
                }
            }
        }
        return topPiece; //tra ve manh ghep tren cung duoi chuot

    }

    public bool isPlacedCorrectly()
    {
        return isPlaced;
    }   

    private Vector3 GetMouseWorldPosition()
    {
        if(camera == null) camera = Camera.main;
        Vector3 mousePos = Input.mousePosition;
        mousePos.z = Mathf.Abs(camera.transform.position.z);
        Vector3 worldPos = camera.ScreenToWorldPoint(mousePos);
        worldPos.z = 0f;
        return worldPos;
    }

}
