using GenericTask;
using GenericTask.Exceptions;

try
{
    Human human = new Human("Adil", "Huseynov", -5);
    human.Age = -4;
    Console.WriteLine(human.Age);
}
catch (AgeException ex)
{
    Console.WriteLine(ex.Message);
}