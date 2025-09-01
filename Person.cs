namespace Aula24
{

    public class Person
    {
        //1. Atributos

        public string Name;
        public int Age;


        //2. Métodos

        public bool IsAdult(int Age)
        {
            if (Age >= 18)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        //3. Refatorar

        public string IfIsAdultRefactor(int Age)
        {
            string result = string.Empty;

            if (Age >= 18)
            {
                result = "A pessoa é maior de idade";
                return result;
            }
            else
            {
                result = "A pessoa é menor de idade";
                return result;
            }
        }

        //4. Refatorado

        public string IfIsAdultRefactorName(int Age, string Name)
        {
            string result = string.Empty;

            if (Age >= 18)
            {
                result = "O(a) " + Name + " é maior de idade";
                return result;
            }
            else
            {
                result = "O(a) " + Name + " é menor de idade";
                return result;
            }
        }

    }

}