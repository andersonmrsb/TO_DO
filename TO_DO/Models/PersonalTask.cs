namespace TO_DO.Models
{
    public class PersonalTask : TodoTask
    {
        public PersonalTask(
            int id,
            string title,
            string description)
            : base(id, title, description)
        {

        }

        public override void ShowTaskType()
        {
            Console.WriteLine("Personal Task");
        }
    }
}