
using System.Net.NetworkInformation;
using TO_DO.Enums;
namespace TO_DO.Models;


public abstract class TodoTask  //class
{
    //Encapsulamento/////////////////////////////////////////////
    public int ID {  get; private set; } //property

    public string Title { get; private set; } //property

    public string Description { get; private set; } //property

    public TodoStatus Status { get; private set; } //property
    /////////////////////////////////////////////////////////////
   
    public TodoTask( //Constructor
        int id,
        string title,
        string description
        )
    {
        ID = id; 
        Title = title;
        Description = description;
        Status = TodoStatus.Pending; //Mostra o status da tarefa e é mudado com as funções abaixo (Pending = Pendete).
    }

    public void Start() //Função para mostrar o status da tarefa (In Progress = Em Andamento).
    {
        Status = TodoStatus.InProgress;
    }

    //Encapsulamento/////////////////////////////////////////////////////
    public void Complete() //Função para mostrar o status da tarefa (Complete = Concluída).
    {
        if (Status != TodoStatus.InProgress) // (..!=..) Diferente
        {
            Console.WriteLine(
                "Task must be in progress before being completed."
                );

            return; //Para o código
        }
        
        Status = TodoStatus.Completed;

        Console.WriteLine(
            "Task completed successfully.");
    }
    //////////////////////////////////////////////////////////////////////



//Method
    public virtual void ShowTaskType()   //VIRTUAL -> Classes filhas pode, substituir este comportamento.
    {
        Console.WriteLine("Generic Task");
    }

}
