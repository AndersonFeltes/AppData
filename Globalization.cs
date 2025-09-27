using System.Globalization;

namespace AppData
{
    public class Globalization
    {
        public static void EditGlobalization()
        {

            //CultureInfo é utilizado para definir o idioma

            //português de Portugal
            var pt = new CultureInfo("pt-PT");
            //português do Brasil
            var br = new CultureInfo("pt-BR");
            //inglês americano
            var en = new CultureInfo("en-US");
            //dinamarquês
            var de = new CultureInfo("de-DE");

            //CultureInfo.CurrentCulture busca a cultura da máquina que esta sendo utilizada
            var atual = CultureInfo.CurrentCulture;

            //Formatando a visualização para utilizar uma cultura
            Console.WriteLine(DateTime.Now.ToString("D", en));
            Console.WriteLine(DateTime.Now.ToString("D", atual));

            Console.WriteLine("");

            //DateTime.UtcNow é o recomendado para projetos globais pois pega a data pura (Capturando a hora universal)
            var utcDate = DateTime.UtcNow;
            //hora universal
            Console.WriteLine(utcDate);
            //Hora no servidor
            Console.WriteLine(DateTime.Now);

            //Convertendo a hora global para a hora na máquina
            Console.WriteLine(utcDate.ToLocalTime());

            Console.WriteLine("");

            //pegando o horário de uma zona específica do mundo
            var timeZoneAustralia = TimeZoneInfo.FindSystemTimeZoneById("Pacific/Auckland");
            Console.WriteLine(timeZoneAustralia);

            //Convertendo a data global para a data da zona específica
            var horaAustralia = TimeZoneInfo.ConvertTimeFromUtc(utcDate, timeZoneAustralia);
            Console.WriteLine(horaAustralia);

            //listando todos os timeZones disponíveis
            var timezones = TimeZoneInfo.GetSystemTimeZones();
            foreach (var timezone in timezones)
            {
                Console.WriteLine(timezone.Id);
                Console.WriteLine(timezone);
                Console.WriteLine(TimeZoneInfo.ConvertTimeFromUtc(utcDate, timezone));
                Console.WriteLine("----------------------------------------");
            }
            Console.WriteLine("");
            Console.WriteLine("==============================================================");
            Console.WriteLine("");
        }
    }
}