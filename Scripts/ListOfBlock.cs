using System.Collections.Generic;
using System.Threading;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem.Controls;

public class ListOfBlock : MonoBehaviour
{
    public List<GameObject> listob;
    public GameObject SpamObject;

    private float TimeX = 0f;
    private float Timer = 1f;
    private void Update()
    {
        TimeX += Time.deltaTime;
        if(TimeX > Timer)
        {
            TimeX = 0;
            int RandomIndex=Random.Range(0, listob.Count);
            SpamObject = listob[RandomIndex];
        }
    }
}
