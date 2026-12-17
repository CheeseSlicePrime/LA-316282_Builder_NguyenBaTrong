using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public LevelData[] levels;
    public Board board;
    public Holder holder;
    public Abilities abilities;

    [Header("UI")]
    public TMP_Text levelText;
    public GameObject winPanel;
    public GameObject losePanel;

    private int levelIndex = 0;
    private bool isPlaying;

    private void Start()
    {
        StartLevel();
    }

    private void StartLevel()
    {
        StopAllCoroutines();

        holder.Clear();
        board.Build(levels[levelIndex]);

        levelText.text = "Level " + (levelIndex + 1);
        winPanel.SetActive(false);
        losePanel.SetActive(false);
        abilities.ResetUses();
        isPlaying  = true;
    }

    private void Update()
    {
        if(isPlaying && Input.GetMouseButtonDown(0))
        {
            //Debug.Log("player clicked = " + isPlaying);
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition); //raycast to see where the mouse hit
            RaycastHit hit;

            if(Physics.Raycast(ray, out hit))
            {
                Cars car = hit.collider.GetComponentInParent<Cars>();
                
                //this for only be able to tap car on board
                if(car != null && board.carList.Contains(car))
                {
                    TapCar(car);
                }
            }
        }
    }

    private void TapCar(Cars car)
    {
        List<Vector3> path = board.FindPath(car);
        if (path == null)
        {
            return; // if car is stuck then sends back info so it doesnt bug
        }
        board.RemoveCar(car);
        holder.AddCar(car, path);
        CheckEnd();
    }
    public bool IsPlaying()
    {
        return isPlaying;
    }
    public void CheckEnd()
    {
        if (holder.IsFull())
        {
            StartCoroutine(EndLevel(losePanel));
        }
        else if (board.carList.Count == 0)
        {
            StartCoroutine(EndLevel(winPanel));
        }
    }
    private IEnumerator EndLevel(GameObject panel)
    {
        isPlaying = false;
        yield return new WaitForSeconds(1.5f); // let what needs to finish finish first
        panel.SetActive(true);
    }

    public void Restart()
    {
        StartLevel();
    }

    public void NextLevel()
    {
        levelIndex++;
        if(levelIndex >= levels.Length)
        {
            levelIndex = 0; // if reach end can go back
        }
        StartLevel();
    }
}
