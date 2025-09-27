namespace AppData
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.Clear();

            //DateTime é uma estrutura para gerar datas e horas
            //var data = new DateTime();

            //DateTime.Now exibe a data e hora atual
            //var data = DateTime.Now;

            // var data = new DateTime(2025, 09, 25, 23, 25, 10);

            // Console.WriteLine(data);
            // Console.WriteLine(data.Year);
            // Console.WriteLine(data.Month);
            // Console.WriteLine(data.Day);
            // Console.WriteLine(data.Hour);
            // Console.WriteLine(data.Minute);
            // Console.WriteLine(data.Second);

            // Console.WriteLine((int)data.DayOfWeek);
            // Console.WriteLine(data.DayOfYear);


            var data = DateTime.Now;

            var formatada = String.Format("{0:dd/MM/yyyy h:mm:ss}", data);

            //estes são os tres tipos mais utilizados para formatação de datas
            var formatada1 = String.Format("{0:r}", data);
            var formatada2 = String.Format("{0:s}", data);
            var formatada3 = String.Format("{0:u}", data);
            Console.WriteLine(formatada);
            Console.WriteLine(formatada1);
            Console.WriteLine(formatada2);
            Console.WriteLine(formatada3);

            DataEdit.DataFunctions();
            Globalization.EditGlobalization();
            FractionOfSeconds.Fraction();
            DaysInMonth.InMonth();
        }
    }
}