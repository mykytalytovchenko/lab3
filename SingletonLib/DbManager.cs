using System.Collections.Generic;

namespace SingletonLib
{
    public class DbManager
    {
        private static DbManager instance;
        private List<Employee> employees = new List<Employee>();

        public Logger Logger { get; private set; }

        private DbManager()
        {
            Logger = Logger.GetInstance();
        }

        public static DbManager GetInstance()
        {
            if (instance == null)
            {
                instance = new DbManager();
            }
            return instance;
        }

        public void Connect()
        {
            Logger.Log("DbManager: підключення до БД");
        }

        public void Disconnect()
        {
            Logger.Log("DbManager: відключення від БД");
        }

        public void AddEmployee(Employee e)
        {
            employees.Add(e);
            Logger.Log("DbManager: додано співробітника " + e.Name + ", до виплати " + e.NetPay().ToString("N2") + " грн");
        }

        public void DeleteEmployee(int index)
        {
            Logger.Log("DbManager: видалено співробітника " + employees[index].Name);
            employees.RemoveAt(index);
        }

        public List<Employee> GetEmployees()
        {
            Logger.Log("DbManager: отримано список співробітників (" + employees.Count + ")");
            return employees;
        }
    }
}
