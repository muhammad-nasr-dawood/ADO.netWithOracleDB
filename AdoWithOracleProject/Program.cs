namespace AdoWithOracleProject;

using System;
using Oracle.ManagedDataAccess.Client; // 1️⃣ Import Oracle provider

class Program
{
    static void Main(string[] args)
    {
        // 2️⃣ Define connection string
        // Format: "User Id=<username>;Password=<password>;Data Source=<host>:<port>/<service_name>"
        string connString = "User Id=hr;Password=dod;Data Source=localhost:5521/XE";

        // 3️⃣ Create a connection object
        using (OracleConnection conn = new OracleConnection(connString))
        {
            try
            {
                // 4️⃣ Open the connection
                conn.Open();
                Console.WriteLine("✅ Connected to Oracle Database!");

                // 5️⃣ Define a SQL query
                string query = "SELECT employee_id, first_name FROM copy_EMPLOYEES_hr  WHERE ROWNUM <= 5";

                // 6️⃣ Create a command object
                using (OracleCommand cmd = new OracleCommand(query, conn))
                {
                    // 7️⃣ Execute the command and get a data reader
                    using (OracleDataReader reader = cmd.ExecuteReader())
                    {
                        Console.WriteLine("👨‍💼 Employee List:");
                        // 8️⃣ Loop through the results
                        while (reader.Read())
                        {
                            // Access by column index OR column name
                            int id = reader.GetInt32(0); // employee_id
                            string name = reader.GetString(1); // first_name

                            Console.WriteLine($"ID: {id}, Name: {name}");
                        }
                    }
                }

                // 9️⃣ Insert a new record (example)
                string insertQuery = "INSERT INTO COPY_EMPLOYEES_hr  (employee_id, first_name, last_name, email, hire_date, job_id) " +
                                        "VALUES (:id, :first, :last, :email, :hiredate, :jobid)";

                using (OracleCommand insertCmd = new OracleCommand(insertQuery, conn))
                {
                    // 10️⃣ Add parameters (Oracle uses ":" instead of "@")
                    insertCmd.Parameters.Add(new OracleParameter(":id", 301));
                    insertCmd.Parameters.Add(new OracleParameter(":first", "John"));
                    insertCmd.Parameters.Add(new OracleParameter(":last", "Doe"));
                    insertCmd.Parameters.Add(new OracleParameter(":email", "JOHNDOE"));
                    insertCmd.Parameters.Add(new OracleParameter(":hiredate", DateTime.Now));
                    insertCmd.Parameters.Add(new OracleParameter(":jobid", "IT_PROG"));

                    int rowsInserted = insertCmd.ExecuteNonQuery(); // 11️⃣ Run insert
                    Console.WriteLine($"✅ Rows inserted: {rowsInserted}");
                }
            }
            catch (Exception ex)
            {
                // 12️⃣ Catch errors (e.g., wrong credentials, bad SQL, etc.)
                Console.WriteLine("❌ Error: " + ex.Message);
            }
        } // 13️⃣ Connection automatically closes here because of `using`
    }
}

