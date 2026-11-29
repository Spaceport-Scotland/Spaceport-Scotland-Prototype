using UnityEngine;
using UnityEngine.Rendering;

public class Menus : MonoBehaviour
{

    public GameObject pausemenu;
    public GameObject keybinds;
    public GameObject customer;
    public GameObject credit;


    //is short for game is pasued
    void Update()
    {

        if (Input.GetKeyDown(KeyCode.Escape))
        {



            pausemenu.SetActive(true);
            keybinds.SetActive(false);
            customer.SetActive(false);
            Time.timeScale = 0F;


        }


    }

    public void Resume()

    {
        keybinds.SetActive(true);
        customer.SetActive(true);
        pausemenu.SetActive(false);
        Time.timeScale = 1F;


    }

    public void creditmenu()

    {
        credit.SetActive(true);
        pausemenu.SetActive(false);



    }
    public void goback()

    {
        credit.SetActive(false);
        pausemenu.SetActive(true);



    }
    public void Closegame()

    {
        Debug.Log("Game is now closed");
        Application.Quit();
        



    }

}

 

   
