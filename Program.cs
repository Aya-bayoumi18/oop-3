namespace OOP_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region question 1 

            //Employee emp = new Employee(5, "bassem", Security_level.DBA, 500.144, new DateTime(2025 / 29 / 7), 'B');
            //Console.WriteLine(emp);
            #endregion

            #region question 2 
            //HiringDate hiringDate = new HiringDate(15, 5, 2025);
            //Console.WriteLine(hiringDate);
            #endregion

            #region question 3
            // msh fahem el so2al awi hashofo mn el video

            Employee02[] EmpArr = new Employee02[3];
            EmpArr[0] = new Employee02("bassem",Employee02.RoleType.Guest);
            EmpArr[1] = new Employee02("ahmed", Employee02.RoleType.DBA);
            EmpArr[2] = new Employee02("mostafa", Employee02.RoleType.SecurityOfficer);

            for (int i = 0; i < EmpArr.Length; i++)
            {
                Console.WriteLine(EmpArr[i]);
                Console.WriteLine();
            }
            #endregion

            #region question 4 
            // msh 3arf a7l el so2al da bardoo 
            #endregion

            #region question 5
            //Ebook ebook = new Ebook("reach dad" , "bassem" , "520" , 400);
            //ebook.display();

            //Console.WriteLine();

            //PrintBook printBook = new PrintBook("reach dad", "bassem", "520" ,900 );
            //printBook.display();


            #endregion
        }


    }
}
