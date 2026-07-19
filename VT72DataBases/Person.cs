using Microsoft.Data.SqlClient;
using System.Configuration;
using System.Data;

namespace VT72DataBases
{
    public class Person
    {
        static SqlConnection connection;
        static SqlDataAdapter adapter;
        static DataTable personTable = new DataTable();
        static Person()
        {
            connection = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString);

        }
        private static void newConnection()
        {
            if (connection.State == ConnectionState.Open)
                connection.Close();
            connection.Open();
        }

        public int ID { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public string Company { get; set; }
        public decimal Salary { get; set; }

        public static DataTable ViewAll()
        {
            newConnection();
            personTable.Clear();
            string sql = "SELECT * FROM Person1";
            adapter = new SqlDataAdapter(sql, connection);
            adapter.MissingSchemaAction = MissingSchemaAction.AddWithKey;
            adapter.Fill(personTable);
            connection.Close();
            return personTable;
        }
        public static void Update()
        {
            newConnection();
            // commandBuilder позволяет автоматически сгенерировать нужные SQL-выражения 
            SqlCommandBuilder commandBuilder = new SqlCommandBuilder(adapter);
            adapter.Update(personTable);
            connection.Close();

        }

        public string Find()
        {
            string result = "";
            foreach (DataRow row in personTable.Rows)
            {
                bool fl = true;
                if (Name != null && row["Name"].ToString() != Name) fl=false;
                if (Age != 0 && (int)row["Age"]!=Age)fl=false; 
                if(Company!=null && row["Company"].ToString() != Company) fl=false;
                if(Salary!=0 && (decimal)row["Salary"]!=Salary) fl=false;
                if (fl)
                {
                    foreach(object cell in row.ItemArray)
                        result +=$"\t{ cell}";
                    result += "\n";
                }

            }
            return result;
        }
        public override string ToString()
        {
            return $"{ID} {Name}, {Age} лет. Сотрудник {Company}, оклад {Salary}";
        }
    }
}
