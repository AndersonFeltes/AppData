namespace AppData
{
    public class DaysInMonth
    {
        public static void InMonth()
        {
            //DaysInMounth é utilizado para verificar quantos dias tem no mês
            Console.WriteLine($"O mês de setembo possui {DateTime.DaysInMonth(2026, 9)} dias");

            //infomando o dia da semana como parametro ao chamar a função
            Console.WriteLine(IsWeekDay(DateTime.Now.DayOfWeek));

            //retorna true ou false informando se esta ou não no horário de verão
            Console.WriteLine(DateTime.Now.IsDaylightSavingTime());
        }


        //função para verificar se o dia da semana é no final de semana
        static bool IsWeekDay(DayOfWeek today)
        {
            return today == DayOfWeek.Saturday || today == DayOfWeek.Sunday;
        }
    }
}