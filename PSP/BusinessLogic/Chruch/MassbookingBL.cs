using PSP.Controllers;
using PSP.DataBaseLogic;
using PSP.DataBaseLogic.Chruch;
using PSP.Models;
using PSP.Models.Chruch.Baptism;
using PSP.Models.Chruch.Family;
using PSP.Models.Chruch.Subscription;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Policy;
using System.Web;


namespace PSP.BusinessLogic.Chruch
{
    public class MassBookingBL
    {
        public static List<MassBooking> GetAllMassBooking(string churchName, string name, string MassBookigOffer, string bookingDate, int pageNumber, int pageSize, string txtPaymentMode)
        {
            try
            {
                // Initialize the list to hold the mapped records
                List<MassBooking> certificatesList = new List<MassBooking>();

                // Fetch data from the database
                DataTable resultDt = ChruchServiceDBO.GetAllMassBooking(churchName, name, MassBookigOffer, bookingDate, pageNumber, pageSize, txtPaymentMode);

                // Check if the DataTable is not null and contains rows
                if (resultDt != null && resultDt.Rows.Count > 0)
                {
                    // Iterate over each row and map it to the model
                    foreach (DataRow row in resultDt.Rows)
                    {
                       certificatesList.Add(MappingDBTOModelGetMassBooking(row));
                    }
                }

                return certificatesList;
            }
            catch (Exception ex)
            {
                // Log any exceptions and return an empty list
                ErrorLogException.LogError(ex);
                return new List<MassBooking>();
            }
        }
        public static MassBookingView GetMassBookingsReceipt(int MassBookingId, string churchName)
        {
            try
            {
                // Fetch data from the database
                DataTable resultDt = ChruchServiceDBO.GetMassBookingReciept(MassBookingId, churchName);

                // Check if the DataTable is not null and contains rows
                if (resultDt != null && resultDt.Rows.Count > 0)
                {
                    // Retrieve the first row only, since the method is returning a single object
                    DataRow row = resultDt.Rows[0];

                    // Create an instance of MassBookingView
                    MassBookingView certificatesList = new MassBookingView
                    {
                        massBooking = new MassBooking
                        {
                            MassBookingID = row["MassBookingID"] != DBNull.Value ? Convert.ToInt32(row["MassBookingID"]) : 0,
                            MassBookingName = row["MassBookingName"] != DBNull.Value ? Convert.ToString(row["MassBookingName"]) : null,
                            MassBookingDate = row["MassBookingDate"] != DBNull.Value ? Convert.ToDateTime(row["MassBookingDate"]) : DateTime.MinValue,
                            MassBookingOffferName = row["MassBookingOffferName"] != DBNull.Value ? Convert.ToString(row["MassBookingOffferName"]) : null,
                            PaymentModeName = row["PaymentModeName"] != DBNull.Value ? Convert.ToString(row["PaymentModeName"]) : null,
                            BookingTimeName = row["BookingTimeName"] != DBNull.Value ? Convert.ToString(row["BookingTimeName"]) : null,
                        },
                        billDetailsViweModel = new BillDetailsViweModel
                        {
                            BillId = row["BillingId"] != DBNull.Value ? Convert.ToInt32(row["BillingId"]) : 0,
                            PaidAmount= row["PaidAmount"] != DBNull.Value ? Convert.ToDecimal(row["PaidAmount"]) : 0
                        },
                        churchDetails =new ChurchDetails
                        { 
                        ChurchName= row["ChurchName"] != DBNull.Value ? Convert.ToString(row["ChurchName"]) : null,
                        Address= row["Address"] != DBNull.Value ? Convert.ToString(row["Address"]) : null,
                            ContactNo = row["ContactNo"] != DBNull.Value ? Convert.ToString(row["ContactNo"]) : null,
                        }
                    };

                    return certificatesList;
                }

                // Return an empty object if no records are found
                return new MassBookingView();
            }
            catch (Exception ex)
            {
                // Log any exceptions and return an empty object
                ErrorLogException.LogError(ex);
                return new MassBookingView();
            }
        }

        public static int DeleteMassBookng(string churchName, string MassBookingId)
        {
            int i = 0;
            try
            {
                i = ChruchServiceDBO.DeleteMassBookng(churchName, MassBookingId);
                return i;
            }
            catch (Exception ex)
            {
                // Log any exceptions and return an empty list
                ErrorLogException.LogError(ex);
                return 0;
            }
        }
        public static MassBooking MappingDBTOModelGetMassBooking(DataRow row)
        {

            MassBooking familyDetails = new MassBooking
            {
                MassBookingID = row["MassBookingID"] != DBNull.Value ? Convert.ToInt32(row["MassBookingID"]) : 0,
                MassBookingName = row["MassBookingName"] != DBNull.Value ? Convert.ToString(row["MassBookingName"]) : null,
                MassBookingDate = row["MassBookingDate"] != DBNull.Value ? Convert.ToDateTime(row["MassBookingDate"]) : DateTime.MinValue,
                MassBookingOffer = row["MassBookingoffer"] != DBNull.Value ? Convert.ToInt32(row["MassBookingoffer"]) : 0,
                MassBookingTime = row["MassBookingTime"] != DBNull.Value ? Convert.ToInt32(row["MassBookingTime"]) : 0,
                PaymentMode= row["PaymentMode"] != DBNull.Value ? Convert.ToInt32(row["PaymentMode"]) : 0,
                MassBookingOffferName = row["MassBookingOffferName"] != DBNull.Value ? Convert.ToString(row["MassBookingOffferName"]) : null,
                PaymentModeName= row["PaymentModeName"] != DBNull.Value ? Convert.ToString(row["PaymentModeName"]) : null,
                BookingTimeName= row["BookingTimeName"] != DBNull.Value ? Convert.ToString(row["BookingTimeName"]) : null,
            };

            return familyDetails;
        }
    }
}