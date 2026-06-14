using Microsoft.Data.SqlClient;

namespace EventBookingApp.Models.DAO
{
    public class BookingDAO
    {
        private string connectionstring = string.Empty;

        public BookingDAO(IConfiguration configuration)
        {
            connectionstring = configuration.GetConnectionString("DefaultConnection");
        }

        public List<Booking> GetBookings()
        {
            List<Booking> bookings = new List<Booking>();
            SqlConnection cnx = new SqlConnection(connectionstring);
            try
            {
                cnx.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM Bookings", cnx);
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    Booking booking = new Booking()
                    {
                        Id = dr.GetFieldValue<int>(0),
                        CustomerName = dr.GetFieldValue<string>(1),
                        EventId = dr.GetFieldValue<int>(2),
                        SeatsBooked = dr.GetFieldValue<int>(3),
                    };
                    bookings.Add(booking);
                }
            }
            catch (Exception ex) { }
            finally { cnx.Close(); }
            return bookings;
        }

        public bool AddBooking(Booking booking)
        {
            SqlConnection cnx = new SqlConnection(connectionstring);
            try
            {
                cnx.Open();
                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO Bookings (CustomerName, EventId, SeatsBooked) VALUES(@customerName, @eventId, @seatsBooked)", cnx);
                cmd.Parameters.AddWithValue("@customerName", booking.CustomerName);
                cmd.Parameters.AddWithValue("@eventId", booking.EventId);
                cmd.Parameters.AddWithValue("@seatsBooked", booking.SeatsBooked);
                int n = cmd.ExecuteNonQuery();
                if (n > 0) return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
            }
            finally { cnx.Close(); }
            return false;
        }

        public bool UpdateBooking(Booking booking)
        {
            SqlConnection cnx = new SqlConnection(connectionstring);
            try
            {
                cnx.Open();
                SqlCommand cmd = new SqlCommand(
                    "UPDATE Bookings SET CustomerName=@customerName, SeatsBooked=@seatsBooked WHERE Id=@id", cnx);
                cmd.Parameters.AddWithValue("@id", booking.Id);
                cmd.Parameters.AddWithValue("@customerName", booking.CustomerName);
                cmd.Parameters.AddWithValue("@seatsBooked", booking.SeatsBooked);
                int n = cmd.ExecuteNonQuery();
                if (n > 0) return true;
            }
            catch (Exception ex) { }
            finally { cnx.Close(); }
            return false;
        }

        public bool DeleteBooking(Booking booking)
        {
            SqlConnection cnx = new SqlConnection(connectionstring);
            try
            {
                cnx.Open();
                SqlCommand cmd = new SqlCommand("DELETE FROM Bookings WHERE Id=@id", cnx);
                cmd.Parameters.AddWithValue("@id", booking.Id);
                int n = cmd.ExecuteNonQuery();
                if (n > 0) return true;
            }
            catch (Exception ex) { }
            finally { cnx.Close(); }
            return false;
        }
    }
}