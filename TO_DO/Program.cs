using TO_DO.Models;
using TO_DO.Presentation;

TaskViewer viewer = new TaskViewer();

TodoTask workTask = new WorkTask(
    1,
    "Create Report",
    "Prepary monthly report"
    );

TodoTask personalTask = new PersonalTask(
    2,
    "Go Gym",
    "Workout"
    );

viewer.ShowTask(workTask);

viewer.ShowTask(personalTask);