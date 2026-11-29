using System.Data.Common;

namespace UI
{
    internal static class AppErrors
    {
        private static bool showing;

        public static void Show(Exception ex)
        {
            if (showing) return;
            showing = true;
            try
            {
                bool database = ex is DbException || ex.InnerException is DbException;
                MessageBox.Show(
                    (database
                        ? "The system could not get a response from the database.\nCheck that SQL Server is running, then try again."
                        : "Something went wrong. Please try again.")
                    + "\n\nDetails: " + ex.Message,
                    database ? "Database Problem" : "Unexpected Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                showing = false;
            }
        }
    }
}