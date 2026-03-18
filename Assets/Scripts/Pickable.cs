using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public interface Pickable: Interactable
{
    public Sprite Icon();
    
    public String Text();
}
