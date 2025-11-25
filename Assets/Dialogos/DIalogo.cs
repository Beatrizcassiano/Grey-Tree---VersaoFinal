using UnityEngine;

[CreateAssetMenu(fileName = "DialogoPersonagens" , menuName = "Dialogo/Dialogos") ]

public class DIalogo : ScriptableObject
{
    public FalasDaConversa[] falas; 
}

[System.Serializable]

public class FalasDaConversa{

    public Personagem personagem;

    public int IdExpressao;
    [TextArea]

    public string [] textoFalas;

}