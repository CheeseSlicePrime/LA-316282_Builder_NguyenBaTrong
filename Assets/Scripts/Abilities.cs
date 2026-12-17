using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Abilities : MonoBehaviour
{
    public GameManager gameManager;
    public Board board;
    public Holder holder;

    [Header("How many times can an ability be use per level")]
    public int usesPerLevel = 3;

    [Header("The small number under the abilities")]
    public TMP_Text undoText;
    public TMP_Text shuffleText;
    public TMP_Text extraSlotText;
    public TMP_Text magnetText;

    private int undoLeft;
    private int shuffleLeft;
    private int extraSlotLeft;
    private int magnetLeft;

    //Gamemanager call when start
    public void ResetUses()
    {
        undoLeft = usesPerLevel;
        shuffleLeft = usesPerLevel;
        extraSlotLeft = usesPerLevel;
        magnetLeft = usesPerLevel;
        UpdateTexts();
    }

    private void UpdateTexts()
    {
        undoText.text = undoLeft.ToString();
        shuffleText.text = shuffleLeft.ToString();
        extraSlotText.text = extraSlotLeft.ToString();
        magnetText.text = magnetLeft.ToString();
    }

    //Undo Ability
    public void Undo()
    {
        if (!gameManager.IsPlaying() || undoLeft == 0)
        {
            return;
        }

        Cars car = holder.TakeLastCar();
        if (car == null)
        {
            return; //nothing to undo
        }

        board.ReturnCar(car);

        undoLeft--;
        UpdateTexts();
    }

    //Shuffle Ability
    public void Shuffle()
    {
        if(!gameManager.IsPlaying() || shuffleLeft == 0)
        {
            return;
        }

        board.ShuffleCars();
        shuffleLeft--;
        UpdateTexts();
    }

    //Extra Slot ability
    public void ExtraSlot()
    {
        if(!gameManager.IsPlaying() || extraSlotLeft == 0)
        {
            return;
        }
        bool moved = holder.MoveFirstCarDown();
        if (!moved)
        {
            return; //no car to move, or no extra slot is free
        }
        extraSlotLeft--;
        UpdateTexts();
    }
    
    //Magnet Ability
    public void Magnet()
    {
        if(!gameManager.IsPlaying() || magnetLeft == 0)
        {
            return;
        }
        List<Cars> held = holder.GetAllCars();
        if(held.Count == 0)
        {
            return; //holder is empty
        }
        //pick a random car in the holder list and use it
        int color = held[Random.Range(0, held.Count)].color;

        //how much color is missing
        int missing = 3;
        foreach (Cars car in held)
        {
            if(car.color == color)
            {
                missing--;
            }
        }

        for (int i = 0; i < missing;  i++)
        {
            Cars car = board.FindNearestCar(color, holder.transform.position);
            board.RemoveCar(car); // remove car from the board
            holder.AddCar(car, new List<Vector3>());
        }

        magnetLeft--;
        UpdateTexts();
        gameManager.CheckEnd();
    }
}
