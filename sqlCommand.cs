using System.Data.SqlClient;

namespace BMS
{
    internal class sqlCommand
    {
        private string v;
        private SqlCommand _cnn;

        public sqlCommand(string v, SqlCommand cnn)
        {
            this.v = v;
            this._cnn = cnn;
        }

        // Expose cnn via a public read-only property
        public SqlCommand Cnn => _cnn;

        public static implicit operator SqlCommand(sqlCommand v)
        {
            return v._cnn;
        }
    }
}
