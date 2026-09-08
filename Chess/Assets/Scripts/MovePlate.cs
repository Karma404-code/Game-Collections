using UnityEngine;

public class MovePlate : MonoBehaviour
{
   //Some functions will need reference to the controller
    public GameObject controller;

    //The Chesspiece that was tapped to create this MovePlate
    GameObject reference = null;

    //Location on the board
    int matrixX;
    int matrixY;

    //false: movement, true: attacking
    public bool attack = false;

    public void Start()
    {
        if (attack)
        {
            //Set to red
            gameObject.GetComponent<SpriteRenderer>().color = new Color(1.0f, 0.0f, 0.0f, 1.0f);
        }
    }

    public void OnMouseUp()
    {
        controller = GameObject.FindGameObjectWithTag("GameController");

        //Destroy the victim Chesspiece
        if (attack)
        {
            GameObject cp = controller.GetComponent<GameController>().GetPosition(matrixX, matrixY);

            if (cp.name == "white_king") controller.GetComponent<GameController>().Winner("black");
            if (cp.name == "black_king") controller.GetComponent<GameController>().Winner("white");
            Debug.Log(cp.name);
            Destroy(cp);
        }

        //Set the Chesspiece's original location to be empty
        controller.GetComponent<GameController>().SetPositionEmpty(
            reference.GetComponent<ChessPiece>().xBoard,
            reference.GetComponent<ChessPiece>().yBoard);

        //Move reference chess piece to this position
        reference.GetComponent<ChessPiece>().xBoard = matrixX;
        reference.GetComponent<ChessPiece>().yBoard = matrixY;
        reference.GetComponent<ChessPiece>().SetCoordinates();

        //Update the matrix
        controller.GetComponent<GameController>().SetPosition(reference);

        //Switch Current Player
        controller.GetComponent<GameController>().NextTurn();

        //Destroy the move plates including self
        reference.GetComponent<ChessPiece>().DestroyMovePlates();
    }

    public void SetCoords(int x, int y)
    {
        matrixX = x;
        matrixY = y;
    }

    public void SetReference(GameObject obj)
    {
        reference = obj;
    }

    public GameObject GetReference()
    {
        return reference;
    }
}
