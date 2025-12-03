using System.Data.SqlClient;

namespace BMS
{
    internal class sqlDataAdapter
    {
        private sqlCommand cnn;

        public sqlDataAdapter(sqlCommand cnn)
        {
            this.cnn = cnn;
        }

        public static implicit operator SqlDataAdapter(sqlDataAdapter v)
        {
            return new SqlDataAdapter(v.cnn.Cnn); // Use public property
        }
    }
}
