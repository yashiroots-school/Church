using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using PSP.Models.Chruch.Subscription;

namespace PSP.Models
{
    public class MassBooking
    {
        public int MassBookingID { get; set; }


        public string MassBookingName { get; set; }

        public DateTime MassBookingDate { get; set; }

        public int MassBookingTime { get; set; }

        public int MassBookingOffer { get; set; }

        public string Intension { get; set; }

        public int PaymentMode { get; set; }
        public string BankName { get; set; }
        public string ChequeNo { get; set; }
        public decimal PaymentAmount { get; set; }
        public string Year { get; set; }
        public string BookingTimeName { get; set; }
        public string PaymentModeName { get; set; }
        public string MassBookingOffferName { get; set; }
        public int? BillId { get; set; }


        //public MassBooking(int massBookingID, string massBookingName, DateTime massBookingDate,
        //                    string massBookingTime, string massBookingOffer, string paymentMode)
        //{
        //    MassBookingID = massBookingID;
        //    MassBookingName = massBookingName;
        //    MassBookingDate = massBookingDate;
        //    MassBookingTime = massBookingTime;
        //    MassBookingOffer = massBookingOffer;
        //    PaymentMode = paymentMode;
        //}

        //public override string ToString()
        //{
        //    return $"{MassBookingName} booked for {MassBookingDate.ToShortDateString()} at {MassBookingTime} with {MassBookingOffer} offer. Payment Mode: {PaymentMode}";
        //}
    }
    public class MassBookingView 
    {
        public MassBooking massBooking { get; set; }
        public BillDetailsViweModel billDetailsViweModel { get; set; }
        public ChurchDetails churchDetails { get;set; }

        public MassBookingView()
        {
            billDetailsViweModel = new BillDetailsViweModel();
            massBooking=new MassBooking();
            churchDetails=new ChurchDetails();
        }
    }
    public class ChurchDetails
    {
        public int Id { get; set; }


        public string ChurchName { get; set; }
        public string Address { get; set; }
        public string ContactNo { get; set; }
        public string HeadNo { get; set; }
        


    }
}


//using System;
//using System.Data;
//using System.Data.SqlClient;
//using System.Collections.Generic;

//namespace PSP.models
//{
//    public class MassBooking
//    {
//        public string MassBookingName { get; set; }
//        public int MassBookingID { get; set; }
//        public DateTime MassBookingDate { get; set; }
//        public string MassBookingTime { get; set; }
//        public string MassBookingOffer { get; set; }
//        public string PaymentMode { get; set; }
//    }

//    public class MassBookingService
//    {
//        private string connectionString = "Server = (local); Database=Db;User ID = Sa; Password=sa@123;Trusted_Connection=False;"; // Add your DB connection string

//        public List<MassBooking> GetMassBookings(string massBookingName)
//        {
//            List<MassBooking> bookings = new List<MassBooking>();

//            // Establishing the connection with the SQL Server
//            using (SqlConnection connection = new SqlConnection(connectionString))
//            {
//                SqlCommand command = new SqlCommand("GetMassBooking", connection);
//                command.CommandType = CommandType.StoredProcedure;

//                // Add the parameter for the stored procedure
//                command.Parameters.Add(new SqlParameter("@MassBookingName", SqlDbType.NVarChar));
//                command.Parameters["@MassBookingName"].Value = (object)massBookingName ?? DBNull.Value; // Pass NULL if the parameter is empty or null

//                try
//                {
//                    connection.Open();
//                    SqlDataReader reader = command.ExecuteReader();

//                    // Read the data and populate the list
//                    while (reader.Read())
//                    {
//                        MassBooking booking = new MassBooking
//                        {
//                            MassBookingName = reader["MassBookingName"].ToString(),
//                            MassBookingID = Convert.ToInt32(reader["MassBookingID"]),
//                            MassBookingDate = Convert.ToDateTime(reader["MassBookingDate"]),
//                            MassBookingTime = reader["MassBookingTime"].ToString(),
//                            MassBookingOffer = reader["MassBookingoffer"].ToString(),
//                            PaymentMode = reader["PaymentMode"].ToString()
//                        };
//                        bookings.Add(booking);
//                    }
//                    reader.Close();
//                }
//                catch (Exception ex)
//                {
//                    Console.WriteLine("Error: " + ex.Message);
//                }
//            }

//            return bookings;
//        }
//    }

//    public class Program
//    {
//        public static void Main(string[] args)
//        {
//            MassBookingService service = new MassBookingService();

//            // Example: Fetch bookings where MassBookingName contains 'John'
//            List<MassBooking> massBookings = service.GetMassBookings("John");

//            // Example: Fetch all bookings (where MassBookingName is NULL or empty)
//            // List<MassBooking> massBookings = service.GetMassBookings(null);

//            // Print the results
//            foreach (var booking in massBookings)
//            {
//                Console.WriteLine($"Name: {booking.MassBookingName}, ID: {booking.MassBookingID}, Date: {booking.MassBookingDate}, Time: {booking.MassBookingTime}");
//            }
//        }
//    }
//}
