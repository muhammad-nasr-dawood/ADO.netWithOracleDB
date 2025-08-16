using Oracle.ManagedDataAccess.Client;
using System.Configuration;
using System.Data;

namespace MyDirtyAdoWithOracle;

internal class Program
{
    static void Main1(string[] args)
    {

        // connected mode --> use it if you want to be updated with the last version in the database always like (booking tickets in a train or a plane)

        // 1- define the oracle connection
        OracleConnection oracleConnection = new OracleConnection("User Id=hr;Password=dod;Data Source=localhost:5521/XE");

        // 2- define the oracle command
        OracleCommand oracleCommand = new OracleCommand();

        // 3- start setting up the oracle commnad attributes
        oracleCommand.Connection = oracleConnection;
        oracleCommand.CommandText = "select * from copy_employees_hr";
        oracleCommand.CommandType = System.Data.CommandType.Text; // here we could change the command type to stored procedure or views 
        // note we could define the oracle connection and the oracle command on the class level and we could change thier proerties and reuse them instead of creating a new object every time


        // 4- open the connection

        oracleConnection.Open();
        Console.WriteLine("connection established successfully!");

        // 5- execute the command 

        OracleDataReader dataReader = oracleCommand.ExecuteReader(); // connected mode (internally it uses cursor) it doesn't return the data into your app
        // instead it returns an object which is the <OracleDataReader> which can retrive the next row from the database each time you request a new one 
        // and if you closed the connection you will no longer be able to retrive a new data

        // so you have to retrive the data here like the below in order to deal with them or store them in another collection to use them even after closing the connection

        while (dataReader.Read())
        {
            // note here it hits the database each time you request a new row --> (oracleDataReader) doesn't retrive the whole data at once unlike (oracleDataAdapter)
            Console.WriteLine($"Employee Id: {dataReader["employee_id"]}, Employee Name: {dataReader["first_name"]} {dataReader["last_name"]}");
        }

        // 6- close the connection 
        oracleConnection.Close();
        // why i should close the connection case this is unmanged resource and even after the program is terminated and i didn't close the connection the connection object will be destroyed when the program is terminated
        // but the allocated resources in the oracle server won't feel that they will be still allocated for that app even after the app is terminated so you have to close the connection in order to not make an overhead on the oracle server

        // note in the disconneced mode you don't have to open or close the connection the OracleDataAdapter will do this for you

    }

    static void Main2(string[] args)
    {
        // disconneced mode (use it when you don't have to be updated with the last version of the database like setting up students grade --> here you don't have to be updated with the students data becasue you are the only one dealing with this table unlike booking for a plane or train ticket you have to be always updated (cause seats could be sold out at any time)

        // 1- define the connection 
        string connectionString = "User Id=hr;Password=dod;Data Source=localhost:5521/XE";
        OracleConnection oracleConnection = new OracleConnection();
        oracleConnection.ConnectionString = connectionString;

        // 2- define the command 
        OracleCommand oracleCommand = new OracleCommand("select * from copy_employees_hr", oracleConnection); // oracle commnad takes at max two parameters and it has 3 overloads 
        // a. takes no parameters
        // b. takes one parameter which is the commandText(query)
        // c. takes two parameters which are [commmandText, connnection)

        // 3- define the adapteer
        OracleDataAdapter oracleDataAdapter = new OracleDataAdapter();
        oracleDataAdapter.SelectCommand = oracleCommand;

        // 4- define the dataTable which holds the data returned from the data source (which is oracle database here)
        DataTable dataTable = new DataTable();

        // 5- run the adapter in order to make a connection with the database fill the dataTable with whole data all at once then close the connection (note that all of this is done automatically)
        oracleDataAdapter.Fill(dataTable);

        // 6- iterate on the datatable as much as you want --> you can edit some row in the disconnected mode then save changes and the changes will be refelected in the database 

        foreach (DataRow row in dataTable.Rows)
        {
            if ((int)row["employee_id"] == 301) row["first_name"] = "LOL"; // you will notice that the row state for this employee is modified

            Console.WriteLine($"Employee Id: {row["employee_id"]}, Employee Name: {row["first_name"]} {row["last_name"]}, Row state: {row.RowState}");
        }

        // so if you wanna track an object in ado you have to use the disconnected mode which is (OracleDataAdapter)
        // we have states like added, unchanged, deleted, modified

        // so on order to save the changes in the database becasue any changes here won't be refelected on the database unless you define updateCommand, insertCommand, deleteCommand in the oracleDataAdapter
        OracleCommand updateCommand = new OracleCommand("update copy_employees_hr set first_name = :updated_first_name where employee_id = :id", oracleConnection);
        updateCommand.Parameters.Add(":updated_first_name", OracleDbType.Varchar2, 20, "first_name");
        updateCommand.Parameters.Add(":id", OracleDbType.Int32, 4, "employee_id");

        oracleDataAdapter.UpdateCommand = updateCommand;
        // do the same for insertCommand and deleteCommnad it's in the second lecture for el-shaf3y at 1:00:15
        // and note those are the update, delete and insert in the disconnected mode using oracleDataAdapter
        // it will make the update in the below line
        oracleDataAdapter.Update(dataTable);
        // check your database now the data table and the database both have the same data
    }


    static void Main3(string[] args)
    {
        // update with connected mode --> update, insert, delete --> all use executeNonQuery and it returns int

        // 1- define the connection
        string connectionString = "User Id=hr;Password=dod;Data Source=localhost:5521/XE";
        OracleConnection oracleConnection = new OracleConnection();
        oracleConnection.ConnectionString = connectionString;

        // 2- define the update command
        OracleCommand updateCommand = new OracleCommand();
        updateCommand.CommandText = "update copy_employees_hr set first_name = :name where employee_Id = :id"; // : is just like @ in sql server indicates that this is a parameter
        updateCommand.Connection = oracleConnection;
        updateCommand.CommandType = CommandType.Text;
        updateCommand.BindByName = true; // if you don't wannd add parameters by the order defined in the query
        updateCommand.Parameters.Add("id",301);
        updateCommand.Parameters.Add("name", "DODA");

        // 3- open the connection
        oracleConnection.Open();

        // 4- execute the command --> 
        
        int noOfRowsAffected = updateCommand.ExecuteNonQuery();
        Console.WriteLine($"No. of rows affected {noOfRowsAffected}");
        // 5- close the connection
        oracleConnection.Close();
    }

    static void Main4(string[] args)
    {
        // delete in the connected mode
        // 1- define the oracle connection
        string connectionString = "User Id=hr;Password=dod;Data Source=localhost:5521/XE";
        OracleConnection oracleConnection = new OracleConnection();
        oracleConnection.ConnectionString = connectionString;

        //2- define the command
        OracleCommand deleteCommand = new OracleCommand();
        deleteCommand.CommandText = "delete from copy_employees_hr where employee_id = :id";
        deleteCommand.Connection = oracleConnection;
        deleteCommand.CommandType = CommandType.Text;
        deleteCommand.BindByName = true;
        deleteCommand.Parameters.Add("id", 110);


        // 3- open the connection
        oracleConnection.Open();

        //4- execute the command
        int noOfReturendRows = deleteCommand.ExecuteNonQuery();
        Console.WriteLine($"No. of affected Rows: {noOfReturendRows}");

        //5- close the connection
        oracleConnection.Close(); // why i should close the connection case this is unmanged resource and even after the program is terminated and i didn't close the connection the connection object will be destroyed when the program is terminated
        // but the allocated resources in the oracle server won't feel that they will be still allocated for that app even after the app is terminated so you have to close the connection in order to not make an overhead on the oracle server
    }

    static void Main(string[] args)
    {
        // insert in connected mode

        // 1- define teh connection 
        string connectionString = ConfigurationManager.ConnectionStrings["hr"].ConnectionString;
        // to make the connection string dynamic like the above 
        // a. right click on the project select add then choose class then search for "application configuration file"
        /*
         * then add the below within the configuration tag
         * <connectionStrings>
		        <add name="hr" connectionString="User Id=hr;Password=dod;Data Source=localhost:5521/XE"/>
	        </connectionStrings>
        // name here refers to the connection string name you can add more than one connection string in this file
         */
        OracleConnection oracleConnection = new OracleConnection();
        oracleConnection.ConnectionString = connectionString;

        // 2- define the command
        OracleCommand insertCommand = new OracleCommand();
        insertCommand.CommandText = "INSERT INTO COPY_EMPLOYEES_hr  (employee_id, first_name, last_name, email, hire_date, job_id)VALUES (:id, :first, :last, :email, :hiredate, :jobid)";
        insertCommand.CommandType = CommandType.Text;
        insertCommand.Connection = oracleConnection;
        insertCommand.BindByName = true;  // if you don't wannd add parameters by the order defined in the query
        insertCommand.Parameters.Add(":id", 304);
        insertCommand.Parameters.Add(":first", "LOLA");
        insertCommand.Parameters.Add(":last", "Doe");
        insertCommand.Parameters.Add(":email", "JOHNDOE");
        insertCommand.Parameters.Add(":hiredate", DateTime.Now);
        insertCommand.Parameters.Add(":jobid", "IT_PROG");

        // 3- open the connection
        oracleConnection.Open();

        // 4- execute the command
        int noOfAffectedRows = insertCommand.ExecuteNonQuery();
        Console.WriteLine($"No. of affected rows: {noOfAffectedRows}");


        // 5- close the connection
        oracleConnection.Close();

    }
}
