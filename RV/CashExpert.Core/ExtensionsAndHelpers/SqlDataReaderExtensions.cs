namespace System.Data.SqlClient
{
    //Created by Tamerlan Rustambeyli, 5/7/2018 12:46:12 PM
    public static class SqlDataReaderExtensions
    {
        public static bool IsDbNull(this SqlDataReader reader, string columnName)
        {
            return reader.IsDBNull(reader.GetOrdinal(columnName));
        }
        public static decimal? GetDecimalOrNull(this SqlDataReader reader, string columnName)
        {
            return IsDbNull(reader, columnName) ? null : (decimal?)Convert.ToDecimal(reader[columnName]);
        }
        public static int? GetInt32OrNull(this SqlDataReader reader, string columnName)
        {
            return IsDbNull(reader, columnName) ? null : (int?)Convert.ToInt32(reader[columnName]);
        }
        public static string GetString(this SqlDataReader reader, string columnName)
        {
            return IsDbNull(reader, columnName) ? null : Convert.ToString(reader[columnName]);
        }
        public static bool? GetBooleanOrNull(this SqlDataReader reader, string columnName)
        {
            return IsDbNull(reader, columnName) ? null : (bool?)Convert.ToBoolean(reader[columnName]);
        }

        public static decimal GetDecimal(this SqlDataReader reader, string columnName)
        {
            return Convert.ToDecimal(reader[columnName]);
        }
        public static int GetInt32(this SqlDataReader reader, string columnName)
        {
            return Convert.ToInt32(reader[columnName]);
        }
        public static bool GetBoolean(this SqlDataReader reader, string columnName)
        {
            return Convert.ToBoolean(reader[columnName]);
        }
        public static DateTime GetDateTime(this SqlDataReader reader, string columnName)
        {
            return Convert.ToDateTime(reader[columnName]);
        }
    }
}
