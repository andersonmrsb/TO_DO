namespace TO_DO.Models
{
    public class WorkTask : TodoTask
    {
        public WorkTask(
            int id,
            string title,
            string description)
            : base(id, title, description) // (: base) == Use o construtor da classe pai.
        {

        }

        public override void ShowTaskType()
        {
            Console.WriteLine("Work Task");
        }
    }

    
}

