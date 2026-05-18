using MySql.Data.MySqlClient;
namespace connection
{
    public static class Conncection
    {
        static void addember (MySqlConnection conn, string nev, int magassag)
        {
            string command = "INSERT INTO ember(nev, magassag) values(@nev,@magassag)";
            var comm = new MySqlCommand(command, conn);
            comm.Parameters.AddWithValue("@nev", nev);
            comm.Parameters.AddWithValue("@magassag", magassag);
            int sorok = comm.ExecuteNonQuery();
            Console.WriteLine($"sorok: {sorok}");
        }
        static List<string> getemberek()
        {

        }
        static void Main(string[] args) {
            try
            {
                string asdf = "server=localhost;database=teszt11d;user=root;password=mysql";
                MySqlConnection conn = new MySqlConnection(asdf);
                conn.Open();
                Console.WriteLine("connected");
                Console.WriteLine("nev");
                var nev = Console.ReadLine();
                Console.WriteLine("magassag");
                var magassag = Convert.ToInt32(Console.ReadLine());
                addember(conn, nev, magassag);
                conn.Close();
            }
            catch (Exception ex) {
                Console.WriteLine(ex);
            }
        }
    }
}