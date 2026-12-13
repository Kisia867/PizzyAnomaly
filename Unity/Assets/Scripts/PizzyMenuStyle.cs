using UnityEngine;
[CreateAssetMenu(fileName="PizzyMenuStyle",menuName="Pizzy Anomaly/Menu Style")]
public class PizzyMenuStyle : ScriptableObject
{
    [Header("Расположение меню")]
    public Vector2 menuAnchorMin = new Vector2(.07f,.23f);
    public Vector2 menuAnchorMax = new Vector2(.37f,.68f);
    public Vector2 buttonSize = new Vector2(520,70);
    public float buttonSpacing = 92f;
    [Header("Цвета кнопок")]
    public Color buttonNormal = new Color(.075f,.09f,.105f,.96f);
    public Color buttonHover = new Color(.20f,.105f,.075f,1f);
    public Color buttonDisabled = new Color(.045f,.05f,.06f,.72f);
    public Color buttonAccent = new Color(1f,.30f,.12f,1f);
    public Color buttonText = new Color(.98f,.92f,.85f,1f);
    public Color disabledText = new Color(.48f,.49f,.50f,1f);
    [Header("Панель настроек")]
    public Color settingsPanel = new Color(.025f,.035f,.045f,.97f);
}

[executed on device: DESKTOP-J3FNV3N (ff5513bb-4770-469b-87dc-d37be3ad160a)]