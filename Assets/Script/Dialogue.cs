using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;
public class NewMonoBehaviourScript : MonoBehaviour
{ 
    public TextMeshProUGUI textcomponent;
    public string[] lines;
    public float textspeed;
    public int index;
    public GameObject nextDialogueBox;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        textcomponent.text = string.Empty;
        StartDialogue();
    }

    // Update is called once per frame
    void Update()
    {
        /* if(Input.GetMouseButtonDown(0))*/
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            if(textcomponent.text == lines[index])
            {
                NextLine();
            }
            else
            {
                StopAllCoroutines();
                textcomponent.text = lines[index];
            }
        }
    }

    void StartDialogue()
    {
        index = 0;
        StartCoroutine(TypeLine()); 
    }

    IEnumerator TypeLine()
    {
        foreach(char c in lines[index].ToCharArray())
        {
            textcomponent.text += c;
            yield return new WaitForSeconds(textspeed);
        }
    }
    void NextLine()
    {
        if(index < lines.Length - 1)
        {
            index++;
            textcomponent.text = string.Empty;
            StartCoroutine(TypeLine());
        }
        else
        {
            gameObject.SetActive(false);
              // เปิด DialogueBox2 ต่อเลย
        if(nextDialogueBox != null) 
        {
            nextDialogueBox.SetActive(true);
        }
    }
    }
}
