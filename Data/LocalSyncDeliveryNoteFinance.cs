using Report.Data;
using Report.Models;
using System.Linq;
using TaxIdnProject.InternalService;
using TaxIdnProject.Models;

namespace TaxIdnProject.Data
{
    /// <summary>
    /// Provides functionality to synchronize local delivery note data with the finance delivery note system.
    /// </summary>
    /// <remarks>
    /// This class is responsible for handling the synchronization process of delivery notes within a specified date range, 
    /// ensuring data consistency through the use of locking mechanisms and database context management.
    /// </remarks>
    public class LocalSyncDeliveryNoteFinance
    {

        /// <summary>
        /// Synchronizes delivery notes within a specified date range to the finance delivery notes system.
        /// </summary>
        /// <param name="context">The database context used for accessing and updating delivery note data.</param>
        /// <param name="lockSevice">A service responsible for managing locks during the synchronization process to ensure data integrity.</param>
        /// <param name="startDate">The start date of the range for which delivery notes should be synchronized.</param>
        /// <param name="endDate">The end date of the range for which delivery notes should be synchronized.</param>
        /// <returns>
        /// A string message indicating the result of the synchronization process, such as success or a description of any errors encountered.
        /// </returns>
        public static string SyncDeliveryNotesToFinanceDeliveryNotes(ReportContext context, FinanceLockService lockSevice, DateTime startDate, DateTime endDate)
        {
            string result;

            List<DeliveryNote> lDeliveryNotes = new List<DeliveryNote>();
            List<F_DeliveryNote> lFDeliveryNotes = new List<F_DeliveryNote>();

            //List<(List<F_DeliveryNote> additionEntry,
            //      List<F_DeliveryNote> updateEntry)> 

            lock (lockSevice)
            {
                // Get it from db
                lDeliveryNotes = context.DeliveryNote
                    .Where<DeliveryNote>(dn => dn.AP_StartDateTime >= startDate
                                            && dn.AP_StartDateTime < endDate)
                    .ToList();

                lFDeliveryNotes = lDeliveryNotes.Select(dn => { return ParseDeliveryNote(dn); }).ToList();
                result = SyncFDeliveryNoteToDatabase(context, lFDeliveryNotes);
            }

            return result;
        }

        /// <summary>
        /// Parses a <see cref="DeliveryNote"/> object and converts it into an <see cref="F_DeliveryNote"/> object.
        /// </summary>
        /// <param name="deliveryNoteEntry">The <see cref="DeliveryNote"/> object to be parsed.</param>
        /// <returns>
        /// A populated <see cref="F_DeliveryNote"/> object containing the mapped data from the input.
        /// </returns>
        public static F_DeliveryNote ParseDeliveryNote(DeliveryNote deliveryNoteEntry)
        {

            F_DeliveryNote fDeliveryNote = new F_DeliveryNote();

            fDeliveryNote.DeliveryNoteID = deliveryNoteEntry.NoteID;

            fDeliveryNote.CustomerCode = deliveryNoteEntry.PRP_PartyID;
            fDeliveryNote.CustomerName = deliveryNoteEntry.PRPName_FormattedName;

            // Ask for Further Confirmation
            fDeliveryNote.DeliveryDate = deliveryNoteEntry.AP_StartDateTime;

            fDeliveryNote.TransporterCode = deliveryNoteEntry.FFP_PartyID;
            fDeliveryNote.TransporterName = deliveryNoteEntry.FFPName_FormattedName;

            fDeliveryNote.Remark = "";
            fDeliveryNote.LastChangeDateTime = deliveryNoteEntry.LastChangeDateTime;

            fDeliveryNote.CancellationStatusText = deliveryNoteEntry.CancellationStatusCodeText;
            fDeliveryNote.ReleaseStatusText = deliveryNoteEntry.ReleaseStatusCodeText;

            return fDeliveryNote;
        }



        /// <summary>
        /// Synchronizes a list of F_DeliveryNote objects to the database using the provided report context.
        /// </summary>
        /// <param name="context">The database context used for the operation.</param>
        /// <param name="lFDeliveryNotes">A list of F_DeliveryNote objects to be synced to the database.</param>
        /// <returns>
        /// A string indicating the result of the synchronization process, such as success or error message.
        /// </returns>
        public static string SyncFDeliveryNoteToDatabase(ReportContext context, List<F_DeliveryNote> lFDeliveryNotes)
        {         
            // Counter
            int updateCounter = 0;
            int additionCounter = 0;

            foreach (F_DeliveryNote fDNoteEntry in lFDeliveryNotes)
            {

                bool isUpdate = context.F_DeliveryNoteContext.Any<F_DeliveryNote>(fdn => string.Equals(fdn.DeliveryNoteID, fDNoteEntry.DeliveryNoteID));
                bool isUpToDate = isUpdate && context.F_DeliveryNoteContext
                            .Any<F_DeliveryNote>(fdn => string.Equals(fdn.DeliveryNoteID, fDNoteEntry.DeliveryNoteID)
                                                     && (fdn.LastChangeDateTime == fDNoteEntry.LastChangeDateTime));

                // is Needed to be updated
                // is NOT uptodate in Local db
                if (isUpdate && !isUpToDate)
                {
                    F_DeliveryNote existingEntry = context.F_DeliveryNoteContext
                                .Single<F_DeliveryNote>(fdn => string.Equals(fdn.DeliveryNoteID, fDNoteEntry.DeliveryNoteID));

                    fDNoteEntry.ID = existingEntry.ID;
                    fDNoteEntry.ReceiveDate = existingEntry.ReceiveDate;

                    fDNoteEntry.DeliveryInterval = calculateDeliveryInterval(fDNoteEntry.DeliveryDate, fDNoteEntry.ReceiveDate);
                    fDNoteEntry.Remark = existingEntry.Remark;

                    context.Entry<F_DeliveryNote>(existingEntry).CurrentValues.SetValues(fDNoteEntry);

                    updateCounter++;
                }
                // is Needed to be updated
                // is uptodate
                else if (isUpdate && isUpToDate)
                {
                    F_DeliveryNote existingEntry = context.F_DeliveryNoteContext
                        .Single<F_DeliveryNote>(fdn => string.Equals(fdn.DeliveryNoteID, fDNoteEntry.DeliveryNoteID));

                    fDNoteEntry.ID = existingEntry.ID;

                    fDNoteEntry.ReceiveDate = existingEntry.ReceiveDate;
                    fDNoteEntry.Remark = existingEntry.Remark;
                    fDNoteEntry.DeliveryInterval = existingEntry.DeliveryInterval;
                }
                // is Needed to be added to db
                else if (!isUpdate) 
                {
                    context.F_DeliveryNoteContext.Add(fDNoteEntry);
                    additionCounter++;
                }


                
            }
            int rowCount = context.SaveChanges();
            string result = additionCounter != 0 ? $"{additionCounter} Financial Delivery Note(s) Data Added.\n" : "No Financial Delivery Note Data Added.\n";
            result = updateCounter != 0 ? $"{result}{updateCounter} Financial Delivery Note(s) Data Updated." : $"{result}No Financial Delivery Note Data Updated.";
            return result;
        }

        /// <summary>
        /// Calculates the interval in days between the received date and the delivery date.
        /// </summary>
        /// <param name="deliveryDateTime">The date and time the item was delivered (nullable).</param>
        /// <param name="receivedDateTime">The date and time the item was received (nullable).</param>
        /// <returns>
        /// A nullable integer representing the number of days between the received and delivery dates.
        /// Returns <c>null</c> if either date is <c>null</c>.
        /// </returns>
        public static Func<DateTime?, DateTime?, int?>
            calculateDeliveryInterval = (deliveryDateTime, receivedDateTime) => {
                if (deliveryDateTime.HasValue && receivedDateTime.HasValue)
                {
                    if (deliveryDateTime.Value.Date <= receivedDateTime.Value.Date)
                    {
                        return (int?)(receivedDateTime.Value.Date - deliveryDateTime.Value.Date).TotalDays;
                    }
                    else
                    {
                        return null;
                    }
                }
                else
                {
                    return null;
                }

            };



        public static (int statusCode, string deliveryNoteID) PatchUpdateFDeliveryNote (ReportContext context,
            (string deliveryNoteID, 
             DateTime? receivedDate, 
             string? remark) fDeliveryNotePatchValue            
            ) {
            int statusCode = 200;
            try
            {
                F_DeliveryNote existingEntry = context.F_DeliveryNoteContext
                                .Single<F_DeliveryNote>(fdn => fdn.DeliveryNoteID == fDeliveryNotePatchValue.deliveryNoteID);

                existingEntry.ReceiveDate = fDeliveryNotePatchValue.receivedDate;
                existingEntry.DeliveryInterval = calculateDeliveryInterval(existingEntry.DeliveryDate, existingEntry.ReceiveDate);
                existingEntry.Remark = fDeliveryNotePatchValue.remark;


                context.Entry<F_DeliveryNote>(existingEntry).CurrentValues.SetValues(existingEntry);
            }
            catch (InvalidOperationException)
            {


                int iii = context.F_DeliveryNoteContext.Where<F_DeliveryNote>(fdn => fdn.DeliveryNoteID == fDeliveryNotePatchValue.deliveryNoteID).Count();
                if (context.F_DeliveryNoteContext.Count() == 0)
                {
                    statusCode = 410;
                }
                else if (iii > 1)
                {
                    statusCode = 409;
                }
                else
                {
                    statusCode = 400;
                }
            }
            catch (Exception) {
                statusCode = 400;
            }           
            
            int count = statusCode ==  200 ? context.SaveChanges() : -1;


            return (statusCode, fDeliveryNotePatchValue.deliveryNoteID);
        }


        /// INVOICE

        public static string SyncPInvoiceToFinanceInvoice(ReportContext context, FinanceLockService lockSevice, DateTime startDate, DateTime endDate) {
            string result = "";

            List<P_CustInvoice> lInvoices = new List<P_CustInvoice>();
            List<F_CustInvoice> lFInvoices = new List<F_CustInvoice>();


            lock (lockSevice)
            {
                // Get it from db
                lInvoices = context.P_InvoiceContext
                    .Where<P_CustInvoice>(pci => pci.InvoiceDate >= startDate
                                              && pci.InvoiceDate < endDate)
                    .ToList();

                //lFInvoices = lInvoices.Select(dn => { return ParseDeliveryNote(dn); }).ToList();
                //result = SyncFDeliveryNoteToDatabase(context, lFInvoices);
            }

            return result;
        }

        public static F_CustInvoice ParsePInvoice(P_CustInvoice pPCustInvoice) {
            
            F_CustInvoice vFCustInvoice = new F_CustInvoice();

            vFCustInvoice.InvoiceNumber = pPCustInvoice.InvoiceID;
            vFCustInvoice.CustomerCode = pPCustInvoice.CustomerID;
            vFCustInvoice.CustomerName = pPCustInvoice.CustomerName;

            vFCustInvoice.InvoiceDate = pPCustInvoice.InvoiceDate;
            vFCustInvoice.InvoiceDueDate = (pPCustInvoice.DueDateCalc.HasValue) ? pPCustInvoice.DueDateCalc : pPCustInvoice.DueDate;

            // [Add to P_CustInvoice for Later]
            vFCustInvoice.InvoicePrintDate = null;

            vFCustInvoice.TermCode = pPCustInvoice.TermCode;
            //vFCustInvoice.TermDays = pPCustInvoice.Term  //--> Might Reffer to tbPay - something

            vFCustInvoice.CurrencyCode = pPCustInvoice.CurrencyCode;
            vFCustInvoice.ExchangeRate = pPCustInvoice.exchangeRate;


            // [Change for Later] --> need Confirmation
            vFCustInvoice.Amount = pPCustInvoice.TotalGrossAmount;

            vFCustInvoice.Remark = "";


            // [Add to P_CustInvoice for Latter]
            vFCustInvoice.SAPLastChangeDateTime = null;                 // Invoice LastChangeDateTime
            vFCustInvoice.LocalLastChangeDateTime = null;               // Denote when a value is locally updated

            vFCustInvoice.CancellationIndicator = pPCustInvoice.cancellationIndicator;
            vFCustInvoice.ReleaseStatusCode = pPCustInvoice.StatusCode;
            vFCustInvoice.ReleaseStatus = pPCustInvoice.Status;


            vFCustInvoice.fgPrint = null;



            return vFCustInvoice;
        }

        public static bool isInvoiceParentUpdated ( P_CustInvoice parent, F_CustInvoice child ) {
            bool isUpdated = false;

            // Check it if it updated
            isUpdated &= string.Equals(parent.cancellationIndicator, child.CancellationIndicator);
            isUpdated &= string.Equals(parent.StatusCode, child.ReleaseStatusCode);
            isUpdated &= string.Equals(parent.TermCode, child.TermCode);


            return isUpdated;
        }
    
    
    }
}



