namespace AppData
{
    public class DataEdit()
    {
        public static void DataFunctions()
        {
            Console.WriteLine("============================================");
            Console.WriteLine("");

            var data = DateTime.Now;
            Console.WriteLine(data);


            //sempre que for manipular datas devem ser utilizado os métodos próprios de manipulação de datas
            Console.WriteLine(data.AddDays(12));

            Console.WriteLine(data.AddMonths(1));

            Console.WriteLine(data.AddYears(1));

            Console.WriteLine("============================================");
            Console.WriteLine("");

            Console.WriteLine("Comparação de datas");
            Console.WriteLine("");

            var data2 = DateTime.Now;

            //as datas são um tipo de valor e também pode ser feito comparações
            //será comparado a estrutura como um todo
            if (data2.Date == DateTime.Now.Date)
            {
                Console.WriteLine("As datas são iguais");
                Console.Write($"{data2.Date} | {DateTime.Now.Date}");
            }

            Console.WriteLine(data2);

            Console.WriteLine("============================================");
            Console.WriteLine("");

            
        }
    }
}