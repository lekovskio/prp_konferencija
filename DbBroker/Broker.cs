namespace DbBroker
{
    public class Broker
    {
        DbConnection connection;

        // singleton
        private static Broker instance;

        private Broker()
        {
            connection = new DbConnection();
        }

        public static Broker Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new Broker();
                }
                return instance;
            }
        }

        //sql komande
    }
}
