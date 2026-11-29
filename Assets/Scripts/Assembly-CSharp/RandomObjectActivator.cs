using UnityEngine;
using System.Collections.Generic;
public partial class RandomObjectActivator : MonoBehaviour
{
    // i love my langugage
    public List<GameObject> obiektyDoLosowania;
    void Start()
    {
        if (obiektyDoLosowania.Count > 0)
        {
            LosujIWhacz();
        }
        else
        {
            Debug.LogWarning("Lista obiektów jest pusta! Dodaj coś w inspektorze.");
        }
    }
    void LosujIWhacz()
    {
        foreach (GameObject obj in obiektyDoLosowania)
        {
            if (obj != null) obj.SetActive(false);
        }
        int wylosowanyIndeks = Random.Range(0, obiektyDoLosowania.Count);
        obiektyDoLosowania[wylosowanyIndeks].SetActive(true);
        Debug.Log("Wylosowano obiekt: " + obiektyDoLosowania[wylosowanyIndeks].name);
    }
}