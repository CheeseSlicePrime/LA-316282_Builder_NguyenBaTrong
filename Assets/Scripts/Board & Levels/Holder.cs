using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Holder : MonoBehaviour
{
    public Transform[] slots;
    public Transform[] extraSlots;
    private List<Cars> cars = new List<Cars>();
    private List<Cars> extraCars = new List<Cars>(); // for extra car
    private List<Cars> history = new List<Cars>(); // to keep car history path for later if use ability UNDO

    public bool IsFull()
    {
        return cars.Count >= slots.Length;
    }

    public void Clear()
    {
        StopAllCoroutines();
        cars.Clear();
        extraCars.Clear();
        history.Clear();
    }

    public void AddCar(Cars newCar, List<Vector3> path)
    {
        //to park after the last car of the same color, if doesnt have park at end
        int index = cars.Count;
        for (int i = 0; i < cars.Count; i++)
        {
            if (cars[i].color == newCar.color)
            {
                index = i + 1;
            }
        }
        cars.Insert(index, newCar);
        history.Add(newCar);
        path.Add(GetSlotPosition(index));
        newCar.Drive(path);
        MoveCarsToSlots();

        //count cars with same color
        List<Cars> match = new List<Cars>();
        foreach (Cars car in GetAllCars())
        {
            if (car.color == newCar.color)
            {
                match.Add(car);
            }
        }

        if (match.Count == 3)
        {
            foreach (Cars car in match)
            {
                RemoveFromLists(car);
            }

            StartCoroutine(DestroyMatch(match));
        }
    }

    private IEnumerator DestroyMatch(List<Cars> match)
    {
        //Wait til 3 car park
        foreach (Cars car in match)
        {
            while (car.IsMoving())
            {
                yield return null; // wait 1 fram for process
            }
        }

        foreach (Cars car in match)
        {
            Destroy(car.gameObject);
        }

        MoveCarsToSlots();
    }

    private void MoveCarsToSlots()
    {
        for (int i = 0; i < cars.Count; i++)
        {
            cars[i].ChangeSlot(GetSlotPosition(i));
        }
        for (int i = 0; i < extraCars.Count; i++)
        {
            extraCars[i].ChangeSlot(extraSlots[i].position);
        }
    }

    
    private Vector3 GetSlotPosition(int index)
    {
        //for the magnet ability to keep it inside 7 slots
        index = Mathf.Min(index, slots.Length - 1);
        return slots[index].position;
    }
    private void RemoveFromLists(Cars car)
    {
        cars.Remove(car);
        extraCars.Remove(car);
        history.Remove(car);
    }

    public List<Cars> GetAllCars()
    {
        List<Cars> all = new List<Cars>();
        all.AddRange(cars);
        all.AddRange(extraCars);
        return all;
    }

    //for the UNDO to keep count BHS
    public Cars TakeLastCar()
    {
        if (history.Count == 0)
        {
            return null;
        }

        Cars car = history[history.Count - 1];
        RemoveFromLists(car);
        MoveCarsToSlots();
        return car;
    }

    //Extra slot under
    public bool MoveFirstCarDown()
    {
        if (cars.Count == 0 || extraCars.Count >= extraSlots.Length)
        {
            return false;
        }

        Cars car = cars[0];
        cars.RemoveAt(0);
        extraCars.Add(car); // removing the the car in main list and move it to the extra list
        MoveCarsToSlots(); //moving the car downwards
        return true;
    }

    
}
