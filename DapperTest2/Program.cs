using Dapper;
using DapperTest2.Entities;
using Microsoft.Data.SqlClient;
using System.Xml.Serialization;

namespace DapperTest2
{
    public class Program
    {
        static string ConnectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=TeamDb;Trusted_Connection=True";


        public static List<Player> CallSp(float score)
        {
            using (var connection=new SqlConnection(ConnectionString))
            {
                var result = connection.Query<Player>("sp_ShowGreaterThan",
                    new { PScore = score },
                    commandType: System.Data.CommandType.StoredProcedure);
                return result.ToList();
            }
        }

        public static List<Player> GetPlayers()
        {
            List<Player> players = new List<Player>();

            using (var connection = new SqlConnection(ConnectionString))
            {
                var data = connection.Query<Player>("SELECT * FROM Players");
                players = data.ToList();
                return players;
            }
        }

        public static Player GetPlayerById(int id)
        {
            using (var connection = new SqlConnection(ConnectionString))
            {
                var item = connection.QueryFirstOrDefault<Player>($"SELECT * FROM Players WHERE Id=@PId",
                    new { PId = id, });
                return item;
            }
        }

        public static void Insert(Player player)
        {
            using (var connection = new SqlConnection(ConnectionString))
            {
                connection.Execute(@"
                INSERT INTO Players([Name],[Score],[IsStar])
                VALUES(@PName,@PScore,@PIsStar)
", new { PName = player.Name, PScore = player.Score, PIsStar = player.IsStar });
            }
        }

        public static void Update(Player player)
        {
            using (var connection = new SqlConnection(ConnectionString))
            {
                var rowAffected = connection.Execute(@"
                    UPDATE Players
                    SET Name=@PName,Score=@PScore,IsStar=@PIsStar
                    WHERE Id=@PId
                ", new { PName = player.Name, PScore = player.Score, PIsStar = player.IsStar, PId = player.Id });
            }
        }
        
        public static void minimumScore()
        {
            using (var connection=new SqlConnection(ConnectionString))
            {
                var minScore = connection.ExecuteScalar<float>("SELECT MIN(Score) FROM Players");
                Console.WriteLine($"Minimum Score : {minScore}");
            }
        }
        public static void maximumScore()
        {
            using (var connection = new SqlConnection(ConnectionString))
            {
                var maxScore = connection.ExecuteScalar<float>("SELECT MAX(Score) FROM Players");
                Console.WriteLine($"Maximum Score : {maxScore}");
            }
        }
        public static void averageScore()
        {
            using (var connection = new SqlConnection(ConnectionString))
            {
                var avgScore = connection.ExecuteScalar<float>("SELECT AVG(Score) FROM Players");
                Console.WriteLine($"Average Score : {avgScore}");
            }
        }
        public static void countPlayer()
        {
            using (var connection = new SqlConnection(ConnectionString))
            {
                var count = connection.ExecuteScalar<int>("SELECT COUNT(*) FROM Players");
                Console.WriteLine($"Total Player : {count}");
            }
        }


        public static void Delete(int id)
        {
            using (var connection=new SqlConnection(ConnectionString))
            {
                var rowAffected = connection.Execute(@"
            DELETE FROM Players WHERE Id=@PId
                ",new {PId=id});
                if (rowAffected > 0)
                {
                    Console.WriteLine("Deleted successfully");
                }
            }
        }

        static void Main(string[] args)
        {

        }
    }
}
