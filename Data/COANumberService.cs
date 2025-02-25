using Report.Data;
using Report.Models;

namespace TaxIdnProject.Data
{
    public class COANumberService
    {
        private readonly ReportContext _context;
        private Object __lockingObject;
        private int a = 10;

        public COANumberService(ReportContext context)
        {
            _context = context;
            __lockingObject = new Object();
        }


        public int getNewCOANumber(DateTime timestamp) {
            int coaNumber = -1;
            lock (__lockingObject) {
                //  Against Empty table
                //  Seeding
                if (_context.CoaNumberContext.ToList().Count == 0) {
                    COANumberArchive seedData = new COANumberArchive() { COANum = 0 , RequestTimeStamp= DateTime.MinValue };
                    _context.Add(seedData);
                    _context.SaveChanges();
                }

                int latestCoaNumber = -1;
                
                COANumberArchive latestObj = _context.CoaNumberContext.OrderBy(c => c.RequestTimeStamp).First();
                if (latestObj != null)
                {
                    if (latestObj.RequestTimeStamp.Year < timestamp.Year)
                    {
                        latestCoaNumber = 1;
                    }
                    else {
                        latestCoaNumber = latestObj.COANum + 1;
                    }

                    
                    COANumberArchive newData = new COANumberArchive() { COANum = latestCoaNumber, RequestTimeStamp = timestamp };
                    _context.Add(newData);
                    _context.SaveChanges();
                    coaNumber = latestCoaNumber;
                }
                else {
                    coaNumber = -1999;
                }
            }
            return coaNumber;
        }
    }
}
