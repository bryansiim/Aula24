namespace Aula24;

public class Program 
{
    public static void Main()
    {
        //1. Criar instancia da classe Person
        Person person = new Person();
        person.Name = "Joao";

        //2. Métodos
        Console.WriteLine("Digite uma idade: ");
        int age = Convert.ToInt32(Console.ReadLine());

        //bool ifAdultPerson = person.IsAdult(age);

        //if (ifAdultPerson == true)
        //{
        //    Console.WriteLine("A pessoa é maior de idade");
        //}
        //else
        //{
        //    Console.WriteLine("A pessoa é menor de idade");
        //}
        //


        //3. Chamando o método e guardando o resultado
        //string response = person.IfIsAdultRefactor(age); 

        string response = person.IfIsAdultRefactorName(age, person.Name);

        Console.WriteLine(response);


           
    }
}